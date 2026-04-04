using Employee_Leave_Managent.Contracts;
using Employee_Leave_Managent.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Employee_Leave_Managent.Repository
{
    public class LeaveRequestRepository : ILeaveRequestRepository
    {
        private readonly ApplicationDbContext _db;

        public LeaveRequestRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public bool Create(LeaveRequest entity)
        {
            _db.LeaveRequests.Add(entity);
            return Save();
        }

        public async Task<bool> CreateAsync(LeaveRequest entity)
        {
            await _db.LeaveRequests.AddAsync(entity);
            return await SaveAsync();
        }

        public bool Delete(LeaveRequest entity)
        {
            _db.LeaveRequests.Remove(entity);
            return Save();
        }

        public async Task<bool> DeleteAsync(LeaveRequest entity)
        {
            _db.LeaveRequests.Remove(entity);
            return await SaveAsync();
        }

        public ICollection<LeaveRequest> FindAll()
        {
            var LeaveHistories = _db.LeaveRequests
                .Include(q => q.RequestingEmployee)
                .Include(q => q.ApprovedBy)
                .Include(q => q.LeaveType)
                .ToList();
            return LeaveHistories;
        }

        public async Task<ICollection<LeaveRequest>> FindAllAsync()
        {
            var LeaveHistories = await _db.LeaveRequests
                .Include(q => q.RequestingEmployee)
                .Include(q => q.ApprovedBy)
                .Include(q => q.LeaveType)
                .ToListAsync();
            return LeaveHistories;
        }

        public LeaveRequest FindById(int id)
        {
            var LeaveHistory = _db.LeaveRequests
                .Include(q => q.RequestingEmployee)
                .Include(q => q.ApprovedBy)
                .Include(q => q.LeaveType)
                .FirstOrDefault(q => q.Id == id);
            return LeaveHistory;
        }

        public async Task<LeaveRequest> FindByIdAsync(int id)
        {
            var LeaveHistory = await _db.LeaveRequests
                .Include(q => q.RequestingEmployee)
                .Include(q => q.ApprovedBy)
                .Include(q => q.LeaveType)
                .FirstOrDefaultAsync(q => q.Id == id);
            return LeaveHistory;
        }

        public ICollection<LeaveRequest> GetLeaveRequestsByEmployee(string employeeid)
        {
            var leaveRequests = FindAll()
                .Where(q => q.RequestingEmployeeId == employeeid)
                .ToList();
            return leaveRequests;
        }

        public async Task<ICollection<LeaveRequest>> GetLeaveRequestsByEmployeeAsync(string employeeid)
        {
            var leaveRequests = await _db.LeaveRequests
                .Include(q => q.LeaveType)
                .Where(q => q.RequestingEmployeeId == employeeid)
                .ToListAsync();
            return leaveRequests;
        }

        public bool isExists(int id)
        {
            var exist = _db.LeaveRequests.Any(q => q.Id == id);
            return exist;
        }

        public async Task<bool> isExistsAsync(int id)
        {
            var exist = await _db.LeaveRequests.AnyAsync(q => q.Id == id);
            return exist;
        }

        public bool Save()
        {
            var changes = _db.SaveChanges();
            return changes > 0;
        }

        public async Task<bool> SaveAsync()
        {
            var changes = await _db.SaveChangesAsync();
            return changes > 0;
        }

        public bool Update(LeaveRequest entity)
        {
            _db.LeaveRequests.Update(entity);
            return Save();
        }

        public async Task<bool> UpdateAsync(LeaveRequest entity)
        {
            _db.LeaveRequests.Update(entity);
            return await SaveAsync();
        }
    }
}
