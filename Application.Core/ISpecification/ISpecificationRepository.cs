using Application.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Core.ISpecification
{
    public interface ISpecificationRepository<T> where T : BaseEntity
    {
        //to create Criteria to Represr=ent any Condifition
        //Func<Parameter
        Expression<Func<T , bool>> Criteria { get; set; }

        //Create two property to represent Include Include(c => c.branch) where  func<Parameter, Return Value>
        List<Expression<Func<T, object>>> Includes { get; set; }








        // return await _dbcontext.Set<Car>().Include(C => C.branch).OrderBy(C => C.Year).Skip().Take().ToListAsync();
        Expression<Func<T,object>> OrderByExpression { get; set; }
        Expression<Func<T,object>> OrderByDescExpression { get; set; }


       public int Skip { get; set; } 
       public int Take { get; set; } 
       public bool IsPagination { get; set; } 

























    }
}
