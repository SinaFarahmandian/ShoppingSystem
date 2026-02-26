using W10_CW1.Repository;

namespace W10_CW1;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }
    
    public bool AddProduct(string name, double price)
    {
        var product = new Product(name, price);
        _productRepository.CreateProduct(product);
        return true;
    }

    public bool UpdateProduct(Product product)
    {
        throw new NotImplementedException();
    }

    public bool DeleteProduct(Product product)
    {
        throw new NotImplementedException();
    }

    public bool ShowProducts()
    {
        var products = _productRepository.GetAll();
        foreach (var product in products)
        {
            Console.WriteLine($"product Name: {product.Name} -  product price: {product.Price}");
        }
        return true;
    }
}