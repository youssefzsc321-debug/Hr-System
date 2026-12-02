using AutoMapper;
using DocumentFormat.OpenXml.Validation;
using Hr.Application.Interfaces;
using Hr.Application.Repositories;
using Hr.Application.ViewModels.EmployeesVM;
using Hr.Domain.Common;
using Hr.Domain.Entites.EmployeeAggragtte;
using Hr.Infrastructure.Data;
using Hr.Infrastructure.Specifications.EmployeesSpec;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Hr.Infrastructure.Services
{

    public class EmployeeService : IEmployeeServices
    {
        private readonly ApplicationDbContext _context;
        private readonly IUnitOfWorkRepo _unitOfWorkRepo;
        private readonly IMapper _mapper;
        public EmployeeService(IUnitOfWorkRepo unitOfWorkRepo, IMapper mapper, ApplicationDbContext context)
        {
            _unitOfWorkRepo = unitOfWorkRepo;
            _mapper = mapper;
            _context = context;
        }
        public async Task<(bool IsSuccess, Dictionary<string, string> FillErrors)> CreateEmployeeAsync(FormVm model)
        {
            var fillErrors = ValidateEmployee(model);
            if (fillErrors.Count > 0) return (false, fillErrors);

            var employee = _mapper.Map<Employee>(model);
            employee.CreatedOn = DateTime.Now;
            await _unitOfWorkRepo.Employees.AddAsync(employee);
            await _unitOfWorkRepo.SaveChangesAsync();
            return (true, null);
        }

        public async Task<Employee?> GetByNationalId(string nationalId)
        {
            var employee = await _context.Employees.SingleOrDefaultAsync(x => x.NationalId == nationalId);
            return employee;
        }

        public async Task<Employee?> GetByPhoneNumber(string phoneNumber)
        {
            var employee = await _context.Employees.SingleOrDefaultAsync(x => x.PhoneNumber == phoneNumber);
            return employee;
        }

        public async Task<FormVm> PrepareFormVmAsync(FormVm model = null)
        {
            var modelVm = model ?? new FormVm();
            var depts = await _unitOfWorkRepo.Departments.GetAllAsync();
            var natios = await _unitOfWorkRepo.Nationalites.GetAllAsync();
            modelVm.Departments = depts.Select(d => new SelectListItem { Text = d.Name, Value = d.Id.ToString() }).ToList();
            modelVm.Nationalites = natios.Select(n => new SelectListItem { Text = n.Name, Value = n.Id.ToString() }).ToList();
            return modelVm;
        }

        public async Task<bool> ToggleStatusAsync(int id)
        {
            var employee = await _unitOfWorkRepo.Employees.GetByIdAsync(id);
            if (employee == null) return false;
            employee.IsDeleted = !employee.IsDeleted;
            employee.LastUpdatedOn = DateTime.Now;
            _unitOfWorkRepo.Employees.Update(employee);
            await _unitOfWorkRepo.SaveChangesAsync();
            return true;
        }

        public async Task<(bool IsSuccess, Dictionary<string, string> FillErrors)> UpdateEmployeeAsync(FormVm model)
        {
            var fillErrors = ValidateEmployee(model);

            if (fillErrors.Count > 0)
                return (false, fillErrors);

            var spec = new EmployeesWithDepartmetnSpec(model.Id);

            var employee = await _unitOfWorkRepo.Employees.GetByIdWithSpec(spec);

            if (employee == null)
            {
                return (false, new Dictionary<string, string>
        {
            { "404", "Employee not found!" }
        });
            }

            employee = _mapper.Map(model, employee);

            employee.LastUpdatedOn = DateTime.Now;

            _unitOfWorkRepo.Employees.Update(employee);

            await _unitOfWorkRepo.SaveChangesAsync();

            return (true, null);
        }

        private bool TryGetBirthDateFromNationalId(
    string nationalId,
    out DateTime birthDate)
        {
            birthDate = default;

            if (string.IsNullOrWhiteSpace(nationalId) ||
                nationalId.Length != 14 ||
                !nationalId.All(c => c >= '0' && c <= '9'))
            {
                return false;
            }

            string century = nationalId[0] switch
            {
                '2' => "19",
                '3' => "20",
                _ => string.Empty
            };

            if (string.IsNullOrEmpty(century))
                return false;

            string dateString = century + nationalId.Substring(1, 6);

            return DateTime.TryParseExact(
                dateString,
                "yyyyMMdd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out birthDate
            );
        }
        private bool IsEmployeeAtLeast20(string nationalId)
        {
            if (!TryGetBirthDateFromNationalId(nationalId, out var birthDate))
                return false;

            return birthDate <= DateTime.Today.AddYears(-20);
        }
        private Dictionary<string, string> ValidateEmployee(FormVm model)
        {
            var fillErrors = new Dictionary<string, string>();

            if (!TryGetBirthDateFromNationalId(model.NationalId, out var nationalIdBirthDate))
            {
                fillErrors.Add(
                    nameof(model.NationalId),
                    "Invalid National ID."
                );
            }
            else
            {
                if (nationalIdBirthDate > DateTime.Today.AddYears(-20))
                {
                    fillErrors.Add(
                        nameof(model.NationalId),
                        "The National ID belongs to a person under 20 years old."
                    );
                }

                if (nationalIdBirthDate.Date != model.DateOfBirth.Date)
                {
                    fillErrors.Add(
                        nameof(model.DateOfBirth),
                        "Date of Birth does not match the National ID."
                    );
                }
            }

            var age = DateTime.Today.Year - model.DateOfBirth.Year;

            if (model.DateOfBirth.Date > DateTime.Today.AddYears(-age))
                age--;

            if (age < 20 && !fillErrors.ContainsKey(nameof(model.DateOfBirth)))
            {
                fillErrors.Add(
                    nameof(model.DateOfBirth),
                    "Employee must be at least 20 years old."
                );
            }

            if (model.ContractDate.Year < 2008)
            {
                fillErrors.Add(
                    nameof(model.ContractDate),
                    "Please enter a valid contract date (Company started in 2008)."
                );
            }

            return fillErrors;
        }
    }
}
