using BirthdayApp.Db;
using Microsoft.EntityFrameworkCore;

namespace BirthdayAppAsp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connection = builder.Configuration.GetConnectionString("BirthdayContext");
            builder.Services.AddDbContext<DatabaseContext>(options =>
                options.UseNpgsql(connection));
            // Add services to the container.
            builder.Services.AddScoped<IUsersRepository, UsersRepository>();
            builder.Services.AddControllersWithViews();


            var app = builder.Build();
            app.UseStaticFiles();
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Base}/{action=BirthToday}/{id?}");

            app.Run();
        }
    }
}