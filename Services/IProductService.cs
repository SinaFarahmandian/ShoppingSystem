namespace W10_CW1;

public interface IProductService
{
    bool AddProduct(string name, double price);
    
    //bool UpdateProduct(Product product);
    
    //bool DeleteProduct(Product product);
    
    bool ShowProducts();
}