using Application.Core.Entities;
using Application.Core.ISpecification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repository.Specification
{
    public class GenericSpecification<T> : ISpecificationRepository<T> where T : BaseEntity
    {
        public GenericSpecification()
        {
        }

        public GenericSpecification(Expression<Func<T, bool>> expressionId)
        {
            Criteria = expressionId;
        }
        public Expression<Func<T, bool>> Criteria { get ; set ; }
        public List<Expression<Func<T, object>>>Includes { get; set; } = new List<Expression<Func<T, object>>>();

        public Expression<Func<T, object>> OrderByExpression { get; set; }
       public  Expression<Func<T, object>> OrderByDescExpression { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
        public bool IsPagination { get; set; }

        //Method to Apply Sepecification 
         
        public void ApplyPagination(int skip , int take)
        {
            IsPagination = true;

            Skip = skip;
            Take = take;

        }
    }
}
