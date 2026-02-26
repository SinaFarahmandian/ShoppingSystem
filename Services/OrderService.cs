using W10_CW1.Repository;

namespace W10_CW1;

public class OrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public bool MakeOrder(Guid userId, List<Guid> products)
    {
        var order = new Order { UserId = userId, ProductIds = products };
        _orderRepository.CreateOrder(order);
        return true;
    }

    public bool PaymentStatus(Guid id)
    {
        var orders = _orderRepository.GetAll();
        foreach (var order in orders)
        {
            if (order.UserId == id)
            {
                order.IsPaid = true;
                return true;
            }
        }

        return false;
    }

    public List<Order> UserOrders(Guid userId)
    {
        var allOrders = _orderRepository.GetAll();
        var result = new List<Order>();

        foreach (var order in allOrders)
        {
            if (order.UserId == userId)
            {
                result.Add(order);
            }
        }

        return result;
    }



}