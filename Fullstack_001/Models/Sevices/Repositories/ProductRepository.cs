using Fullstack_001.Models.DBContext;
using Fullstack_001.Models.DomainModels.ProductAggregates;
using Fullstack_001.Models.Sevices.Contracts;

namespace Fullstack_001.Models.Sevices.Repositories
{
    public class ProductRepository : IProductRepository
    {
        #region Privete Fields

        private readonly StoreContext _context;

        #endregion
        #region Constructor

        public ProductRepository(StoreContext context)
        {
            _context = context;
        }

        #endregion
        public IEnumerable<Product> GetProducts() //using(_context){try,catch,finally},
        {
            return _context.Products.ToList();
        }
       
        public void AddProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void DeleteProduct(Guid id)
        {
            var product=_context.Products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _context.Products.ToList();
        }

        public Product GetProductById(Guid id)
        {
            return _context.Products.FirstOrDefault(p => p.Id == id);
        }

        public void UpdateProduct(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges(true);
        }
    }
}
