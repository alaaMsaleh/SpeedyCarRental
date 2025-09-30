using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Application.Core.Entities
{
    public class Car : BaseEntity
    {
      
        public string Brand { get; set; }
        public string Model { get; set; }
        public DateOnly Year { get; set; }
        public decimal PricePerDay { get; set; }
        public bool IsAvailable { get; set; }
        public int? Branch { get; set; }
        [JsonIgnore]
        public Branch branch { get; set; }

    }
}
