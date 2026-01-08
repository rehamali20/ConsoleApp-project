using System.Text.RegularExpressions;

namespace ConsoleApp_project
{
    class Validator
    {
        public static bool IsValidUsername(string username)
        {
            return Regex.IsMatch(username, @"^[a-zA-Z0-9_]{3,20}$");
        }

        public static bool IsValidPassword(string password)
        {
            return password.Length >= 4;
        }

        public static bool IsValidNumber(string input)
        {
            return Regex.IsMatch(input, @"^\d+$");
        }

        public static bool IsValidDecimal(string input)
        {
            return Regex.IsMatch(input, @"^\d+(\.\d+)?$");
        }
    }
}