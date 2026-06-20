using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create a dictionary: key = FAN number, value = full name
        Dictionary<string, string> users = new Dictionary<string, string>();

        while (true)
        {
            Console.WriteLine("\n===== USER MANAGEMENT MENU =====");
            Console.WriteLine("1. Add new user");
            Console.WriteLine("2. Remove user by FAN");
            Console.WriteLine("3. Check if FAN exists");
            Console.WriteLine("4. Display all users");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter FAN number: ");
                    string fan = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(fan))
                    {
                        Console.WriteLine("Invalid FAN number!");
                        break;
                    }

                    if (users.ContainsKey(fan))
                    {
                        Console.WriteLine("This FAN number already exists!");
                        break;
                    }

                    Console.Write("Enter full name: ");
                    string fullName = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(fullName))
                    {
                        Console.WriteLine("Invalid full name!");
                        break;
                    }

                    users.Add(fan, fullName);
                    Console.WriteLine($"User {fullName} with FAN {fan} added successfully.");
                    break;

                case "2":
                    Console.Write("Enter FAN number to remove: ");
                    string removeFan = Console.ReadLine();

                    if (users.Remove(removeFan))
                        Console.WriteLine($"User with FAN {removeFan} removed successfully.");
                    else
                        Console.WriteLine($"FAN {removeFan} not found.");
                    break;

                case "3":
                    Console.Write("Enter FAN number to check: ");
                    string checkFan = Console.ReadLine();

                    if (users.ContainsKey(checkFan))
                        Console.WriteLine($"FAN {checkFan} exists. User: {users[checkFan]}");
                    else
                        Console.WriteLine($"FAN {checkFan} does NOT exist.");
                    break;

                case "4":
                    if (users.Count == 0)
                    {
                        Console.WriteLine("No users registered yet.");
                        break;
                    }

                    Console.WriteLine("\nRegistered users:");
                    foreach (var kvp in users)
                    {
                        Console.WriteLine($"FAN: {kvp.Key}, Full Name: {kvp.Value}");
                    }
                    break;

                case "0":
                    Console.WriteLine("Exiting program.");
                    return;

                default:
                    Console.WriteLine("Invalid choice! Try again.");
                    break;
            }
        }
    }
}
