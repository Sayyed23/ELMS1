using Employee_Leave_Managent.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Employee_Leave_Managent.Contracts
{
    public interface ILeaveAllocationRepository : IRepositoryBase<LeaveAllocation>
    {
        bool CheckAllocation(int leavetypeid, string employeeid);
        Task<bool> CheckAllocationAsync(int leavetypeid, string employeeid);
        ICollection<LeaveAllocation> GetLeaveAllocationsByEmployee(string employeeid);
        Task<ICollection<LeaveAllocation>> GetLeaveAllocationsByEmployeeAsync(string employeeid);
        LeaveAllocation GetLeaveAllocationsByEmployeeAndType(string employeeid, int leavetypeid);
        Task<LeaveAllocation> GetLeaveAllocationsByEmployeeAndTypeAsync(string employeeid, int leavetypeid);
    }
}
