using Application.Core.Entities;
using Application.Core.ISpecification;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Core.IRepositories.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
        public Task<IEnumerable<T>> GetAllAsync();
        public Task<IEnumerable<T>> GetAllAsyncSprcification(ISpecificationRepository<T> spec);

        public Task<T> GetByIdAsync(int id);
        public Task<T> GetByIdAsyncSpecification(ISpecificationRepository<T> spec);

        public Task<IEnumerable<T> >GetAllItemSorted(ISpecificationRepository<T> spec);


        
    }
}
