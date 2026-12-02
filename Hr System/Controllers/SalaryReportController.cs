
using Hr.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Hr_System.Controllers
{
    public class SalaryReportController : Controller
    {
        private readonly ISalaryReportService _salaryReportService;

        public SalaryReportController(
            ISalaryReportService salaryReportService)
        {
            _salaryReportService = salaryReportService;
        }

        public async Task<IActionResult> Index(
            string? searchTerm,
            int? year,
            int? month)
        {
            var model = await _salaryReportService.GetSalaryReportAsync(
                searchTerm,
                year,
                month);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ExportSalaryToExcel(
            string? searchTerm,
            int? month,
            int? year)
        {
            var bytes = await _salaryReportService.ExportSalaryToExcelAsync(
                searchTerm,
                month,
                year);

            return File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Salary_Report_{month ?? DateTime.Now.Month}_{year ?? DateTime.Now.Year}.xlsx"
            );
        }

        [HttpGet]
        public async Task<IActionResult> ExportSalaryToPDF(
            string? searchTerm,
            int? month,
            int? year)
        {
            var bytes = await _salaryReportService.ExportSalaryToPDFAsync(
                searchTerm,
                month,
                year);

            return File(
                bytes,
                "application/pdf",
                $"Salary_Report_{month ?? DateTime.Now.Month}_{year ?? DateTime.Now.Year}.pdf"
            );
        }

        [HttpGet]
        public async Task<IActionResult> ExportEmployeePayslipToExcel(
            int employeeId,
            int month,
            int year)
        {
            var bytes = await _salaryReportService.ExportEmployeePayslipToExcelAsync(
                employeeId,
                month,
                year);

            return File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Payslip_{employeeId}_{month}_{year}.xlsx"
            );
        }

        [HttpGet]
        public async Task<IActionResult> ExportEmployeePayslipToPDF(
            int employeeId,
            int month,
            int year)
        {
            var bytes = await _salaryReportService.ExportEmployeePayslipToPDFAsync(
                employeeId,
                month,
                year);

            return File(
                bytes,
                "application/pdf",
                $"Payslip_{employeeId}_{month}_{year}.pdf"
            );
        }
    }
}
