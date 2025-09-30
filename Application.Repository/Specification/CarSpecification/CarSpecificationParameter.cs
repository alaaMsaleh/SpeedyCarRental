using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repository.Specification.CarSpecification
{
    public class CarSpecificationParameter
    {
        public string? sort { get; set; }

        //public DateOnly Year { get; set; }
        public int? branchId { get; set; }




        private int PageSize;
        public int Pagesize
            {
            get { return PageSize; }
            set { PageSize = value > 10 ? 10 : value; }

            }
        public int PageIndex { get; set; } = 1;

    }
}
