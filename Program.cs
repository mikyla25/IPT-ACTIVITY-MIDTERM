using System;
using System.Collections.Generic;

namespace EmployeeTimeTracking
{
    abstract class TimeCalculator
    {
        public abstract DateTime GetCurrentTime(string location);
        public abstract double CalculateHours(DateTime timeIn, DateTime timeOut);
    }

    class LocationTime : TimeCalculator
    {
        public override DateTime GetCurrentTime(string location)
        {
            DateTime utcNow = DateTime.UtcNow;

            return location.ToLower() switch
            {
                "philippines" => TimeZoneInfo.ConvertTimeBySystemTimeZoneId(utcNow, "Singapore Standard Time"),
                "united states" => TimeZoneInfo.ConvertTimeBySystemTimeZoneId(utcNow, "Eastern Standard Time"),
                "india" => TimeZoneInfo.ConvertTimeBySystemTimeZoneId(utcNow, "India Standard Time"),
                _ => utcNow
            };
        }

        public override double CalculateHours(DateTime timeIn, DateTime timeOut)
        {
            return (timeOut - timeIn).TotalHours;
        }
    }

    class Employee
    {
        public string EmployeeNumber { get; set; }
        public string EmployeeName { get; set; }
        public string OfficeLocation { get; set; }

        public Employee(string number, string name, string location)
        {
            EmployeeNumber = number;
            EmployeeName = name;
            OfficeLocation = location;
        }
    }

    class EmployeeRecord
    {
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
        public double TotalHours { get; set; }
        public string? Note { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, EmployeeRecord> employeeTimeRecord = new Dictionary<string, EmployeeRecord>();

            Console.WriteLine("Employee Time Tracking System");

            Console.Write("Enter Employee Number: ");
            string empNum = Console.ReadLine() ?? "";

            Console.Write("Enter Employee Name: ");
            string empName = Console.ReadLine() ?? "";

            string location = "";
            while (true)
            {
                Console.Write("Enter Office Location: ");
                location = Console.ReadLine() ?? "";

                if (location.Equals("Philippines", StringComparison.OrdinalIgnoreCase) ||
                    location.Equals("United States", StringComparison.OrdinalIgnoreCase) ||
                    location.Equals("India", StringComparison.OrdinalIgnoreCase))
                    break;
                else
                    Console.WriteLine("Invalid location. Please enter Philippines, United States, or India.");
            }

            Employee emp = new Employee(empNum, empName, location);
            LocationTime timeCalc = new LocationTime();

            DateTime timeIn = timeCalc.GetCurrentTime(location);
            Console.WriteLine("\nTime In Recorded");
            Console.WriteLine($"Date: {timeIn.ToString("MM/dd/yyyy")}");
            Console.WriteLine($"Time: {timeIn.ToString("hh:mm tt")}");

            Console.WriteLine("\nPress Enter to record Time Out...");
            Console.ReadLine();
            DateTime timeOut = timeCalc.GetCurrentTime(location);
            Console.WriteLine("\nTime Out Recorded");
            Console.WriteLine($"Date: {timeOut.ToString("MM/dd/yyyy")}");
            Console.WriteLine($"Time: {timeOut.ToString("hh:mm tt")}");

            double totalHours = timeCalc.CalculateHours(timeIn, timeOut);

            string note = "";
            if (totalHours < 9)
                note = $"Early Out. Hours left: {Math.Round(9 - totalHours, 2)} hour(s)";
            else if (totalHours > 9)
                note = $"Overtime. Hours extended: {Math.Round(totalHours - 9, 2)} hour(s)";

            string key = emp.EmployeeNumber + " - " + emp.EmployeeName;
            EmployeeRecord record = new EmployeeRecord
            {
                TimeIn = timeIn,
                TimeOut = timeOut,
                TotalHours = totalHours,
                Note = note
            };
            employeeTimeRecord[key] = record;

            Console.WriteLine("\n Employee Time-in/Time-out Record ");
            foreach (var item in employeeTimeRecord)
            {
                Console.WriteLine($"Employee: {item.Key}");
                Console.WriteLine($"Office Location: {emp.OfficeLocation}");
                Console.WriteLine($"Time In: {item.Value.TimeIn.ToString("MM/dd/yyyy hh:mm tt")}");
                Console.WriteLine($"Time Out: {item.Value.TimeOut.ToString("MM/dd/yyyy hh:mm tt")}");
                Console.WriteLine($"Total Hours: {Math.Round(item.Value.TotalHours, 2)}");
                Console.WriteLine($"Note: {item.Value.Note}");
            
            }        
        }
    }
}