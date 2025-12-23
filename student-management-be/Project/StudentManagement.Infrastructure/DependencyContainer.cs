using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudentManagement.Business.Interfaces;
using StudentManagement.Business.Services;

using StudentManagement.Data.Context;
using StudentManagement.Data.Interfaces;
using StudentManagement.Data.Repositories;

namespace StudentManagement.Infrastructure
{
    public static class DependencyContainer
    {
        public static void ConfigureServices(
     IServiceCollection services,
     IConfiguration configuration)

        {
            services.AddDbContext<StudentDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

          
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<IStudentRepository, StudentRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<IFacultyRepository, FacultyRepository>();
            services.AddScoped<IFacultyService, FacultyService>();
            services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
            services.AddScoped<IEnrollmentService, EnrollmentService>();
            services.AddScoped<IResultRepository, ResultRepository>();
            services.AddScoped<IResultService, ResultService>();




        }
    }
}
