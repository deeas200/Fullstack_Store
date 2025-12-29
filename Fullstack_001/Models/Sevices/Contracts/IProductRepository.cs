using Fullstack_001.Models.DomainModels.ProductAggregates;

namespace Fullstack_001.Models.Sevices.Contracts
{
    public interface IProductRepository
    {
       
        IEnumerable<Product> GetAllProducts();//SelectAll()
        Product GetProductById(Guid id);//SelectById()
        void AddProduct(Product product);//Insert()
        void UpdateProduct(Product product);//Update()
        void DeleteProduct(Guid id);//Delete()
    }
}
