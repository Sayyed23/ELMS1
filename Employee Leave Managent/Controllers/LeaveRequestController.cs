using AutoMapper;
using Employee_Leave_Managent.Contracts;
using Employee_Leave_Managent.Data;
using Employee_Leave_Managent.Data.Migrations;
using Employee_Leave_Managent.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Employee_Leave_Managent.Controllers
{
    [Authorize]
    public class LeaveRequestController : Controller
    {
        private readonly ILeaveRequestRepository _leaveRequestRepo;
        private readonly ILeaveTypeRepository _leaveTypeRepo;
        private readonly ILeaveAllocationRepository _leaveAllocRepo;
        private readonly IMapper _mapper;
        private readonly UserManager<Employee> _userManager;
        private readonly ILogger<LeaveRequestController> _logger;

        public LeaveRequestController(
            ILeaveRequestRepository leaveRequestRepo,
            ILeaveTypeRepository leaveTypeRepo,
            ILeaveAllocationRepository leaveAllocRepo,
            IMapper mapper,
            UserManager<Employee> userManager,
            ILogger<LeaveRequestController> logger
        )
        {
            _leaveRequestRepo = leaveRequestRepo;
            _leaveTypeRepo = leaveTypeRepo;
            _leaveAllocRepo = leaveAllocRepo;
            _mapper = mapper;
            _userManager = userManager;
            _logger = logger;
        }

        [Authorize(Roles ="Administrator")]
        // GET: LeaveRequestController
        public ActionResult Index()
        {
            var leaveRequests = _leaveRequestRepo.FindAll();
            var leaveRequestsModel = _mapper.Map<List<LeaveRequestVM>>(leaveRequests);
            var model = new AdminLeaveRequestViewVM
            {
                TotalRequests = leaveRequestsModel.Count,
                ApprovedRequests = leaveRequestsModel.Count(q => q.Approved == true),
                PendingRequests = leaveRequestsModel.Count(q => q.Approved == null),
                RejectedRequests = leaveRequestsModel.Count(q => q.Approved == false),
                LeaveRequests = leaveRequestsModel
            };
            return View(model);
        }

        public ActionResult MyLeave()
        {
            var employee = _userManager.GetUserAsync(User).Result;
            var employeeId = employee.Id;
            var employeeAllocations = _leaveAllocRepo.GetLeaveAllocationsByEmployee(employeeId);
            var employeeRequests = _leaveRequestRepo.GetLeaveRequestsByEmployee(employeeId);

            var employeeAllocationsModel = _mapper.Map<List<LeaveAllocationVM>>(employeeAllocations);
            var employeeRequestsModel = _mapper.Map<List<LeaveRequestVM>>(employeeRequests);

            var model = new EmployeeLeaveRequestViewVM
            {
                LeaveAllocations = employeeAllocationsModel,
                LeaveRequests = employeeRequestsModel
            };

            return View(model);
        } 

        // GET: LeaveRequestController/Details/5
        public ActionResult Details(int id)
        {
            var leaveRequest = _leaveRequestRepo.FindById(id);
            if (leaveRequest == null)
            {
                return NotFound();
            }

            var user = _userManager.GetUserAsync(User).Result;
            var isAdministrator = User.IsInRole("Administrator");

            if (!isAdministrator && leaveRequest.RequestingEmployeeId != user?.Id)
            {
                return Forbid();
            }

            var model = _mapper.Map<LeaveRequestVM>(leaveRequest);
            return View(model);
        }

[Authorize(Roles = "Administrator")]
        public ActionResult ApproveRequest(int id)
        {
            try
            {
                var user = _userManager.GetUserAsync(User).Result;
                var leaveRequest = _leaveRequestRepo.FindById(id);
                var employeeid = leaveRequest.RequestingEmployeeId;
                var leaveTypeid = leaveRequest.LeaveTypeId;
                var allocation = _leaveAllocRepo.GetLeaveAllocationsByEmployeeAndType(employeeid, leaveTypeid);
                
                int daysRequested = (int)(leaveRequest.EndDate - leaveRequest.StartDate).TotalDays + 1;

                if (allocation == null)
                {
                    TempData["Error"] = "No leave allocation found for this employee.";
                    return RedirectToAction(nameof(Index));
                }

                if (allocation.NumberOfDays < daysRequested)
                {
                    TempData["Error"] = $"Insufficient days remaining. Requested: {daysRequested}, Available: {allocation.NumberOfDays}";
                    return RedirectToAction(nameof(Index));
                }

                allocation.NumberOfDays = allocation.NumberOfDays - daysRequested;

                leaveRequest.Approved = true;
                leaveRequest.ApprovedById = user.Id;
                leaveRequest.DateActioned = DateTime.Now;

                _leaveRequestRepo.Update(leaveRequest);
                _leaveAllocRepo.Update(allocation);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving leave request {Id}", id);
                TempData["Error"] = "Something went wrong while approving the leave request.";
                return RedirectToAction(nameof(Index));
            }
        }

        [Authorize(Roles = "Administrator")]
        public ActionResult RejectRequest(int id)        {
            try
            {
                var user = _userManager.GetUserAsync(User).Result;
                var leaveRequest = _leaveRequestRepo.FindById(id);
                leaveRequest.Approved = false;
                leaveRequest.ApprovedById = user.Id;
                leaveRequest.DateActioned = DateTime.Now;

                _leaveRequestRepo.Update(leaveRequest);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rejecting leave request {Id}", id);
                TempData["Error"] = "Something went wrong while rejecting the leave request.";
                return RedirectToAction(nameof(Index));
            }

        }

        // GET: LeaveRequestController/Create
        public ActionResult Create()
        {
            var leaveTypes = _leaveTypeRepo.FindAll();
            var leaveTypeItems = leaveTypes.Select(q => new SelectListItem { 
                Text = q.Name,
                Value = q.Id.ToString()
            });
            var model = new CreateLeaveRequestVM
            {
                LeaveTypes = leaveTypeItems
            };
            return View(model);
        }

        // POST: LeaveRequestController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CreateLeaveRequestVM model)
        {
            Employee employee = null;
            try
            {
                var startDate = DateTime.ParseExact(model.StartDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                var endDate = DateTime.ParseExact(model.EndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                var leaveTypes = _leaveTypeRepo.FindAll();
                var leaveTypeItems = leaveTypes.Select(q => new SelectListItem
                {
                    Text = q.Name,
                    Value = q.Id.ToString()
                });
                model.LeaveTypes = leaveTypeItems;
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                if (DateTime.Compare(startDate, endDate) > 0)
                {
                    ModelState.AddModelError("", "Start date cannot be further in the future than the end date");
                    return View(model);
                }

                employee = _userManager.GetUserAsync(User).Result;
                var leaveType = _leaveTypeRepo.FindById(model.LeaveTypeId);
                
                if (leaveType == null)
                {
                    ModelState.AddModelError("", "Invalid leave type selected.");
                    return View(model);
                }

                var allocation = _leaveAllocRepo.GetLeaveAllocationsByEmployeeAndType(employee.Id, model.LeaveTypeId);
                
                int defaultDays = leaveType.DefaultDays > 0 ? leaveType.DefaultDays : 15;
                
                // Auto-allocate if no allocation exists for this employee and leave type
                if (allocation == null)
                {
                    var newAllocation = new LeaveAllocation
                    {
                        EmployeeId = employee.Id,
                        LeaveTypeId = model.LeaveTypeId,
                        NumberOfDays = defaultDays,
                        Period = DateTime.Now.Year,
                        DateCreated = DateTime.Now
                    };
                    var created = _leaveAllocRepo.Create(newAllocation);
                    if (!created)
                    {
                        ModelState.AddModelError("", "Failed to create leave allocation. Please contact administrator.");
                        return View(model);
                    }
                    // Re-fetch to get the saved entity with Id
                    allocation = _leaveAllocRepo.GetLeaveAllocationsByEmployeeAndType(employee.Id, model.LeaveTypeId);
                    if (allocation == null)
                    {
                        ModelState.AddModelError("", "Failed to retrieve leave allocation after creation. Please try again.");
                        return View(model);
                    }
                }
                // If allocation exists but has 0 or negative days, replenish it
                else if (allocation.NumberOfDays <= 0)
                {
                    allocation.NumberOfDays = defaultDays;
                    _leaveAllocRepo.Update(allocation);
                }

                int daysRequested = (int)(endDate - startDate).TotalDays + 1;
                if (daysRequested > allocation.NumberOfDays) 
                {
                    ModelState.AddModelError("", $"You do not have sufficient days for this request! You requested {daysRequested} day(s) but only have {allocation.NumberOfDays} day(s) available.");
                    return View(model);
                }

                var leaveRequestModel = new LeaveRequestVM
                {
                    RequestingEmployeeId = employee.Id,
                    StartDate = startDate,
                    EndDate = endDate,
                    Approved = null,
                    DateRequested = DateTime.Now,
                    DateActioned = DateTime.Now,
                    LeaveTypeId = model.LeaveTypeId,
                    RequestComments = model.RequestComments
                };
                var leaveRequest = _mapper.Map<LeaveRequest>(leaveRequestModel);
                var isSuccess = _leaveRequestRepo.Create(leaveRequest);

                if (!isSuccess)
                {
                    ModelState.AddModelError("", "Something went wrong with submitting your record");
                    return View(model);
                }

                return RedirectToAction("MyLeave");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating leave request for user {UserId}", employee?.Id);
                ModelState.AddModelError("", "Something went wrong");
                return View(model);
            }
        }

        public ActionResult CancelRequest(int id)
        {
            try
            {
                var leaveRequest = _leaveRequestRepo.FindById(id);
                if (leaveRequest == null)
                {
                    return NotFound();
                }

                var user = _userManager.GetUserAsync(User).Result;
                var isAdministrator = User.IsInRole("Administrator");

                if (!isAdministrator && leaveRequest.RequestingEmployeeId != user?.Id)
                {
                    return Forbid();
                }

                leaveRequest.Cancelled = true;
                _leaveRequestRepo.Update(leaveRequest);
                return RedirectToAction("MyLeave");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling leave request {Id}", id);
                TempData["Error"] = "Something went wrong while cancelling the leave request.";
                return RedirectToAction("MyLeave");
            }
        }

        // GET: LeaveRequestController/Edit/5
        public ActionResult Edit()
        {
            return View();
        }

        // POST: LeaveRequestController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: LeaveRequestController/Delete/5
        public ActionResult Delete()
        {
            return View();
        }

        // POST: LeaveRequestController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
