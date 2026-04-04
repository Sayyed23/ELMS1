using Employee_Leave_Managent.Contracts;
using Employee_Leave_Managent.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Employee_Leave_Managent.Repository
{
    public class LeaveTypeRepository : ILeaveTypeRepository
    {
        private readonly ApplicationDbContext _db;

        public LeaveTypeRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public bool Create(LeaveType entity)
        {
            _db.LeaveTypes.Add(entity);
            return Save();
        }

        public async Task<bool> CreateAsync(LeaveType entity)
        {
            await _db.LeaveTypes.AddAsync(entity);
            return await SaveAsync();
        }

        public bool Delete(LeaveType entity)
        {
            _db.LeaveTypes.Remove(entity);
            return Save();
        }

        public async Task<bool> DeleteAsync(LeaveType entity)
        {
            _db.LeaveTypes.Remove(entity);
            return await SaveAsync();
        }

        public ICollection<LeaveType> FindAll()
        {
            var leaveTypes = _db.LeaveTypes.ToList();
            return leaveTypes;
        }

        public async Task<ICollection<LeaveType>> FindAllAsync()
        {
            var leaveTypes = await _db.LeaveTypes.ToListAsync();
            return leaveTypes;
        }

        public LeaveType FindById(int id)
        {
            var leaveType = _db.LeaveTypes.Find(id);
            return leaveType;
        }

        public async Task<LeaveType> FindByIdAsync(int id)
        {
            var leaveType = await _db.LeaveTypes.FindAsync(id);
            return leaveType;
        }

        public ICollection<LeaveType> GetEmployeeByLeaveType(int id)
        {
            throw new NotImplementedException();
        }

        public Task<ICollection<LeaveType>> GetEmployeeByLeaveTypeAsync(int id)
        {
            throw new NotImplementedException();
        }

        public bool isExists(int id)
        {
            var exist = _db.LeaveTypes.Any(q => q.Id == id);
            return exist;
        }

        public async Task<bool> isExistsAsync(int id)
        {
            var exist = await _db.LeaveTypes.AnyAsync(q => q.Id == id);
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

        public bool Update(LeaveType entity)
        {
            _db.LeaveTypes.Update(entity);
            return Save();
        }

        public async Task<bool> UpdateAsync(LeaveType entity)
        {
            _db.LeaveTypes.Update(entity);
            return await SaveAsync();
        }
    }
}
