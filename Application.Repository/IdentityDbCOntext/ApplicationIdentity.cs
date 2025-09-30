using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Application.Repository.IdentityDbCOntext
{
    public class ApplicationIdentity : IdentityDbContext
    {
        //Create Constructor 
        public ApplicationIdentity(DbContextOptions<ApplicationIdentity> options) : base(options)
        {

        }
    }
}
