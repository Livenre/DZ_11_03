using System;
using System.Reflection;
using System.Text;

[AttributeUsage(AttributeTargets.Property)]
public class RequiredAttribute : Attribute
{
    public string Message { get; }
    public RequiredAttribute(string message = "Поле обов’язкове") => Message = message;
}

public class User
{
    [Required("Ім’я обов’язкове")]
    public string Name { get; set; }
    [Required("Email обов’язковий")]
    public string Email { get; set; }
    [Required("Пароль обов’язковий")]
    public string Password { get; set; }
}

public static class Validator
{
    public static void Validate(object obj)
    {
        Type t = obj.GetType();
        foreach (var prop in t.GetProperties())
        {
            var req = prop.GetCustomAttribute<RequiredAttribute>();
            if (req == null) continue;

            object? value = prop.GetValue(obj);
            bool isEmpty = value == null || string.IsNullOrWhiteSpace(value.ToString());

            if (isEmpty)
            {
                Console.WriteLine($"Помилка у '{prop.Name}': {req.Message}");
            }
        }
    }
}

internal static class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var user1 = new User { Name = "", Email = "wdw", Password = "123" };
        var user2 = new User { Name = "Cris", Email = "", Password = "123" };
        var user3 = new User { Name = "Jora", Email = "wdw", Password = "" };
        var user4 = new User { Name = "", Email = "", Password = "" };

        Console.WriteLine($"У юзера {user1.Name}: ");
        Validator.Validate(user1);
        Console.WriteLine("\n");

        Console.WriteLine($"У юзера {user2.Name}: ");
        Validator.Validate(user2);
        Console.WriteLine("\n");

        Console.WriteLine($"У юзера {user3.Name}: ");
        Validator.Validate(user3);
        Console.WriteLine("\n");

        Console.WriteLine($"У юзера {user4.Name}: ");
        Validator.Validate(user4);
        Console.WriteLine("\n");
    }
}
