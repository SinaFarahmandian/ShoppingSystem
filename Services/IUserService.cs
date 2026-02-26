namespace W10_CW1;

public interface IUserService
{
    bool Register(string name, string password, string PhoneNumber);
    
    User Login(string username, string password);

    // bool UpdatePhoneNumber(Guid id , string phoneNumber);

    // bool UpdateUserName(Guid id , string userName);

    //bool DeleteUser(string username);
    
    string GetUserInfo(Guid id);

    //bool CheckEntryData(string name, string password, string phoneNumber);
}