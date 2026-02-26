using W10_CW1.Exceptions;
using W10_CW1.Logging;
using W10_CW1.Repository;

namespace W10_CW1;

public class UserService : IUserService
{
    private IUserRepository _userRepository;

   private IPasswordPolicy _passwordPolicy;

    public UserService(IUserRepository userRepository, IPasswordPolicy passwordPolicy)
    {
        _userRepository = userRepository;
        _passwordPolicy = passwordPolicy;
    }

    public bool Register(string name, string password, string PhoneNumber)
    {
        _passwordPolicy.validate(password);
        var user = new User(name, PhoneNumber, password);
        var createdUser = _userRepository.CreateUser(user);
        return true;
    }

    public User Login(string username, string password)
    {
        var users = _userRepository.GetAll();
        User found = null;

        foreach (var user in users)
        {
            if (user.UserName == username && user.Password == password)
            {
                found = user;
                break;
            }
        }

        return found;
    }


    // public bool UpdatePhoneNumber(Guid id, string phoneNumber)
    // {
    //     var user = _userRepository.GetById(id);
    //     user.PhoneNumber=phoneNumber;
    //     return  _userRepository.Update(user);
    //     
    // }
    //
    // public bool UpdateUserName(Guid id, string userName)
    // {
    //     var user = _userRepository.GetById(id);
    //     user.UserName=userName;
    //     return _userRepository.Update(user);
    //     
    // }

    public string GetUserInfo(Guid id)
    {
        var user = _userRepository.GetById(id);
        return $"{user.UserName}   {user.Name} {user.PhoneNumber}";
    }

    // public bool CheckEntryData(string name, string password, string phoneNumber)
    // {
    //     if (name == "") throw new Exception();///custom Ex
    //
    //     if (password == "") throw new Exception();///custom Ex
    //     //else { _pass.valid()}
    //
    //     if (checkExistPhoneNumber(phoneNumber))
    //     {
    //         throw new Exception();///custom Ex
    //
    //     }
    //     return true;
    // }
    //
    // private bool checkExistPhoneNumber(string phoneNumber)
    // {
    //     var alluser = _userRepository.GetAll();
    //     foreach (var user in alluser)
    //     {
    //         if (user.PhoneNumber == phoneNumber)
    //         {
    //             return true;
    //         }
    //
    //     }
    //     return false;
    // }
}