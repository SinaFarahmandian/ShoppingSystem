using W10_CW1.JsonFileRepository;
using W10_CW1.Logging;

namespace W10_CW1.Repository;

using System.Text.Json;

public class UserRepository : IUserRepository, IJsonRepository
{
    private List<User> _users = new List<User>();

    private readonly string _path = "Data\\users.json";

    private ILogger _logger;

    public UserRepository(ILogger logger)
    {
        ReadFromFile();
        _logger = logger;
    }


    public bool CreateUser(User user)
    {
        _users.Add(user);
        WriteFile();
        return true;
    }

    public List<User> GetAll()
    {
        ReadFromFile();
        var data = _users;

        //if(data == null)
        //    /////

        return data;
    }

    public User? GetById(Guid id)
    {
        ReadFromFile();
        foreach (var user in _users)
        {
            if (user.Id == id) return user;
        }

        return null;
    }

    public bool Update(User user)
    {
        var dbModel = GetById(user.Id);
        if (dbModel == null)
        {
            return false;
        }

        dbModel.Name = user.Name;
        dbModel.Password = user.Password;
        dbModel.PhoneNumber = user.PhoneNumber;
        //dbModel.UserName=user.UserName;
        WriteFile();
        return true;
    }

    public bool Delete(Guid id)
    {
        var user = GetById(id);
        _users.Remove(user);
        WriteFile();
        return true;
    }

    public bool WriteFile()
    {
        try
        {
            var data = _users;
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
            var data = JsonSerializer.Deserialize<List<User>>(json);
            _users = data;
            return true;
        }
        catch (Exception ex)
        {
            /// logger 
            throw ex; // custom ex
        }
    }
}