using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Repository.Base
{
    public interface IBaseRepository<TObj, TFilter, TUpdate>
    {
        Task<int> CreateAsync(TObj entity);
        Task<IEnumerable<TObj>> GetAllAsync();
        Task<TObj> RetrieveAsync(int objectId);
        IAsyncEnumerable<TObj> RetrieveCollectionAsync(TFilter filter);
        Task<bool> UpdateAsync(int objectId, TUpdate update);
        Task<bool> DeleteAsync(int objectId);
    }
}
