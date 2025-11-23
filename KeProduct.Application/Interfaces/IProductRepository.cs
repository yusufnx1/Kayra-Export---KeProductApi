using KeProduct.Domain.Entities;

namespace KeProduct.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        void Remove(Product product);
        Task<int> SaveChangesAsync();
    }
}
