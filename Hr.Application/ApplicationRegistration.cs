

using FluentValidation;
using FluentValidation.AspNetCore;
using Hr.Application.Validators;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Hr.Application
{
    public static class ApplicationRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<Hr.Application.Mapping.EmployeeMapping>();
                cfg.AddProfile<Hr.Application.Mapping.GeneralSettingMapping>();
                cfg.AddProfile<Hr.Application.Mapping.OfficialHolidayMapping>();
                cfg.AddProfile<Hr.Application.Mapping.RoleMapping>();
                cfg.AddProfile<Hr.Application.Mapping.AttendanceMapping>();
            });

            // Register FluentValidation
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining<FormVmValidator>();

            return services;
        }
    }
}
