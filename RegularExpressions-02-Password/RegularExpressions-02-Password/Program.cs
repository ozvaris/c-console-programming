using System;
using System.Collections.Generic;
using System.Linq;

internal class Program
{
    static void Main()
    {
        string ruleLength = "- At least 8 characters long";
        string ruleLower = "- Contains at least one lowercase letter";
        string ruleUpper = "- Contains at least one uppercase letter";
        string ruleNumber = "- Contains at least one number";
        string ruleSpecial = "- Contains at least one special character (e.g., @$!%*?&)";

        bool isExit = false;

        while (!isExit)
        {
            Console.WriteLine("---------------------------------------------------------");
            Console.WriteLine("Password must meet the following criteria:");
            Console.WriteLine(ruleLength);
            Console.WriteLine(ruleLower);
            Console.WriteLine(ruleUpper);
            Console.WriteLine(ruleNumber);
            Console.WriteLine(ruleSpecial);
            Console.Write("Enter a password: ");

            string password = Console.ReadLine() ?? "";

            List<string> errors = new List<string>();

            if (password.Length < 8)
                errors.Add(ruleLength);

            if (!password.Any(char.IsLower))
                errors.Add(ruleLower);

            if (!password.Any(char.IsUpper))
                errors.Add(ruleUpper);

            if (!password.Any(char.IsDigit))
                errors.Add(ruleNumber);

            if (!password.Any(ch => "@$!%*?&".Contains(ch)))
                errors.Add(ruleSpecial);

            if (errors.Count == 0)
            {
                Console.WriteLine("Password is valid.");
                isExit = true;
            }
            else
            {
                Console.WriteLine("Password is invalid. Missing conditions:");

                foreach (string error in errors)
                {
                    Console.WriteLine(error);
                }

                Console.WriteLine();
            }
        }
    }
}