using Application.Core.Entities;
using Application.Core.IRepositories.Interfaces;
using Application.Core.ISpecification;
using Application.Repository.DBContext;
using Application.Repository.SpecificationEvulators;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repository.Repositories
{
    public class GenricRepository<T> : IGenericRepository<T> where T : BaseEntity

    {
        private readonly AppDbContext _dbcontext;
        public GenricRepository(AppDbContext appDbContext)
        {
            _dbcontext = appDbContext;
        }
        
        public  async Task<IEnumerable<T>> GetAllAsync()
        {
            throw new NotImplementedException();

        }

        public async Task<IEnumerable<T>> GetAllAsyncSprcification(ISpecificationRepository<T> spec)
        {
            return await SpecificationEvulator<T>.GetQuery(_dbcontext.Set<T>(), spec).AsNoTracking().ToListAsync();
            
        }

        //to ensure there recourd have thi
        public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbcontext.Set<T>().AnyAsync(predicate);
        }

        public async Task<T> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
        //public async Task<T> GetByIdAsync(int id)
        //{
        //    if(id <= 0)
        //    {
        //        return BadRequest()
        //    }
        //    return await _dbcontext.Set<T>().FindAsync(id);
        //}




        public async Task<T> GetByIdAsyncSpecification(ISpecificationRepository<T> spec)
        {
            return await SpecificationEvulator<T>.GetQuery(_dbcontext.Set<T>(), spec).FirstOrDefaultAsync();

        }


        public async Task<IEnumerable<T>> GetAllItemSorted(ISpecificationRepository<T> spec)
        {
            return await SpecificationEvulator<T>.GetQuery(_dbcontext.Set<T>(), spec).AsNoTracking().ToListAsync();
        }

      
    }
}
