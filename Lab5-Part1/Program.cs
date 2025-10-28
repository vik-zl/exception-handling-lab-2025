using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using System.Diagnostics;

namespace lab5_part1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double num1 = 0;
            double num2 = 0;
            double result = 0;



            try
            {
                Console.WriteLine("Enter first number: ");
                num1 = double.Parse(Console.ReadLine() ?? string.Empty);

                Console.Write("Enter second number: ");
                num2 = double.Parse(Console.ReadLine() ?? string.Empty);


                result = num1 / num2;
                Console.WriteLine($"Result: {result}");
            }
            catch (FormatException ex)
            {

                Console.WriteLine("Enter valid numbers only (integer)");
                LogToEventViewer("FormatException" + ex.Message);

            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Cannot divide by zero.");
                LogToEventViewer("DivideByZeroException" + ex.Message);


            }

            catch (Exception ex)
            {
                Console.WriteLine("An unexpected error occured.");
                LogToEventViewer("General Exception:" + ex.Message);
            }
            finally
            {

                Console.WriteLine("Execution completed.");
            }
            Console.WriteLine("Press any key to exit");
            Console.ReadKey();
        }



        static void LogToEventViewer(string message)
        {

            using (EventLog eventLog = new EventLog("Application"))
            {
                eventLog.Source = "Application";
                eventLog.WriteEntry(message, EventLogEntryType.Information, 101, 1);
            }



        }


    }
}






