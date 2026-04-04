using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Employee_Leave_Managent.Contracts
{
    public interface IRepositoryBase<T> where T : class
    {
        ICollection<T> FindAll();
        Task<ICollection<T>> FindAllAsync();
        T FindById(int id);
        Task<T> FindByIdAsync(int id);
        bool isExists(int id);
        Task<bool> isExistsAsync(int id);
        bool Create(T entity);
        Task<bool> CreateAsync(T entity);
        bool Update(T entity);
        Task<bool> UpdateAsync(T entity);
        bool Delete(T entity);
        Task<bool> DeleteAsync(T entity);
        bool Save();
        Task<bool> SaveAsync();
    }
}
