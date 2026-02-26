namespace W10_CW1;

public class Order
{
    public Guid Id { get; } =  Guid.NewGuid();

    public Guid UserId { get; set; }

    public List<Guid> ProductIds { get; set; } = new List<Guid>();
    
    public bool IsPaid { get; set; }

}