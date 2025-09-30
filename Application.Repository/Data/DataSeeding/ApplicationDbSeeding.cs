using Application.Core.Entities;
using Application.Repository.DBContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Application.Repository.Data.DataSeeding
{
    public static class ApplicationDbSeeding 
    {
      
            public static async Task SeedAsync(AppDbContext dbContext)
            {
            if(dbContext.Cars.Count() == 0)
            {

                var path = File.ReadAllText("../Application.Repository/Data/DataSeeding/CarSeedData.json");

                var cars = JsonSerializer.Deserialize<List<Car>>(path);

                if(cars is not null && cars.Count()>0)
                {
                    foreach(var item in cars)
                    {
                        dbContext.Set<Car>().AddAsync(item);
                    }

                   await dbContext.SaveChangesAsync();
                }
            }

            if (dbContext.Branchs.Count() == 0)
            {

                var path = File.ReadAllText("../Application.Repository/Data/DataSeeding/BranchSeedData.json");

                var branchs = JsonSerializer.Deserialize<List<Branch>>(path);

                if (branchs is not null && branchs.Count() > 0)
                {
                    foreach (var item in branchs)
                    {
                        dbContext.Set<Branch>().AddAsync(item);
                    }

                    await dbContext.SaveChangesAsync();
                }
            }


        }
        }
    }

