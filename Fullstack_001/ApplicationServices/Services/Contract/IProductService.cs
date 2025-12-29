using Fullstack_001.ApplicationServices.Dtos.ProductDtos;

namespace Fullstack_001.ApplicationServices.Services.Contract
{
    public interface IProductService
    {
        Task<List<ProductList>> GetAllProductsAsync();//dto: GetAll_Product_Dto
        Task<ProductDetail> GetProductByIdAsync(Guid id);//dto: GetById_Product_Dto
        void AddProductAsync(ProductCreate product);//dto:Post_Product_Dto
        void UpdateProductAsync(ProductUpdate product);//dto:Put_Product_Dto
        void DeleteProductAsync(ProductDelete id);//dto:Delete_Product_Dto
    }
}
