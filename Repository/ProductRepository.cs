using W10_CW1.JsonFileRepository;
using W10_CW1.Logging;

namespace W10_CW1.Repository;

using System.Text.Json;

public class ProductRepository : IProductRepository, IJsonRepository
{
    private List<Product> _products = new List<Product>();

    private readonly string _path = "Data\\product.json";
    
    private ILogger _logger;

    public ProductRepository(ILogger logger)
    {
        ReadFromFile();
        _logger = logger;
    }
    


    public bool CreateProduct(Product product)
    {
        _products.Add(product);
        WriteFile();
        return true;
    }

    public List<Product> GetAll()
    {
        ReadFromFile();
        var data = _products;
        return data;
    }

    public Product? GetById(Guid id)
    {
        ReadFromFile();
        foreach (var product in _products)
        {
            if (product.Id == id) return product;
        }
        return null;
    }

    public bool Update(Product product)
    {
        var dbModel = GetById(product.Id);
        if (dbModel == null)
        {
            return false;
        }
        dbModel.Price = product.Price;
        WriteFile();
        return true;
        
    }

    public bool Delete(Guid id)
    {
        var user = GetById(id);
        _products.Remove(user);
        WriteFile();
        return true;
    }

    public bool WriteFile()
    {
        try
        {
            var data = _products;
            if (data.Any())
            {
                var jsonData = JsonSerializer.Serialize(data);
                File.WriteAllText(_path, jsonData);
                return true;
            }

            return false;

        }
        catch (Exception ex)
        {
            /// logger 
            throw ex; // cu
        }
    }

    public bool ReadFromFile()
    {
        try
        {
            if (!File.Exists(_path)) return false;
            var json = File.ReadAllText(_path);
            if (string.IsNullOrWhiteSpace(json)) return false;
            var data = JsonSerializer.Deserialize<List<Product>>(json);
            _products = data;
            return true;
        }
        catch (Exception ex)
        {
            /// logger 
            throw ex; // custom ex
        }
    }
}