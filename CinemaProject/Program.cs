using CinemaProject.Data;
using CinemaProject.Repositories;
using CinemaProject.Services;
using CinemaProject.Services.IService;
using Microsoft.EntityFrameworkCore;

namespace CinemaProject;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();
        builder.Services.AddScoped<IRepository<Category>, Repository<Category>>();
        builder.Services.AddScoped<IRepository<Actor>, Repository<Actor>>();
        builder.Services.AddScoped<IRepository<Moive>, Repository<Moive>>();
        builder.Services.AddScoped<IRepository<Cinema>, Repository<Cinema>>();
        //builder.Services.AddScoped<IFileUpload, FileUpload>();




        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthorization();

        app.MapStaticAssets();



        app.MapControllerRoute(
            name: "default",
           pattern: "{area=Customer}/{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.Run();
    }
}
