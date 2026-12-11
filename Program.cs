using System.Numerics;
using System.Text;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RouteAssignment2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1

            #region Q1
            //A)

            //Overloading is the same method name with different parameters, usually in one class, resolved at compile time.
            //Overriding is a child class replacing a base virtual method with the same signature, resolved at run time.
            #endregion

            #region b)
            //Static binding is decided at compile time from the reference type(overloaded, non -virtual and static methods).
            //Dynamic binding is decided at run time from the actual object type(virtual/override methods)
            #endregion

            #region Question 2
            //Sealed class: it cannot be inherited.
            //Sealed class vs sealed method: a sealed class blocks inheritance entirely.A sealed method(sealed override) lives in a class that can still be inherited, but that one method can't be overridden further.
            //Can a sealed method be overridden? No, because sealed ends the override chain there, and a child that tries gets a compile error.
            #endregion
            #endregion

            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");
            DeliveryCenter center = new DeliveryCenter("Cairo Delivery Center");
            center.Driver = driver;

            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80,
                new DeliveryAddress("Cairo", "Taha Hussein", 3));
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60,
                new DeliveryAddress("Giza", "Pyramids St", 12), 30);
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120,
                new DeliveryAddress("Alexandria", "Corniche", 7), 100, "Germany");

            // g: add all shipments
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintAllShipments();

            Console.WriteLine("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);

            Console.WriteLine("Updating Weight...\n");
            Console.WriteLine($"Original Weight : {standard.weight} KG");
            standard.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standard.weight} KG");
            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.weight} KG");


            Console.WriteLine("Printing Using Shipment[]...");
            Shipment[] shipments = { standard, express, international };
            foreach (Shipment s in shipments)
            {
                Console.WriteLine(s.PrintShipment()); 
            }
            ;

            // l: sealed class and sealed method
            Console.WriteLine("Sealed Class / Sealed Method Demo...");
            CompletedShipment completed = new CompletedShipment("SH004", "Keyboard", 1, 40,
                new DeliveryAddress("Cairo", "Nasr City", 5));
            Console.WriteLine(completed.PrintShipment());

            PriorityInternationalShipment priority = new PriorityInternationalShipment("SH005", "Camera", 2, 150,
                new DeliveryAddress("Cairo", "Zamalek", 9), 60, "France");
            Console.WriteLine(priority.GenerateCustomsReport());
        }

        public struct DeliveryAddress
        {
            public string City;
            public string Street;
            public int BuildingNumber;
            public DeliveryAddress(string City, string Street, int BuildingNumber)
            {
                this.City = City;
                this.Street = Street;
                this.BuildingNumber = BuildingNumber;
            }
            public string GetFullAddress()
            {
                return $"{City},{Street},{BuildingNumber}";
            }
        }

        // ===================== Aggregation: Driver exists independently of DeliveryCenter =====================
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

        public class Shipment
        {
            // valid defaults, so an invalid constructor argument keeps a valid value
            private string TrackingCode = "UNKNOWN";
            private string Description = "Unknown";
            protected decimal Weight = 1;
            protected decimal DeliveryFee = 50;
            private DeliveryAddress Destination;

            public string trackingCode
            {
                get
                {
                    return TrackingCode;
                }
                init
                {
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        TrackingCode = value;
                    }
                }
            }
            public string description
            {
                get
                {
                    return Description;
                }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        Description = value;
                }
            }
            public decimal weight
            {
                get
                {
                    return Weight;
                }
                set
                {
                    if (value > 0)
                    {
                        Weight = value;
                    }
                }
            }
            public decimal deliveryFee
            {
                get
                {
                    return DeliveryFee;
                }
                private set
                {
                    if (value > 0)
                    {
                        DeliveryFee = value;
                    }
                }
            }
            public DeliveryAddress destination
            {
                get
                {
                    return Destination;
                }
                set
                {
                    Destination = value;
                }
            }

            // virtual property: each derived class may calculate its own cost
            public virtual decimal EstimatedCost
            {
                get
                {
                    return DeliveryFee + (Weight * 5);
                }
            }

            // heading used by PrintShipment() and DeliveryHelper
            public virtual string Title
            {
                get
                {
                    return "Shipment";
                }
            }

            public Shipment(string TrackingCode)
            {
                this.trackingCode = TrackingCode;
                Description = "Unknown";
                Weight = 1;
                DeliveryFee = 50;
                Destination = new DeliveryAddress("Cairo", "Taha Hussein", 3);
            }
            public Shipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination)
            {
                // go through the properties so the validation rules apply
                this.trackingCode = TrackingCode;
                this.description = Description;
                this.weight = Weight;
                this.deliveryFee = DeliveryFee;
                this.Destination = Destination;
            }
            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                {
                    DeliveryFee = newFee;
                }
            }

            // ---- Method Overloading: same name, different parameter lists ----
            // 1) updates the weight
            public void UpdateWeight(decimal newWeight)
            {
                if (newWeight > 0)
                {
                    Weight = newWeight;
                }
            }
            // 2) updates the weight after adding the extra packing weight
            public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
            {
                if (newWeight > 0 && extraPackingWeight >= 0)
                {
                    Weight = newWeight + extraPackingWeight;
                }
            }

            // shared lines (title, tracking code ... delivery fee) so children don't repeat them
            protected string BasicInfo()
            {
                return $"{Title}\nTracking Code : {TrackingCode}\nDescription : {Description}\n" +
                       $"Weight : {Weight} KG\nDelivery Fee : {DeliveryFee} EGP";
            }
            protected string CostLine()
            {
                return $"Estimated Cost : {EstimatedCost} EGP";
            }

            // virtual method: every child overrides it
            public virtual string PrintShipment()
            {
                return BasicInfo() + "\n" + CostLine();
            }
        }

        public class StandardShipment : Shipment
        {
            // constructor chaining: base(...) does the initialization
            public StandardShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination) :
                base(TrackingCode, Description, Weight, DeliveryFee, Destination)
            {
            }

            // EstimatedCost is inherited unmodified
            public override string Title
            {
                get
                {
                    return "Standard Shipment";
                }
            }
            public override string PrintShipment()
            {
                return BasicInfo() + "\n" + CostLine();
            }
        }

        public class ExpressShipment : Shipment
        {
            private decimal ExtraFee;
            public ExpressShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, decimal ExtraFee) :
                base(TrackingCode, Description, Weight, DeliveryFee, Destination)
            {
                this.extraFee = ExtraFee;
            }
            public decimal extraFee
            {
                get
                {
                    return ExtraFee;
                }
                set
                {
                    if (value >= 0)
                    {
                        ExtraFee = value;
                    }
                }
            }
            public override string Title
            {
                get
                {
                    return "Express Shipment";
                }
            }
            public override decimal EstimatedCost
            {
                get
                {
                    return DeliveryFee + (Weight * 5) + ExtraFee;
                }
            }
            public override string PrintShipment()
            {
                return BasicInfo() + $"\nExtra Fee : {ExtraFee} EGP\n" + CostLine();
            }
        }

        public class InternationalShipment : Shipment
        {
            private string DestinationCountry = "Unknown";
            private decimal CustomsFee;

            public string destinationCountry
            {
                get
                {
                    return DestinationCountry;
                }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        DestinationCountry = value;
                    }
                }
            }
            public decimal customsFee
            {
                get
                {
                    return CustomsFee;
                }
                set
                {
                    if (value >= 0)
                    {
                        CustomsFee = value;
                    }
                }
            }
            public InternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination,
                decimal CustomsFee, string DestinationCountry) :
                base(TrackingCode, Description, Weight, DeliveryFee, Destination)
            {
                this.destinationCountry = DestinationCountry;
                this.customsFee = CustomsFee;
            }
            public override string Title
            {
                get
                {
                    return "International Shipment";
                }
            }
            public override decimal EstimatedCost
            {
                get
                {
                    return DeliveryFee + (Weight * 5) + CustomsFee;
                }
            }
            public override string PrintShipment()
            {
                return BasicInfo() + $"\nDestination Country : {DestinationCountry}\nCustoms Fee : {CustomsFee} EGP\n" + CostLine();
            }

            // virtual so a child may override it (PriorityInternationalShipment seals its override)
            public virtual string GenerateCustomsReport()
            {
                return $"Customs Report: {trackingCode} to {DestinationCountry}, customs fee {CustomsFee} EGP.";
            }
        }

        public class PriorityInternationalShipment : InternationalShipment
        {
            public PriorityInternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination,
                decimal CustomsFee, string DestinationCountry) :
                base(TrackingCode, Description, Weight, DeliveryFee, Destination, CustomsFee, DestinationCountry)
            {
            }
            public override string Title
            {
                get
                {
                    return "Priority International Shipment";
                }
            }

            // sealed method: overrides the parent's version, but no further child can override this one
            public sealed override string GenerateCustomsReport()
            {
                return $"PRIORITY Customs Report: {trackingCode} to {destinationCountry}, customs fee {customsFee} EGP (fast-track).";
            }
        }

        // sealed class: cannot be inherited from
        public sealed class CompletedShipment : Shipment
        {
            public CompletedShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination) :
                base(TrackingCode, Description, Weight, DeliveryFee, Destination)
            {
            }
            public override string Title
            {
                get
                {
                    return "Completed Shipment";
                }
            }
            public override string PrintShipment()
            {
                return BasicInfo() + "\n" + CostLine() + "\nStatus : Delivered";
            }
        }

        // static helper: the object's real type decides which PrintShipment() runs
        public static class DeliveryHelper
        {
            public static void PrintShipmentDetails(Shipment shipment)
            {
                Console.WriteLine(shipment.PrintShipment());
                Console.WriteLine($"{shipment.Title} Printed Successfully.");
            }
        }

        public class DeliveryCenter
        {
            public int size = 20;
            public string CenterName;
            private Shipment[] shipments;

            // Aggregation: the driver is created outside and only referenced here
            public Driver? Driver { get; set; }

            public DeliveryCenter(string CenterName)
            {
                this.CenterName = CenterName;
                shipments = new Shipment[size];
            }
            public Shipment this[int index]
            {
                get
                {
                    if (shipments != null && index < shipments.Length && index >= 0)
                    {
                        return shipments[index];
                    }
                    else
                    {
                        return default;
                    }
                }
                set
                {
                    if (shipments != null && index < shipments.Length && index >= 0)
                    {
                        shipments[index] = value;
                    }
                }
            }
            public Shipment this[string TrackingCode]
            {
                get
                {
                    for (int i = 0; i < shipments.Length; i++)
                    {
                        // empty slots are null, so check before touching trackingCode
                        if (shipments[i] != null && TrackingCode == shipments[i].trackingCode)
                        {
                            return shipments[i];
                        }
                    }
                    return null;
                }
            }
            public bool AddShipment(Shipment shipment)
            {
                if (shipments == null)
                    return false;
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
            public bool RemoveShipment(string TrackingCode)
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].trackingCode == TrackingCode)
                    {
                        shipments[i] = null;
                        return true;
                    }
                }
                return false;
            }

            // no type checking: shipment.PrintShipment() is resolved per object at runtime (dynamic binding)
            public void PrintAllShipments()
            {
                Console.WriteLine("==========================================");
                Console.WriteLine("Delivery Center");
                Console.WriteLine("==========================================");
                Console.WriteLine($"Driver : {(Driver != null ? Driver.FullName : "Not assigned")}");

                bool any = false;
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null)
                    {
                        Console.WriteLine("------------------------------------------");
                        Console.WriteLine(shipments[i].PrintShipment());
                        any = true;
                    }
                }
                if (!any)
                    Console.WriteLine("(no shipments)");
                Console.WriteLine("==========================================");
            }
        }
    }
}