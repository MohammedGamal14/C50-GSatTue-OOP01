using static System.Runtime.InteropServices.JavaScript.JSType;

namespace oop1
{
    internal class Program
    {
        #region Question 1
        /* a) What happens when a DeliveryAddress variable is copied into another variable
              and the copy is modified?
           Answer: DeliveryAddress is a struct (value type). Copying it creates an independent
           copy of the data, so modifying the copy does NOT change the original.

           b) What happens when a Customer variable is copied into another variable
              and one variable modifies the object?
           Answer: Customer is a class (reference type). Copying the variable copies only the
           reference, so both variables point to the SAME object. A modification made through
           one variable is visible through the other. */
        #endregion

        #region Question 2
        /* a) Identify at least three problems with this design from an encapsulation perspective.
           Answer:
           1. All fields are public, so any code can read and change them directly.
           2. There is no validation: Weight and DeliveryFee can be zero or negative,
              and Description can be null or empty.
           3. There is no way to make a value read-only or to calculate a value automatically.
           4. Changing the internal data later would break all code that uses these fields.

           b) How can private fields and public properties improve this design?
           Answer: Private fields hide the data from outside code. Public properties control
           access: validation goes in the set accessor, read-only values use get only, and
           private set allows changes only from inside the struct. This keeps the object in a
           valid state and lets the internal implementation change without breaking other code. */
        #endregion

        #region DeliveryAddress
        /* Create a DeliveryAddress struct with City, Street, BuildingNumber,
           a constructor that initializes all fields, and GetFullAddress(). */
        public struct DeliveryAddress
        {
            public string City;
            public string Street;
            public int BuildingNumber;

            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                City = city;
                Street = street;
                BuildingNumber = buildingNumber;
            }

            public string GetFullAddress()
            {
                return BuildingNumber + " " + Street + ", " + City;
            }
        }
        #endregion

        #region Shipment
        /* Create a Shipment struct with private fields, validated properties,
           constructor overloading, UpdateDeliveryFee and PrintShipment. */
        public struct Shipment
        {
            private string trackingCode;
            private string description;
            private double weight;
            private decimal deliveryFee;

            public DeliveryAddress Destination { get; set; }

            // TrackingCode: read-only from outside the struct
            public string TrackingCode
            {
                get { return trackingCode; }
            }

            public string Description
            {
                get { return description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        description = value;
                    }
                }
            }

            public double Weight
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

            // DeliveryFee: public getter and private setter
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

            // EstimatedCost: calculated when requested, not stored in a field
            public decimal EstimatedCost
            {
                get { return DeliveryFee + ((decimal)Weight * 5); }
            }

            // First constructor: default values
            public Shipment(string trackingCode)
            {
                Destination = new DeliveryAddress("Unknown", "Unknown", 0);
                this.trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "UNKNOWN" : trackingCode;
                description = "Unknown";
                weight = 1;
                deliveryFee = 50;
            }

            // Second constructor: provided values (invalid values keep the defaults)
            public Shipment(string trackingCode, string description, double weight,
                            decimal deliveryFee, DeliveryAddress destination)
            {
                Destination = destination;
                this.trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "UNKNOWN" : trackingCode;
                this.description = "Unknown";
                this.weight = 1;
                this.deliveryFee = 50;

                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
            }

            // Updates the fee only when newFee is greater than 0
            public void UpdateDeliveryFee(decimal newFee)
            {
                DeliveryFee = newFee;
            }

            public void PrintShipment()
            {
                Console.WriteLine("Tracking Code: " + TrackingCode);
                Console.WriteLine("Description: " + Description);
                Console.WriteLine("Weight: " + Weight + " KG");
                Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
                Console.WriteLine("Destination: " + Destination.GetFullAddress());
                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }
        }
        #endregion

        #region DeliveryCenter
        /* Create a DeliveryCenter struct that stores up to 10 shipments
           using a private Shipment[] array, with an AddShipment method. */
        public struct DeliveryCenter
        {
            private Shipment[] shipments;

            public DeliveryCenter()
            {
                shipments = new Shipment[10];
            }

            // Adds the shipment to the first available position
            public bool AddShipment(Shipment newShipment)
            {
                for (int shipmentIndex = 0; shipmentIndex < shipments.Length; shipmentIndex++)
                {
                    // an empty slot is a default Shipment (its TrackingCode is null)
                    if (shipments[shipmentIndex].TrackingCode == null)
                    {
                        shipments[shipmentIndex] = newShipment;
                        return true;
                    }
                }
                return false;
            }
        }
        #endregion

        static void Main(string[] args)
        {
            #region Create DeliveryCenter
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            #endregion


            #region Read three shipments
            for (int shipmentNumber = 1; shipmentNumber <= 3; shipmentNumber++)
            {
                Console.WriteLine("Enter Shipment " + shipmentNumber + " Data");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine()!;

                Console.Write("Description: ");
                string description = Console.ReadLine()!;

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine()!);

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine()!);

                Console.Write("City: ");
                string city = Console.ReadLine()!;

                Console.Write("Street: ");
                string street = Console.ReadLine()!;

                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine()!);

                DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);
                Shipment newShipment = new Shipment(trackingCode, description, weight, deliveryFee, destination);

                if (deliveryCenter.AddShipment(newShipment))
                {
                    Console.WriteLine("Shipment added successfully.");
                }
                else
                {
                    Console.WriteLine("Delivery center is full.");
                }
                Console.WriteLine();
            }
            #endregion


            #region Struct copy test
            Console.WriteLine("--- Struct Copy Test ---");
            DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copiedAddress = originalAddress;
            copiedAddress.BuildingNumber = 20;
            copiedAddress.Street = "Makram Ebeid Street";

            Console.WriteLine("Original Address: " + originalAddress.GetFullAddress());
            Console.WriteLine("Copied Address: " + copiedAddress.GetFullAddress());
            #endregion
        }
    }
}
