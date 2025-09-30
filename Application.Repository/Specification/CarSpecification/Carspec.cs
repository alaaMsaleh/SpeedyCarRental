using Application.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repository.Specification.CarSpecification
{
    public class Carspec :GenericSpecification<Car>
    {
        public Carspec()
        {

        }
        public Carspec(CarSpecificationParameter carSpecificationParameter) : base(C =>
        ( !carSpecificationParameter.branchId.HasValue  || C.Branch == carSpecificationParameter.branchId.Value ))
                  
        {
            Sorting(carSpecificationParameter.sort);

            //totaProduct  = 18 ~ 20
            //PageSize = 5
            //pageIndex = 3
            //skip((3-1*5) => numberof products Skip

            ApplyPagination((carSpecificationParameter.PageIndex - 1) * carSpecificationParameter.Pagesize, carSpecificationParameter.Pagesize);
        }

            public Carspec(int id):base(C=>C.Id==id) 
            {
            Includes.Add(C => C.branch);

             }
       
        public void Sorting(string sort)
        {
            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort)
                {
                    case "Price":
                        OrderByExpression = C => C.PricePerDay;
                        break;
                    case "PriceDesc":
                        OrderByDescExpression = C => C.PricePerDay;
                        break;

                    case "Year":
                        OrderByExpression = C => C.Year;
                        break;
                    case "YearDesc":
                        OrderByDescExpression = C => C.Year;
                        break;
                    case "Model":
                        OrderByExpression = C => C.Model;
                        break;
                    case "ModelDesc":
                        OrderByDescExpression = C => C.Model;
                        break;


                }

            }
        }


        

        
    }
}
