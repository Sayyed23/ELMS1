using AutoMapper;
using Employee_Leave_Managent.Data;
using Employee_Leave_Managent.Data.Migrations;
using Employee_Leave_Managent.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Employee_Leave_Managent.Mappings
{
    public class Maps : Profile
    {
        public Maps()
        {
            CreateMap<LeaveType, LeaveTypeVM>().MaxDepth(32).ReverseMap();
            CreateMap<LeaveRequest, LeaveRequestVM>().MaxDepth(32).ReverseMap();
            CreateMap<LeaveAllocation, LeaveAllocationVM>().MaxDepth(32).ReverseMap();
            CreateMap<LeaveAllocation, EditLeaveAllocationVM>().MaxDepth(32).ReverseMap();
            CreateMap<Employee, EmployeeVM>().MaxDepth(32).ReverseMap();
        }
    }
}
