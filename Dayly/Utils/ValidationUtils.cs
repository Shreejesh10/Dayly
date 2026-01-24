namespace Dayly.Utils;
using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations;

public class ValidationUtils
{
    public static bool IsBlank(string? value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    public static bool IsBlank(List<string> values)
    {
        if (values == null || values.Count == 0)
            return true; 

        return values.Any(string.IsNullOrWhiteSpace);
    }

    public static bool IsValidEmail(string? email)
    {
        if (IsBlank(email))
        {
            return false;
        }
        var emailAttribute = new EmailAddressAttribute();
        return emailAttribute.IsValid(email);
    }
     public static bool IsValidPassword(string? password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            return false;

        Regex PasswordPattern = new Regex(
            @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[^A-Za-z\d]).{6,}$",
            RegexOptions.Compiled
            );
        return PasswordPattern.IsMatch(password);
    }
}