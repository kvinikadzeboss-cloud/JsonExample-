using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

class Program
{
    public class User
    {
        public string? Name { get; set; }
        public int Age { get; set; }
        public string? City { get; set; }
        public string? UserType { get; set; }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"[{UserType?.ToUpper() ?? "USER"}] Name: {Name} | Age: {Age} | City: {City}");
        }
    }
    public class AdminUser : User
    {
        public string? Department { get; set; }
        public int AccessLevel { get; set; }
        public AdminUser() { UserType = "admin"; }
        public override void DisplayInfo()
        {
            Console.WriteLine($"[ADMIN] Name: {Name} | Age: {Age} | City: {City} | Dept: {Department} | Access Level: {AccessLevel}");
        }
    }
    public class RegularUser : User
    {
        public string? SubscriptionPlan { get; set; }
        public RegularUser() { UserType = "user"; }
        public override void DisplayInfo()
        {
            Console.WriteLine($"[USER]  Name: {Name} | Age: {Age} | City: {City} | Plan: {SubscriptionPlan}");
        }
    }

    static void Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("TASK 1: JSON + XML + Add Entries");
        Console.WriteLine("========================================\n");
        string jsonPath = "users.json";
        string jsonContent = File.ReadAllText(jsonPath);
        Console.WriteLine("--- Original JSON file contents ---");
        Console.WriteLine(jsonContent);
        List<User> users = JsonConvert.DeserializeObject<List<User>>(jsonContent) ?? new List<User>();
        users.Add(new User { Name = "Alice Brown", Age = 28, City = "Toronto" });
        Console.WriteLine("\n--- After adding new entry ---");
        string updatedJson = JsonConvert.SerializeObject(users, Newtonsoft.Json.Formatting.Indented);
        Console.WriteLine(updatedJson);
        File.WriteAllText(jsonPath, updatedJson);
        Console.WriteLine("\n? New entry added and saved to users.json");
        Console.WriteLine("\n--- Reading users.xml ---");
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.Load("users.xml");
        XmlNodeList? userNodes = xmlDoc.GetElementsByTagName("User");
        if (userNodes != null)
            foreach (XmlNode node in userNodes)
                Console.WriteLine($"Name: {node["Name"]?.InnerText}, Age: {node["Age"]?.InnerText}, City: {node["City"]?.InnerText}");

        Console.WriteLine("\n========================================");
        Console.WriteLine("TASK 2: Deserialize All Entries with Loop");
        Console.WriteLine("========================================\n");
        List<User> allUsers = JsonConvert.DeserializeObject<List<User>>(File.ReadAllText(jsonPath)) ?? new List<User>();
        Console.WriteLine($"Total users found: {allUsers.Count}\n");
        for (int i = 0; i < allUsers.Count; i++)
        {
            Console.WriteLine($"--- User #{i + 1} ---");
            Console.WriteLine($"  Name : {allUsers[i].Name}");
            Console.WriteLine($"  Age  : {allUsers[i].Age}");
            Console.WriteLine($"  City : {allUsers[i].City}");
        }
        Console.WriteLine("\n--- Same data using foreach ---");
        foreach (User user in allUsers)
            Console.WriteLine($"{user.Name} | Age: {user.Age} | City: {user.City}");

        Console.WriteLine("\n========================================");
        Console.WriteLine("TASK 3: Inheritance - Specialized User Types");
        Console.WriteLine("========================================\n");
        AdminUser admin = new AdminUser { Name = "Alice Brown", Age = 35, City = "Toronto", Department = "IT", AccessLevel = 5 };
        RegularUser r1 = new RegularUser { Name = "John Doe", Age = 30, City = "New York", SubscriptionPlan = "Premium" };
        RegularUser r2 = new RegularUser { Name = "Jane Smith", Age = 25, City = "London", SubscriptionPlan = "Free" };
        List<User> task3Users = new List<User> { admin, r1, r2 };
        Console.WriteLine("--- All Users (polymorphic display) ---");
        foreach (User u in task3Users) u.DisplayInfo();
        Console.WriteLine($"\nTotal users  : {task3Users.Count}");
        Console.WriteLine($"Admin users  : {task3Users.FindAll(u => u.UserType == "admin").Count}");
        Console.WriteLine($"Regular users: {task3Users.FindAll(u => u.UserType == "user").Count}");

        Console.WriteLine("\n========================================");
        Console.WriteLine("TASK 4: Deserialize user_types.json");
        Console.WriteLine("========================================\n");
        JArray jsonArray = JArray.Parse(File.ReadAllText("user_types.json"));
        List<User> typedUsers = new List<User>();
        foreach (JObject obj in jsonArray)
        {
            string? type = obj["UserType"]?.ToString();
            if (type == "admin") typedUsers.Add(obj.ToObject<AdminUser>() ?? new AdminUser());
            else if (type == "user") typedUsers.Add(obj.ToObject<RegularUser>() ?? new RegularUser());
            else typedUsers.Add(obj.ToObject<User>() ?? new User());
        }
        Console.WriteLine($"Loaded {typedUsers.Count} users from user_types.json:\n");
        foreach (User user in typedUsers) user.DisplayInfo();
        Console.WriteLine("\n--- Summary ---");
        foreach (User u in typedUsers) Console.WriteLine($"{u.Name} is a {u.UserType}");
    }
}
