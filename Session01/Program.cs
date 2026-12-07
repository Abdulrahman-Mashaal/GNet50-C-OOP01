using Session01.Practical;

namespace Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // a) Create a DeliveryCenter object
            DeliveryCenter center = new DeliveryCenter();

            // b) + c) Read three shipments from the user and add them to the center
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i} Data");

                string trackingCode = ReadString("Tracking Code: ");
                string description = ReadString("Description: ");
                double weight = ReadDouble("Weight: ");
                decimal deliveryFee = ReadDecimal("Delivery Fee: ");
                string city = ReadString("City: ");
                string street = ReadString("Street: ");
                int buildingNumber = ReadInt("Building Number: ");

                DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, destination);

                if (center.AddShipment(shipment))
                    Console.WriteLine("\nShipment added successfully.\n");
                else
                    Console.WriteLine("\nDelivery center is full. Shipment not added.\n");
            }

            // d) Print the three shipments using the integer indexer
            Console.WriteLine("--- All Shipments ---");
            for (int i = 0; i < 3; i++)
            {
                center[i]?.PrintShipment();
                Console.WriteLine();
            }

            // e) + f) + g) Search by tracking code using the string indexer
            string searchCode = ReadString("Enter a tracking code to search: ");
            Shipment? found = center[searchCode];

            if (found != null)
                Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
            else
                Console.WriteLine("Shipment not found.");

            // h) Demonstrate DeliveryAddress struct copy behavior
            Console.WriteLine("\n--- Struct Copy Test ---");

            DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copiedAddress = originalAddress;   // value copy

            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {originalAddress.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copiedAddress.GetFullAddress()}");
        }

        #region Input Helpers

        // Keeps asking until the user enters a non-empty value
        static string ReadString(string prompt)
        {
            string? input;
            do
            {
                Console.Write(prompt);
                input = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(input));
            return input.Trim();
        }

        // Keeps asking until the user enters a number greater than 0
        static double ReadDouble(string prompt)
        {
            double value;
            Console.Write(prompt);
            while (!double.TryParse(Console.ReadLine(), out value) || value <= 0)
                Console.Write($"Invalid value, must be a number > 0. {prompt}");
            return value;
        }

        static decimal ReadDecimal(string prompt)
        {
            decimal value;
            Console.Write(prompt);
            while (!decimal.TryParse(Console.ReadLine(), out value) || value <= 0)
                Console.Write($"Invalid value, must be a number > 0. {prompt}");
            return value;
        }

        static int ReadInt(string prompt)
        {
            int value;
            Console.Write(prompt);
            while (!int.TryParse(Console.ReadLine(), out value) || value <= 0)
                Console.Write($"Invalid value, must be a whole number > 0. {prompt}");
            return value;
        }

        #endregion
    }
}
