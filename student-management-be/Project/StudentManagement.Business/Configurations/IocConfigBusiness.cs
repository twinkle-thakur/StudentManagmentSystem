using Microsoft.Extensions.DependencyInjection;
using StudentManagement.Business.Interfaces;
using StudentManagement.Business.Services;

namespace StudentManagement.Business.Configurations
{
    public static class IocConfigBusiness
    {
        public static IServiceCollection AddBusinessLayer(
            this IServiceCollection services)
        {
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<IFacultyService, FacultyService>();
            services.AddScoped<IEnrollmentService, EnrollmentService>();
            services.AddScoped<IResultService, ResultService>();

            return services;
        }
    }
}
