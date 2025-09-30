
using Application.Core.IRepositories.Interfaces;
using Application.Repository.Data.DataSeeding;
using Application.Repository.DBContext;
using Application.Repository.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SpeedyCarRental.Errors;
using Application.Repository.IdentityDbCOntext;
using System;

namespace SpeedyCarRental
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region ServiceConfigurations
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            // builder.Services.AddDbContext<StoreDbContext>(options =>
            //options.UseLazyLoadingProxies().UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddDbContext<AppDbContext>(options => 
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")).EnableSensitiveDataLogging());

            builder.Services.AddDbContext<ApplicationIdentity>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("Identity")));
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenricRepository<>));
            builder.Services.Configure<ApiBehaviorOptions>(options => options.InvalidModelStateResponseFactory = (actionContext) =>
            {
                var Error = actionContext.ModelState
                .Where(P=>P.Value.Errors.Count()>0)
                .SelectMany(P=>P.Value.Errors)
                .Select(E=>E.ErrorMessage)
                .ToList();

                var responce = new ApiValidationResponceError()
                {
                    Message = Error
                };

                return new BadRequestObjectResult(responce);
            });
            #endregion

            var app = builder.Build();

            //To Add mnual Scoped 
            using var scoped = app.Services.CreateScope(); //>= crate new sperated Servies  branch

            var services = scoped.ServiceProvider; //=> as i add tools to my new Empty branch

            var LoggerFactory = services.GetRequiredService<ILoggerFactory>(); //Create object from ILogger to save error and message as Camer at My application :)

            try
            {
                var dbcontext = services.GetRequiredService<AppDbContext>();
                await dbcontext.Database.MigrateAsync();
                await ApplicationDbSeeding.SeedAsync(dbcontext);

            }
            catch (Exception exc)
            {
                var Logger = LoggerFactory.CreateLogger<Program>();
                Logger.LogError(exc, "An Error occured during apply the Migration");
            }









            #region ConfigurationMidderWare
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run(); 
            #endregion
        }
    }
}
