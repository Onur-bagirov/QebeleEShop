using QebeleEShop.Domain.Entities;
namespace QebeleEShop.Repository.Infrastructure
{
    public interface IProductRepository
    {
        Task AddAsync(Product category);
        void UpdateAsync(Product category);
        void Delete(int id);
        Task<Product> GetByIdAsync(int id);
        IQueryable<Product> GetAll();
    }
}