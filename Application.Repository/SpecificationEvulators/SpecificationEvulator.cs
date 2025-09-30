using Application.Core.Entities;
using Application.Core.ISpecification;
using Application.Repository.Specification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repository.SpecificationEvulators
{
    //this is moter i create spec need apply at DB
    public class SpecificationEvulator<T> where T : BaseEntity
    {
        public static IQueryable<T> GetQuery(IQueryable<T> Entity , ISpecificationRepository<T> spec)
        {
            var query = Entity;

            if(spec.Criteria is not null)
            {
                query = query.Where(spec.Criteria); //dbContext.Set<Car>().Where().Include();
            }
            
            if(spec.OrderByExpression is not null)
            {
                query = query.OrderBy(spec.OrderByExpression);
            }
            else if( spec.OrderByDescExpression is not null)
            {
                query = query.OrderByDescending(spec.OrderByDescExpression);
            }

             if(spec.IsPagination)
                query = query.Skip(spec.Skip).Take(spec.Take);

            query = spec.Includes.Aggregate(query, (currentQuery, includeExpression) => currentQuery.Include(includeExpression));

           

                return query;
        }
    }
}
