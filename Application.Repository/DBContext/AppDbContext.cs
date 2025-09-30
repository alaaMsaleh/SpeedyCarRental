using Application.Core.Entities;
using Application.Repository.Data.Configuration;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repository.DBContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            //to sent option to program tu use with AddDbContext method
        }
        //To Create Configuration to Class
       protected override void OnModelCreating(ModelBuilder modelBilder)
        {

            modelBilder.ApplyConfiguration<Car>(new CarConfiguration());
            modelBilder.ApplyConfiguration<Branch>(new BranchConfiguration());
        }

        public DbSet<Car> Cars { get; set; } 
        public DbSet<Branch> Branchs { get; set; } 
       
    }
}
