using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string password;

        Console.WriteLine("---------------------------------------------------------");
        Console.Write("Enter a password: ");
        password = Console.ReadLine();

        bool isLengthValid = password.Length >= 8;
        bool hasLowercase = Regex.IsMatch(password, @"[a-z]");
        bool hasUppercase = Regex.IsMatch(password, @"[A-Z]");
        bool hasNumber = Regex.IsMatch(password, @"\d");
        bool hasSpecialCharacter = Regex.IsMatch(password, @"[@$!%*?&]");

        if (
            isLengthValid &&
            hasLowercase &&
            hasUppercase &&
            hasNumber &&
            hasSpecialCharacter
        )
        {
            Console.WriteLine("Password is valid.");
        }
        else
        {
            Console.WriteLine("Password is invalid.");
            Console.WriteLine("Missing criteria:");

            if (!isLengthValid)
            {
                Console.WriteLine("- Password must be at least 8 characters long.");
            }

            if (!hasLowercase)
            {
                Console.WriteLine("- Password must contain at least one lowercase letter.");
            }

            if (!hasUppercase)
            {
                Console.WriteLine("- Password must contain at least one uppercase letter.");
            }

            if (!hasNumber)
            {
                Console.WriteLine("- Password must contain at least one number.");
            }

            if (!hasSpecialCharacter)
            {
                Console.WriteLine("- Password must contain at least one special character (e.g., @$!%*?&).");
            }
        }
    }
}