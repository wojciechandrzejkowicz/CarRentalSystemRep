using CarRentalSystem.Interfaces;

namespace CarRentalSystem.Models;

public class Truck : Vehicle, IRentable
{
    public Truck(string brand, decimal rate)
        : base(brand, rate)
    {
    }

    public override decimal CalculateRentalCost(int days)
    {
        return (DailyRate * days) + 200;
    }

    public void Rent()
    {
        IsRented = true;
    }

    public void ReturnVehicle()
    {
        IsRented = false;
    }
}