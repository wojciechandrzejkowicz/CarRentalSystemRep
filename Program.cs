using CarRentalSystem.Helpers;
using CarRentalSystem.Models;
using CarRentalSystem.Services;

RentalService rentalService = new();

rentalService.VehicleRented += message =>
{
    Console.WriteLine();
    Console.WriteLine($"EVENT: {message}");
};

rentalService.AddVehicle(
    new Car("Toyota Corolla", 150));

rentalService.AddVehicle(
    new Car("Honda Civic", 180));

rentalService.AddVehicle(
    new Truck("Volvo FH16", 400));

await rentalService.LoadVehiclesAsync();

bool running = true;

while (running)
{
    Console.WriteLine();
    Console.WriteLine("===== CAR RENTAL SYSTEM =====");
    Console.WriteLine("1. Show Vehicles");
    Console.WriteLine("2. Rent Vehicle");
    Console.WriteLine("3. Return Vehicle");
    Console.WriteLine("4. Calculate Rental Cost");
    Console.WriteLine("5. Reflection");
    Console.WriteLine("6. Vehicle Count");
    Console.WriteLine("0. Exit");
    Console.Write("Choice: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":

            for (int i = 0; i < rentalService.GetVehicles().Count; i++)
            {
                var vehicle = rentalService[i];

                Console.WriteLine(
                    $"{i}. {vehicle.Brand} | " +
                    $"Rate: {vehicle.DailyRate} PLN | " +
                    $"Rented: {vehicle.IsRented}");
            }

            break;

        case "2":

            Console.Write("Vehicle index: ");

            if (int.TryParse(Console.ReadLine(), out int rentIndex))
            {
                rentalService.RentVehicle(rentIndex);
            }
            else
            {
                Console.WriteLine("Invalid index.");
            }

            break;

        case "3":

            Console.Write("Vehicle index: ");

            if (int.TryParse(Console.ReadLine(), out int returnIndex))
            {
                rentalService.ReturnVehicle(returnIndex);
            }
            else
            {
                Console.WriteLine("Invalid index.");
            }

            break;

        case "4":

            Console.Write("Vehicle index: ");

            if (int.TryParse(Console.ReadLine(), out int costIndex))
            {
                if (costIndex >= 0 &&
                    costIndex < rentalService.GetVehicles().Count)
                {
                    Console.Write("Days: ");

                    if (int.TryParse(Console.ReadLine(), out int days))
                    {
                        decimal cost =
                            rentalService[costIndex]
                                .CalculateRentalCost(days);

                        Console.WriteLine(
                            $"Rental cost: {cost} PLN");
                    }
                    else
                    {
                        Console.WriteLine("Invalid number of days.");
                    }
                }
                else
                {
                    Console.WriteLine("Vehicle does not exist.");
                }
            }

            break;

        case "5":

            ReflectionHelper.PrintProperties(
                rentalService[0]);

            break;

        case "6":

            Console.WriteLine(
                $"Vehicles created: {Vehicle.VehicleCount}");

            break;

        case "0":

            running = false;

            break;

        default:

            Console.WriteLine("Invalid option.");

            break;
    }
}