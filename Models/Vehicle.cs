namespace CarRentalSystem.Models;

public abstract class Vehicle
{
    public static int VehicleCount { get; private set; }

    public string Brand { get; set; }

    public decimal DailyRate { get; set; }

    public bool IsRented { get; set; }

    protected Vehicle(string brand, decimal dailyRate)
    {
        Brand = brand;
        DailyRate = dailyRate;
        VehicleCount++;
    }

    public abstract decimal CalculateRentalCost(int days);

    public override string ToString()
    {
        return $"{Brand} - {DailyRate:C}/day";
    }

    public static bool operator ==(Vehicle a, Vehicle b)
    {
        if (ReferenceEquals(a, b))
            return true;

        if (a is null || b is null)
            return false;

        return a.Brand == b.Brand;
    }

    public static bool operator !=(Vehicle a, Vehicle b)
    {
        return !(a == b);
    }

    public override bool Equals(object? obj)
    {
        return obj is Vehicle vehicle &&
               Brand == vehicle.Brand;
    }

    public override int GetHashCode()
    {
        return Brand.GetHashCode();
    }
}