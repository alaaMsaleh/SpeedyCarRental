using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Core.Entities
{
    public class Branch : BaseEntity
    {
        
   
        public string Name { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        [Phone]
        public string PhoneNumber { get; set; }
        public string OpeningHours { get; set; }
       

        public ICollection<Car> Car { get; set; }
    }
}
