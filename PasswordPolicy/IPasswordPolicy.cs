namespace W10_CW1.Exceptions;

public interface IPasswordPolicy
{
    void validate(/*string username,*/ string password);
}