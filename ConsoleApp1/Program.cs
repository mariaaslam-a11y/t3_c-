using System;
using System.Collections.Generic;

namespace ToolVehicleTaxManagement
{
    // Base abstract class for all tool vehicles
    public abstract class ToolVehicle
    {
        public int VehicleID { get; set; }
        public string RegNo { get; set; }
        public string Model { get; set; }
        public string Brand { get; set; }
        public decimal BasePrice { get; set; }
        public string VehicleType { get; set; }

        // Static Properties
        public static int TotalVehicles = 0;
        public static int TotalTaxPayingVehicles = 0;
        public static int TotalNonTaxPayingVehicles = 0;
        public static decimal TotalTaxCollected = 0;

        public ToolVehicle(int vehicleID, string regNo, string model,
                           string brand, decimal basePrice, string vehicleType)
        {
            VehicleID = vehicleID;
            RegNo = regNo;
            Model = model;
            Brand = brand;
            BasePrice = basePrice;
            VehicleType = vehicleType;

            TotalVehicles++;
        }

        public abstract void PayTax();

        public void PassWithoutPaying()
        {
            TotalNonTaxPayingVehicles++;
            Console.WriteLine($"{VehicleType} passed without paying tax.");
        }
    }

    // Car Class
    public class Car : ToolVehicle
    {
        public Car(int id, string regNo, string model,
                   string brand, decimal price)
            : base(id, regNo, model, brand, price, "Car")
        {
        }

        public override void PayTax()
        {
            decimal tax = 2;
            TotalTaxCollected += tax;
            TotalTaxPayingVehicles++;

            Console.WriteLine($"Car Tax Paid: ${tax}");
        }
    }

    // Bike Class
    public class Bike : ToolVehicle
    {
        public Bike(int id, string regNo, string model,
                    string brand, decimal price)
            : base(id, regNo, model, brand, price, "Bike")
        {
        }

        public override void PayTax()
        {
            decimal tax = 1;
            TotalTaxCollected += tax;
            TotalTaxPayingVehicles++;

            Console.WriteLine($"Bike Tax Paid: ${tax}");
        }
    }

    // Heavy Vehicle Class
    public class HeavyVehicle : ToolVehicle
    {
        public HeavyVehicle(int id, string regNo, string model,
                            string brand, decimal price)
            : base(id, regNo, model, brand, price, "Heavy Vehicle")
        {
        }

        public override void PayTax()
        {
            decimal tax = 4;
            TotalTaxCollected += tax;
            TotalTaxPayingVehicles++;

            Console.WriteLine($"Heavy Vehicle Tax Paid: ${tax}");
        }
    }

    class Program
    {
        static List<ToolVehicle> vehicles = new List<ToolVehicle>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n===== TOOL VEHICLE TAX MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Add Car");
                Console.WriteLine("2. Add Bike");
                Console.WriteLine("3. Add Heavy Vehicle");
                Console.WriteLine("4. Show Report");
                Console.WriteLine("5. Exit");
                Console.Write("Enter Choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddVehicle("Car");
                        break;

                    case 2:
                        AddVehicle("Bike");
                        break;

                    case 3:
                        AddVehicle("Heavy");
                        break;

                    case 4:
                        ShowReport();
                        break;

                    case 5:
                        return;

                    default:
                        Console.WriteLine("Invalid Choice!");
                        break;
                }
            }
        }

        static void AddVehicle(string type)
        {
            Console.Write("Vehicle ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Registration No: ");
            string regNo = Console.ReadLine();

            Console.Write("Model: ");
            string model = Console.ReadLine();

            Console.Write("Brand: ");
            string brand = Console.ReadLine();

            Console.Write("Base Price: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            ToolVehicle vehicle = null;

            if (type == "Car")
                vehicle = new Car(id, regNo, model, brand, price);

            else if (type == "Bike")
                vehicle = new Bike(id, regNo, model, brand, price);

            else if (type == "Heavy")
                vehicle = new HeavyVehicle(id, regNo, model, brand, price);

            vehicles.Add(vehicle);

            Console.Write("Pay Tax? (Y/N): ");
            string answer = Console.ReadLine().ToUpper();

            if (answer == "Y")
                vehicle.PayTax();
            else
                vehicle.PassWithoutPaying();

            Console.WriteLine("Vehicle Added Successfully!");
        }

        static void ShowReport()
        {
            Console.WriteLine("\n===== REPORT =====");
            Console.WriteLine($"Total Vehicles: {ToolVehicle.TotalVehicles}");
            Console.WriteLine($"Tax Paying Vehicles: {ToolVehicle.TotalTaxPayingVehicles}");
            Console.WriteLine($"Non Tax Paying Vehicles: {ToolVehicle.TotalNonTaxPayingVehicles}");
            Console.WriteLine($"Total Tax Collected: ${ToolVehicle.TotalTaxCollected}");
        }
    }
}