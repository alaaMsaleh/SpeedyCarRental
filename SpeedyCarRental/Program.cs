using Application.Core.Entities.IdentityEntity;
using Application.Core.IRepositories.Interfaces;
using Application.Core.Services.Contract;
using Application.Repository.Data.DataSeeding;
using Application.Repository.DBContext;
using Application.Repository.IdentityDbCOntext;
using Application.Repository.Repositories;
using Application.Service.AuthServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SpeedyCarRental.Errors;
using System;
using System.Text;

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
            //Allow Di To Identity
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<ApplicationIdentity>()
                .AddDefaultTokenProviders();
            builder.Services.AddScoped(typeof(IAuthServices), typeof(AuthServices));

            builder.Services.AddAuthentication(option =>
            {
                option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters()
                    {
                        //validation aud send with token == aud at services wrie at appsetting Bearer
                        ValidAudience = builder.Configuration["JWT:ValiedAudience"],
                        ValidateIssuer = true,
                        ValidateLifetime = true,
                        ValidIssuer = builder.Configuration["JWT:ValidIssuer"],
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:AuthKey"] ?? string.Empty)),
                        ClockSkew =TimeSpan.Zero
               };
                });




            //builder.Services.Configure<ApiBehaviorOptions>(options => options.InvalidModelStateResponseFactory = (actionContext) =>
            //{
            //    var Error = actionContext.ModelState
            //    .Where(P=>P.Value.Errors.Count()>0)
            //    .SelectMany(P=>P.Value.Errors)
            //    .Select(E=>E.ErrorMessage)
            //    .ToList();

            //    var responce = new ApiValidationResponceError()
            //    {
            //        Message = Error
            //    };

            //    return new BadRequestObjectResult(responce);
            //});
            #endregion
            //Auto Update-DataBase
            var app = builder.Build();

       
            //To Add mnual Scoped 
            using var scoped = app.Services.CreateScope(); //>= crate new sperated Servies  branch

            var services = scoped.ServiceProvider; //=> as i add tools to my new Empty branch

            var LoggerFactory = services.GetRequiredService<ILoggerFactory>(); //Create object from ILogger to save error and message as Camer at My application :)

            try
            {
                var dbcontext = services.GetRequiredService<AppDbContext>();
                var Identity = services.GetRequiredService<ApplicationIdentity>();
                await dbcontext.Database.MigrateAsync();
                await Identity.Database.MigrateAsync();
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
