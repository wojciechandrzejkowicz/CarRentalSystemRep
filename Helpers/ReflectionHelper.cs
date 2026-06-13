namespace CarRentalSystem.Helpers;

public static class ReflectionHelper
{
    public static void PrintProperties(object obj)
    {
        Type type = obj.GetType();

        Console.WriteLine($"Type: {type.Name}");
        Console.WriteLine();

        foreach (var property in type.GetProperties())
        {
            Console.WriteLine(
                $"{property.Name}: {property.GetValue(obj)}");
        }
    }
}