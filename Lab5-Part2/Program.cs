using System;

namespace lab5_part2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter your password: ");
                string password = Console.ReadLine() ?? string.Empty;

                if (password.Length < 8)
                {
                    throw new PasswordComplexityException("Password must be at least 8 characters long.");
                }

                Console.WriteLine(" Password accepted.");
            }
            catch (PasswordComplexityException ex)
            {
                Console.WriteLine($"Custom Exception: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General Exception: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Execution completed.");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
