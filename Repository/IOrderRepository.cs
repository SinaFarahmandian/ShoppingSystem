namespace W10_CW1.Repository;
using W10_CW1;


public interface IOrderRepository
{
    
    bool CreateOrder(Order order);
    
    List<Order> GetAll();
    
    Order? GetById(Guid id);
    
    //bool Update(Order order);
    
    bool Delete(Guid id);
}