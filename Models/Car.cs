using CarRentalSystem.Interfaces;

namespace CarRentalSystem.Models;

public class Car : Vehicle, IRentable
{
    public Car(string brand, decimal rate)
        : base(brand, rate)
    {
    }

    public override decimal CalculateRentalCost(int days)
    {
        return DailyRate * days;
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