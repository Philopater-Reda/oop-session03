using System;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace SmartDeliveryAndPaymentSystemExact
{
    /* =========================================================================
     * ASSIGNMENT 03 - PART 01: THEORETICAL QUESTIONS
     * =========================================================================
     * Q1: Overloading, Overriding, and Binding
     * a) What is the difference between Method Overloading and Method Overriding?
     *    - Method Overloading (Compile-time polymorphism): Defining multiple methods
     *      with the same name in the same class (or derived class) with different
     *      parameter lists (number, types, or order of parameters).
     *    - Method Overriding (Runtime polymorphism): Redefining a virtual, abstract,
     *      or override method in a derived class using the `override` keyword with
     *      the exact same signature.
     *
     * b) What is the difference between Static Binding and Dynamic Binding?
     *    - Static (Early) Binding: The method call is resolved at compile time based
     *      on the declared/compile-time type of the variable or expression.
     *    - Dynamic (Late) Binding: The actual overridden implementation is resolved
     *      at runtime based on the actual object type on the heap.
     *
     * Q2: Sealed Classes and Methods
     * a) What is the purpose of the sealed keyword when applied to a class?
     *    - It prevents any other class from inheriting from that class.
     *
     * b) What is the difference between a sealed class and a sealed method?
     *    - A `sealed class` cannot be inherited by any class at all.
     *    - A `sealed method` (which must also be an `override`) stops further
     *      overriding of that specific method in derived classes, while the class
     *      itself can still be inherited.
     *
     * c) Can a sealed method be overridden? Why?
     *    - No, because `sealed` explicitly ends the override chain for that method
     *      in any subsequent derived class.
     * ========================================================================= */

    // Composition: Every Shipment owns one DeliveryAddress
    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = string.IsNullOrWhiteSpace(city) ? "Unknown" : city.Trim();
            Street = string.IsNullOrWhiteSpace(street) ? "Unknown" : street.Trim();
            BuildingNumber = buildingNumber > 0 ? buildingNumber : 1;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    // Aggregation: Driver exists independently of DeliveryCenter
    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = string.IsNullOrWhiteSpace(fullName) ? "Unknown Driver" : fullName.Trim();
            PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? "N/A" : phoneNumber.Trim();
        }
    }

    // 1. Shipment Class (Base Class)
    public class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value.Trim();
                }
                else if (string.IsNullOrWhiteSpace(trackingCode))
                {
                    trackingCode = "N/A";
                }
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value.Trim();
                }
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        // Composition: owned DeliveryAddress
        public DeliveryAddress Address { get; set; }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5m); }
        }

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1m, 50m, new DeliveryAddress("Cairo", "Default Street", 1))
        {
        }

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress address)
        {
            TrackingCode = !string.IsNullOrWhiteSpace(trackingCode) ? trackingCode.Trim() : "N/A";
            this.description = !string.IsNullOrWhiteSpace(description) ? description.Trim() : "Unknown";
            this.weight = weight > 0 ? weight : 1m;
            this.deliveryFee = deliveryFee > 0 ? deliveryFee : 50m;
            Address = address;
        }

        // Method Overloading #1: updates shipment weight
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                weight = newWeight;
            }
        }

        // Method Overloading #2: updates shipment weight after adding extra packing weight
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (extraPackingWeight < 0)
            {
                extraPackingWeight = 0m;
            }

            decimal totalWeight = newWeight + extraPackingWeight;
            if (totalWeight > 0)
            {
                weight = totalWeight;
            }
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryFee = newFee;
            }
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    // StandardShipment: uses inherited EstimatedCost, overrides PrintShipment()
    public class StandardShipment : Shipment
    {
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress address)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    // ExpressShipment: overrides EstimatedCost + PrintShipment(), adds ExtraFee
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5m) + ExtraFee; }
        }

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress address,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
            this.extraFee = extraFee >= 0 ? extraFee : 0m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    // InternationalShipment: overrides EstimatedCost + PrintShipment(), adds DestinationCountry & CustomsFee, virtual GenerateCustomsReport()
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value.Trim();
                }
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                {
                    customsFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5m) + CustomsFee; }
        }

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress address,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
            this.destinationCountry = !string.IsNullOrWhiteSpace(destinationCountry)
                ? destinationCountry.Trim()
                : "International";
            this.customsFee = customsFee >= 0 ? customsFee : 0m;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report - Tracking: {TrackingCode}, Country: {DestinationCountry}, Customs Fee: {CustomsFee} EGP");
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Description        : {Description}");
            Console.WriteLine($"Weight             : {Weight} KG");
            Console.WriteLine($"Delivery Fee       : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee        : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        }
    }

    // 9. Sealed Method in PriorityInternationalShipment
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress address,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, address, destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"Priority Customs Report - Tracking: {TrackingCode}, Country: {DestinationCountry}, Customs Fee: {CustomsFee} EGP");
        }
    }

    // 8. Sealed Class CompletedShipment
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress address)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            base.PrintShipment();
        }
    }

    // 7. DeliveryHelper static class
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment != null)
            {
                shipment.PrintShipment();
            }
        }
    }

    // 6. DeliveryCenter Class
    public class DeliveryCenter
    {
        private readonly Shipment[] shipments;
        private int count;

        public string CenterName { get; set; }
        public Driver Driver { get; set; }

        public DeliveryCenter(string centerName = "Main Center")
        {
            CenterName = !string.IsNullOrWhiteSpace(centerName) ? centerName.Trim() : "Main Center";
            shipments = new Shipment[20];
            count = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                {
                    return null;
                }
                return shipments[index];
            }
            set
            {
                if (index >= 0 && index < count && value != null)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                {
                    return null;
                }

                for (int i = 0; i < count; i++)
                {
                    if (shipments[i] != null &&
                        string.Equals(shipments[i].TrackingCode, trackingCode.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        return shipments[i];
                    }
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || count >= shipments.Length)
            {
                return false;
            }

            shipments[count] = shipment;
            count++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                return false;
            }

            for (int i = 0; i < count; i++)
            {
                if (shipments[i] != null &&
                    string.Equals(shipments[i].TrackingCode, trackingCode.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }
                    shipments[count - 1] = null;
                    count--;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("Delivery Center");
            if (Driver != null)
            {
                Console.WriteLine($"Driver: {Driver.FullName}");
            }

            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                }
            }
        }
    }

    /* =========================================================================
     * PRACTICE TASK: PAYMENT SYSTEM
     * ========================================================================= */
    public class PaymentMethod
    {
        public decimal Balance { get; protected set; }

        public PaymentMethod(decimal balance)
        {
            Balance = balance;
        }

        public virtual bool Charge(decimal amount)
        {
            if (amount <= 0 || Balance < amount)
            {
                return false;
            }

            Balance -= amount;
            return true;
        }
    }

    public class DebitCard : PaymentMethod
    {
        public DebitCard(decimal balance) : base(balance)
        {
        }
        // Uses default Charge() behavior without needing an override
    }

    public class CreditCard : PaymentMethod
    {
        private readonly decimal limit;

        public CreditCard(decimal balance, decimal limit) : base(balance)
        {
            this.limit = limit;
        }

        public override bool Charge(decimal amount)
        {
            if (amount <= 0 || Balance - amount < -limit)
            {
                return false;
            }

            Balance -= amount;
            return true;
        }
    }

    class Program
    {
        // 5. ProcessPayment function
        static bool ProcessPayment(PaymentMethod paymentMethod, decimal amount)
        {
            return paymentMethod.Charge(amount);
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // 10. Main() Checklist (Assignment 03)
            // a. Create a Driver
            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");

            // b. Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter("Cairo Center");

            // c. Assign the Driver to the DeliveryCenter
            center.Driver = driver;

            // d. Create one StandardShipment
            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3m, 80m, new DeliveryAddress("Cairo", "Tahrir Street", 15));

            // e. Create one ExpressShipment
            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2m, 60m, new DeliveryAddress("Cairo", "Nasr City", 10), 30m);

            // f. Create one InternationalShipment
            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8m, 120m, new DeliveryAddress("Berlin", "Alexanderplatz", 5), "Germany", 100m);

            // g. Add all shipments to the DeliveryCenter
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // h. Print all shipments using PrintAllShipments()
            center.PrintAllShipments();

            // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment
            Console.WriteLine("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("Standard Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("Express Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("International Shipment Printed Successfully.");

            // j. Demonstrate both versions of UpdateWeight()
            Console.WriteLine("Updating Weight.");
            Console.WriteLine($"Original Weight: {standard.Weight} KG");
            standard.UpdateWeight(5m);
            Console.WriteLine($"Updated Weight: {standard.Weight} KG");
            standard.UpdateWeight(5m, 0.5m);
            Console.WriteLine($"Updated Weight After Packing: {standard.Weight} KG");

            // k. Build a Shipment[] holding mixed types and print all of them in a loop
            Console.WriteLine("Printing Using Shipment []");
            Shipment[] shipmentsArray = { standard, express, international };
            foreach (Shipment s in shipmentsArray)
            {
                s.PrintShipment();
            }

            // l. Demonstrate the sealed class and sealed method
            CompletedShipment completed = new CompletedShipment(
                "SH004", "Books", 2m, 50m, new DeliveryAddress("Giza", "Haram Street", 20));
            completed.PrintShipment();

            PriorityInternationalShipment priorityIntl = new PriorityInternationalShipment(
                "SH005", "Documents", 1m, 100m, new DeliveryAddress("Dubai", "Sheikh Zayed", 1), "UAE", 50m);
            priorityIntl.GenerateCustomsReport();

            // Practice Task Test (6. Test it)
            Console.WriteLine("--- Payment System Test ---");
            CreditCard creditCard = new CreditCard(500m, 300m);
            bool creditResult = ProcessPayment(creditCard, 700m);
            Console.WriteLine($"CreditCard -> Success: {creditResult}, Remaining Balance: {creditCard.Balance}");

            DebitCard debitCard = new DebitCard(500m);
            bool debitResult = ProcessPayment(debitCard, 700m);
            Console.WriteLine($"DebitCard  -> Success: {debitResult}, Remaining Balance: {debitCard.Balance}");
        }
    }
}