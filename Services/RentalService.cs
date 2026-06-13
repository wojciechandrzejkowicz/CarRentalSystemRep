using CarRentalSystem.Models;

namespace CarRentalSystem.Services;

public class RentalService
{
    private readonly List<Vehicle> vehicles = new();

    public event Action<string>? VehicleRented;

    public Vehicle this[int index]
    {
        get => vehicles[index];
    }

    public void AddVehicle(Vehicle vehicle)
    {
        vehicles.Add(vehicle);
    }

    public List<Vehicle> GetVehicles()
    {
        return vehicles;
    }

    public void RentVehicle(int index)
    {
        if (index < 0 || index >= vehicles.Count)
            return;

        vehicles[index].IsRented = true;

        VehicleRented?.Invoke(
            $"{vehicles[index].Brand} has been rented.");
    }

    public void ReturnVehicle(int index)
    {
        if (index < 0 || index >= vehicles.Count)
            return;

        vehicles[index].IsRented = false;
    }

    public async Task LoadVehiclesAsync()
    {
        Console.WriteLine("Loading vehicles...");

        await Task.Delay(2000);

        Console.WriteLine("Vehicles loaded.");
    }
}