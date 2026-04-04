using Employee_Leave_Managent.Contracts;
using Employee_Leave_Managent.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Employee_Leave_Managent.Repository
{
    public class LeaveAllocationRepository : ILeaveAllocationRepository
    {
        private readonly ApplicationDbContext _db;

        public LeaveAllocationRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public bool CheckAllocation(int leavetypeid, string employeeid)
        {
            var period = DateTime.Now.Year;
            return FindAll()
                .Where(q => q.EmployeeId == employeeid && q.LeaveTypeId == leavetypeid && q.Period == period)
                .Any();
        }

        public async Task<bool> CheckAllocationAsync(int leavetypeid, string employeeid)
        {
            var period = DateTime.Now.Year;
            return await _db.LeaveAllocations
                .AnyAsync(q => q.EmployeeId == employeeid && q.LeaveTypeId == leavetypeid && q.Period == period);
        }

        public bool Create(LeaveAllocation entity)
        {
            _db.LeaveAllocations.Add(entity);
            return Save();
        }

        public async Task<bool> CreateAsync(LeaveAllocation entity)
        {
            await _db.LeaveAllocations.AddAsync(entity);
            return await SaveAsync();
        }

        public bool Delete(LeaveAllocation entity)
        {
            _db.LeaveAllocations.Remove(entity);
            return Save();
        }

        public async Task<bool> DeleteAsync(LeaveAllocation entity)
        {
            _db.LeaveAllocations.Remove(entity);
            return await SaveAsync();
        }

        public ICollection<LeaveAllocation> FindAll()
        {
            var LeaveAllocations = _db.LeaveAllocations
                .Include(q => q.LeaveType)
                .Include(q => q.Employee)
                .ToList();
            return LeaveAllocations;
        }

        public async Task<ICollection<LeaveAllocation>> FindAllAsync()
        {
            var LeaveAllocations = await _db.LeaveAllocations
                .Include(q => q.LeaveType)
                .Include(q => q.Employee)
                .ToListAsync();
            return LeaveAllocations;
        }

        public LeaveAllocation FindById(int id)
        {
            var LeaveAllocation = _db.LeaveAllocations
                .Include(q => q.LeaveType)
                .Include(q => q.Employee)
                .FirstOrDefault(q => q.Id == id);
            return LeaveAllocation;
        }

        public async Task<LeaveAllocation> FindByIdAsync(int id)
        {
            var LeaveAllocation = await _db.LeaveAllocations
                .Include(q => q.LeaveType)
                .Include(q => q.Employee)
                .FirstOrDefaultAsync(q => q.Id == id);
            return LeaveAllocation;
        }

        public ICollection<LeaveAllocation> GetLeaveAllocationsByEmployee(string employeeid)
        {
            var period = DateTime.Now.Year;
            return FindAll()
                .Where(q => q.EmployeeId == employeeid && q.Period == period)
                .ToList();
        }

        public async Task<ICollection<LeaveAllocation>> GetLeaveAllocationsByEmployeeAsync(string employeeid)
        {
            var period = DateTime.Now.Year;
            var allocations = await _db.LeaveAllocations
                .Include(q => q.LeaveType)
                .Where(q => q.EmployeeId == employeeid && q.Period == period)
                .ToListAsync();
            return allocations;
        }

        public LeaveAllocation GetLeaveAllocationsByEmployeeAndType(string employeeid, int leavetypeid)
        {
            var period = DateTime.Now.Year;
            return FindAll()
                .FirstOrDefault(q => q.EmployeeId == employeeid && q.Period == period && q.LeaveTypeId == leavetypeid);
        }

        public async Task<LeaveAllocation> GetLeaveAllocationsByEmployeeAndTypeAsync(string employeeid, int leavetypeid)
        {
            var period = DateTime.Now.Year;
            return await _db.LeaveAllocations
                .Include(q => q.LeaveType)
                .FirstOrDefaultAsync(q => q.EmployeeId == employeeid && q.Period == period && q.LeaveTypeId == leavetypeid);
        }

        public bool isExists(int id)
        {
            var exist = _db.LeaveAllocations.Any(q => q.Id == id);
            return exist;
        }

        public async Task<bool> isExistsAsync(int id)
        {
            var exist = await _db.LeaveAllocations.AnyAsync(q => q.Id == id);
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

        public bool Update(LeaveAllocation entity)
        {
            _db.LeaveAllocations.Update(entity);
            return Save();
        }

        public async Task<bool> UpdateAsync(LeaveAllocation entity)
        {
            _db.LeaveAllocations.Update(entity);
            return await SaveAsync();
        }
    }
}
