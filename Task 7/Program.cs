using Microsoft.VisualBasic;
using System;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using System.Numerics;
using System.Runtime.Intrinsics.X86;

namespace Task_7
{


    #region Part 01 : Theoretical Questions

    #region Question 1
    //a) What is Abstraction in Object-Oriented Programming?
    //Abstraction means hiding complex details and showing only necessary details to the user

    //b) Why is abstraction considered one of the four pillars of OOP?
    //Because it makes the code simpler and easier to use by hiding unnecessary details.
    #endregion

    #region Question 2
    // a) What is the difference between an Abstract Class and an Interface?
    // - Abstract Class: Can have fields, constructors, and methods with or without implementation.
    // - Interface: Defines a contract that a class must follow.

    // b) When would you choose an Interface instead of an Abstract Class?
    // When different classes need to follow the same rules but are not related to each other.

    // c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
    // - Abstract Classes: No, a class can inherit from only one class.
    // - Interfaces: Yes, a class can implement multiple interfaces.

    #endregion


    #endregion



    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

    public class DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
    }

    public abstract class Shipment
    {
        public string TrackingCode { get; }
        public string Description { get; private set; }
        public decimal Weight { get; private set; }
        public decimal DeliveryFee { get; private set; }
        public DeliveryAddress Destination { get; private set; }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber)
        {
            TrackingCode = trackingCode;

            if (!string.IsNullOrWhiteSpace(description))
                Description = description;
            else
                Description = "Unknown";

            if (weight > 0)
                Weight = weight;
            else
                Weight = 1;

            if (deliveryFee > 0)
                DeliveryFee = deliveryFee;
            else
                DeliveryFee = 50;

            Destination = new DeliveryAddress(city, street, buildingNumber);
        }

        public abstract decimal EstimatedCost { get; }

        public abstract void PrintShipment();

        public void UpdateDescription(string description)
        {
            if (!string.IsNullOrWhiteSpace(description))
                Description = description;
        }

        public void UpdateDeliveryFee(decimal fee)
        {
            if (fee > 0)
                DeliveryFee = fee;
        }

        public void UpdateWeight(decimal weight)
        {
            if (weight > 0)
                Weight = weight;
        }

        public void UpdateWeight(decimal weight, decimal packingWeight)
        {
            if (weight > 0 && packingWeight >= 0)
                Weight = weight + packingWeight;
        }
    }

    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Standard Shipment\n");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }

    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        public decimal ExtraFee { get; private set; }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
            if (extraFee >= 0)
                ExtraFee = extraFee;
            else
                ExtraFee = 0;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5 + ExtraFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Express Shipment\n");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        public string DestinationCountry { get; private set; }
        public decimal CustomsFee { get; private set; }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber, string country, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
            if (!string.IsNullOrWhiteSpace(country))
                DestinationCountry = country;
            else
                DestinationCountry = "Unknown";

            if (customsFee >= 0)
                CustomsFee = customsFee;
            else
                CustomsFee = 0;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5 + CustomsFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"International Shipment\n");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report: {TrackingCode} - {DestinationCountry}");
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber, string country, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber, country, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"Priority Customs Report: {TrackingCode} - {DestinationCountry}");
        }
    }

    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Completed Shipment\n");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
            Console.WriteLine("\nShipment Printed Successfully.\n");
        }
    }

    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine($"{shipment.GetTrackingStatus()}\n");
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            string type = shipment.GetType().Name.Replace("Shipment", "");
            Console.WriteLine($"{type} Shipment Insurance : {shipment.CalculateInsurance().ToString("F2")} EGP\n");
        }
    }

    public class DeliveryCenter
    {
        public string CenterName { get; set; }
        public Driver Driver { get; set; }

        private Shipment[] shipments = new Shipment[20];

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];
                return null;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < shipments.Length - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }
                    shipments[shipments.Length - 1] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("===========================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("===========================\n");

            bool first = true;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    if (!first)
                        Console.WriteLine("\n------------------------------------------\n");

                    shipments[i].PrintShipment();
                    first = false;
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] is ITrackable)
                {
                    ITrackable trackable = (ITrackable)shipments[i];
                    Console.WriteLine(trackable.GetTrackingStatus() + "\n");
                }
            }
        }
    }

    class Program
    {
        static void Main()
        {
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, "Cairo", "Tahrir St", 10);
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, "Giza", "Haram St", 25, 30);
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, "Berlin", "Main St", 5, "Germany", 100);

            DeliveryCenter center = new DeliveryCenter("Cairo Center");
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintAllShipments();

            Console.WriteLine("\n===========================\n");
            Console.WriteLine("Tracking Status\n");

            ITrackable[] trackables = new ITrackable[3];
            trackables[0] = standard;
            trackables[1] = express;
            trackables[2] = international;

            for (int i = 0; i < trackables.Length; i++)
            {
                DeliveryReport.PrintShipment(trackables[i]);
            }

            Console.WriteLine("===========================\n");
            Console.WriteLine("Insurance\n");

            IInsurable[] insurables = new IInsurable[3];
            insurables[0] = standard;
            insurables[1] = express;
            insurables[2] = international;

            for (int i = 0; i < insurables.Length; i++)
            {
                DeliveryReport.PrintInsurance(insurables[i]);
            }

            Console.WriteLine("===========================\n");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
        }
    }
}
