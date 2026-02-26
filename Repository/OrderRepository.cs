using W10_CW1.JsonFileRepository;
using W10_CW1.Logging;

namespace W10_CW1.Repository;
using System.Text.Json;

public class OrderRepository : IOrderRepository , IJsonRepository
{
    private List<Order> _orders = new List<Order>();
    
    private readonly string _path = "Data\\order.json";
    
    private readonly ILogger _logger;
    
    public OrderRepository(ILogger logger)
    {
        _logger = logger;
        ReadFromFile();
    }


    public bool CreateOrder(Order order)
    {
        _orders.Add(order);
        WriteFile();
        return true;
    }

    public List<Order> GetAll()
    {
        ReadFromFile();
        var data = _orders; 

        //if(data == null)
        //    /////

        return data;
    }

    public Order? GetById(Guid id)
    {
        ReadFromFile();
        foreach (var order in _orders)
        {
            if (order.Id == id) return order;
        }
        return null;
    }

    public bool Delete(Guid id)
    {
        var user = GetById(id);
        _orders.Remove(user);
        WriteFile();
        return true;
    }

    public bool WriteFile()
    {
        try
        {
            var data = _orders;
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
            throw ex; // custom ex
        }
        
    }

    public bool ReadFromFile()
    {
        try
        {
            if (!File.Exists(_path)) return false;
            var json = File.ReadAllText(_path);
            if (string.IsNullOrWhiteSpace(json)) return false;
            var data = JsonSerializer.Deserialize<List<Order>>(json);
            _orders = data;
            return true;
        }
        catch (Exception ex)
        {
            /// logger 
            throw ex; // custom ex
        }
        
    }
}