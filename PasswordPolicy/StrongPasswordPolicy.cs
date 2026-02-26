using W10_CW1.Repository;

namespace W10_CW1.Exceptions;

public class StrongPasswordPolicy : IPasswordPolicy
{
    public void validate(/*string username,*/ string password)
    {
        if(password.Length < 8) throw new PasswordTooShortException();
        if (!password.Any(char.IsDigit)) throw new PasswordMissingDigitException();
        if (!password.Any(char.IsUpper)) throw new PasswordMissingUpperException();
        if (!password.Any(char.IsLower)) throw new PasswordMissingLowerException();
        if (!password.Any(c => "!@#$%".Contains(c))) throw new PasswordMissingSpecialException();
        //if (password.Contains(username)) throw new PasswordContainsUsernameException();
        
    }
}