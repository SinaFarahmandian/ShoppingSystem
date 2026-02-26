namespace W10_CW1;

public class User
{
    public User(string name, string phoneNumber, string password)
    {
        Name = name;
        PhoneNumber = phoneNumber;
        Password = password;
        UserName = name + "@" + phoneNumber;
    }
    public Guid Id { get; } = Guid.NewGuid();
    
    public  string Name { get; set; }

    public string PhoneNumber { get; set; }

    public string UserName { get; set; } 
    
    public string Password { get; set; }

    
}