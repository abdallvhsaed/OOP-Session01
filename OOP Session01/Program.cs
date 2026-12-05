namespace OOP_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1
            #region question 1.1
            //What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            //DeliveryAddress Da1= new DeliveryAddress { city = "New York", street = "ramsess" };
            //DeliveryAddress Da2 = Da1;
            //Da2.city = "new city";
            //Da1 didn't change because DeliveryAddress is a struct and structs are value types
            #endregion
            #region question 1.2
            //the actual value of the class variable will change because classes are reference types
            #endregion
            #endregion
            #region question 2
            #region a
            //Shipment Sh = new Shipment();
            //Sh.Deliveryfree = 100;
            /* we have many problem here If I look at the class form an encapsulation perespective 
            the  problems are that the class fields are public and they should be private
            and the users can read and write to the fields directly without any control or validation
             */

            #endregion
            #region b
            /* we can change the fields to private and create public
             properties to control access to them*/
            #endregion
            #endregion
            #region Smart Delivery Management System
            DeliveryAddress da1 = new DeliveryAddress("New York", "ramsess", 10);
            DeliveryAddress da2 = da1;
            da2.SetAllValues("cairo", "tahrir", 20);
            Console.WriteLine(da1.GetFullAddress());
            Console.WriteLine(da2.GetFullAddress());

            DeliveryCenter center = new DeliveryCenter();

            // b & c) Read data for three shipments from the user and add each to DeliveryCenter
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i} Data");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine() ?? string.Empty;

                Console.Write("Description: ");
                string description = Console.ReadLine() ?? string.Empty;

                double weight = ReadPositiveDouble("Weight: ", 1);
                decimal fee = ReadPositiveDecimal("Delivery Fee: ", 50m);

                Console.Write("City: ");
                string city = Console.ReadLine() ?? string.Empty;

                Console.Write("Street: ");
                string street = Console.ReadLine() ?? string.Empty;

                int buildingNumber = ReadPositiveInt("Building Number: ", 1);

                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment = new Shipment(code, description, weight, fee, address);

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment added successfully.");
                }
                else
                {
                    Console.WriteLine("Delivery center is full. Cannot add shipment.");
                }

                Console.WriteLine();
            }

            // d) Print the three shipments using the integer indexer
            Console.WriteLine("--- All Shipments ---");
            for (int i = 0; i < center.Count; i++)
            {
                Console.WriteLine("---");
                center[i].PrintShipment();
            }
            Console.WriteLine();

            // e, f, g) Search for a shipment using the string indexer
            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine() ?? string.Empty;

            Shipment foundShipment = center[searchCode];
            if (!string.IsNullOrEmpty(foundShipment.TrackingCode))
            {
                Console.WriteLine($"Shipment found: {foundShipment.TrackingCode} - {foundShipment.Description}");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
            Console.WriteLine();

            // h) Demonstrate DeliveryAddress struct copy behavior
            Console.WriteLine("--- Struct Copy Test ---");
            DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copiedAddress = originalAddress;
            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {originalAddress.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copiedAddress.GetFullAddress()}");

            #endregion

        }
        private static double ReadPositiveDouble(string prompt, double fallback)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (double.TryParse(input, out double value) && value > 0)
                {
                    return value;
                }
                Console.WriteLine("Please enter a valid number greater than 0.");
            }
        }

        private static decimal ReadPositiveDecimal(string prompt, decimal fallback)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (decimal.TryParse(input, out decimal value) && value > 0)
                {
                    return value;
                }
                Console.WriteLine("Please enter a valid decimal amount greater than 0.");
            }
        }

        private static int ReadPositiveInt(string prompt, int fallback)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value > 0)
                {
                    return value;
                }
                Console.WriteLine("Please enter a valid positive integer.");
            }
        }
    }
}

