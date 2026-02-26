namespace W10_CW1.Repository;

public interface IUserRepository
{
    bool CreateUser(User user);
    
    List<User> GetAll();
    
    User? GetById(Guid id);
    
    bool Update(User user);
    
    bool Delete(Guid id);
}