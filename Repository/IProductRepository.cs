namespace W10_CW1.Repository;

public interface IProductRepository
{
    bool CreateProduct(Product product);
    
    List<Product> GetAll();
    
    Product? GetById(Guid id);
    
    bool Update(Product product);
    
    bool Delete(Guid id);
}