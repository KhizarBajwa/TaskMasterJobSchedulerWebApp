using Application.ViewModels;
using Core.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class EmployeeRepositoryForView
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeRepositoryForView(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<List<SupervisorViewModel>> GetDefaultersGroupedBySupervisorsAsync()
        {

            var employeesWhoDidNotSubmitTimesheet = await _employeeRepository.GetEmployeesWhoDidNotSubmitTimesheetLastWeekAsync();

            var allSupervisors = await _employeeRepository.GetAllSupervisorsAsync();

            var supervisorViewModels = new List<SupervisorViewModel>();

            foreach (var supervisor in allSupervisors)
            {
                var subordinates = await _employeeRepository.GetAllSupervisorsEmployeesAsync(supervisor.EmployeeID);
                var subordinateEmployeeIDs = subordinates.Select(e => e.Emplid).ToList();

                var defaulters = employeesWhoDidNotSubmitTimesheet
                                    .Where(emp => subordinateEmployeeIDs.Contains(emp.EmployeeID))
                                    .ToList();

                if (defaulters.Any())
                {

                    supervisorViewModels.Add(new SupervisorViewModel
                    {
                        SupervisorName = supervisor.EmployeeName,
                        SupervisorEmail = supervisor.Email,
                        Defaulters = defaulters.Select(emp => new DefaulterViewModel
                        {
                            EmployeeName = emp.EmployeeName
                        }).ToList()
                    });
                }
            }

            return supervisorViewModels;
        }
    }
}
