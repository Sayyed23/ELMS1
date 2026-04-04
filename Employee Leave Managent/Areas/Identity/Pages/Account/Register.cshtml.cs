using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Employee_Leave_Managent.Contracts;
using Employee_Leave_Managent.Data;
using Employee_Leave_Managent.Data.Migrations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Employee_Leave_Managent.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<Employee> _signInManager;
        private readonly UserManager<Employee> _userManager;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IEmailSender _emailSender;
        private readonly ILeaveTypeRepository _leaveTypeRepo;
        private readonly ILeaveAllocationRepository _leaveAllocRepo;
        private readonly ApplicationDbContext _db;

        public RegisterModel(
            UserManager<Employee> userManager,
            SignInManager<Employee> signInManager,
            ILogger<RegisterModel> logger,
            IEmailSender emailSender,
            ILeaveTypeRepository leaveTypeRepo,
            ILeaveAllocationRepository leaveAllocRepo,
            ApplicationDbContext db)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _emailSender = emailSender;
            _leaveTypeRepo = leaveTypeRepo;
            _leaveAllocRepo = leaveAllocRepo;
            _db = db;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            [Display(Name = "Email Address")]
            public string Email { get; set; }

            [Required]
            [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; }

            [Required]
            [DataType(DataType.Text)]
            [Display(Name ="First Name")]
            public string FirstName { get; set; }

            [Required]
            [DataType(DataType.Text)]
            [Display(Name = "Last Name")]
            public string LastName { get; set; }



            [Required]
            [DataType(DataType.Date)]
            [Display(Name = "Date of Birth")]
            public DateTime DateOfBirth { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            // Validate DateOfBirth range
            if (Input.DateOfBirth > DateTime.Today)
            {
                ModelState.AddModelError("Input.DateOfBirth", "Date of birth cannot be in the future.");
            }
            else if (Input.DateOfBirth > DateTime.Today.AddYears(-18))
            {
                ModelState.AddModelError("Input.DateOfBirth", "You must be at least 18 years old to register.");
            }
            else if (Input.DateOfBirth < DateTime.Today.AddYears(-120))
            {
                ModelState.AddModelError("Input.DateOfBirth", "Please enter a valid date of birth.");
            }

            if (ModelState.IsValid)
            {
                using var transaction = await _db.Database.BeginTransactionAsync();
                try
                {
                    var user = new Employee { UserName = Input.Email, Email = Input.Email,
                        Firstname = Input.FirstName, 
                        Lastname = Input.LastName,
                        DateOfBirth = Input.DateOfBirth,
                        DateJoined = DateTime.Now
                    };
                    var result = await _userManager.CreateAsync(user, Input.Password);
                    if (result.Succeeded)
                    {
                        // Always assign Employee role — admin accounts should only be created via a protected admin interface
                        await _userManager.AddToRoleAsync(user, "Employee");

                        // Auto-allocate leave for new employee
                        var leaveTypes = await _leaveTypeRepo.FindAllAsync();
                        foreach (var leaveType in leaveTypes)
                        {
                            var allocation = new LeaveAllocation
                            {
                                EmployeeId = user.Id,
                                LeaveTypeId = leaveType.Id,
                                NumberOfDays = leaveType.DefaultDays,
                                Period = DateTime.Now.Year,
                                DateCreated = DateTime.Now
                            };
                            var allocationCreated = await _leaveAllocRepo.CreateAsync(allocation);
                            if (!allocationCreated)
                            {
                                throw new Exception($"Failed to allocate {leaveType.Name} for user {user.Id}");
                            }
                        }
                        
                        await transaction.CommitAsync();
                        _logger.LogInformation("User created a new account with password and received default allocations.");
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return LocalRedirect(returnUrl);                   
                    }
                    
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "Error occurred during registration transaction for {Email}", Input.Email);
                    ModelState.AddModelError(string.Empty, "An error occurred while creating your account. Please try again later.");
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }
    }
}
