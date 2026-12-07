using Session01.Practical;

namespace Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Point 1 - DeliveryAddress Struct Copy Test
            Console.WriteLine("--- Struct Copy Test ---");

            DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);

            // Copy: struct is a value type, so all fields are copied into a new independent value
            DeliveryAddress copiedAddress = originalAddress;

            // Modify the copy only
            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {originalAddress.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copiedAddress.GetFullAddress()}");
            #endregion

            #region Point 3 - Constructor Overloading Test
            Console.WriteLine("\n--- Constructor Test ---");

            Shipment s1 = new Shipment("SH-100");
            Console.WriteLine($"{s1.TrackingCode} | {s1.Description} | {s1.Weight} KG | {s1.DeliveryFee} EGP | {s1.Destination.GetFullAddress()} | Est: {s1.EstimatedCost} EGP");

            Shipment s2 = new Shipment("SH-101", "Laptop", 3, 100, new DeliveryAddress("Cairo", "Tahrir Street", 15));
            Console.WriteLine($"{s2.TrackingCode} | {s2.Description} | {s2.Weight} KG | {s2.DeliveryFee} EGP | {s2.Destination.GetFullAddress()} | Est: {s2.EstimatedCost} EGP");

            // Invalid data -> object still valid (defaults kept)
            Shipment s3 = new Shipment("  ", "", -5, 0, new DeliveryAddress("Giza", "Pyramids Road", 7));
            Console.WriteLine($"{s3.TrackingCode} | {s3.Description} | {s3.Weight} KG | {s3.DeliveryFee} EGP | {s3.Destination.GetFullAddress()} | Est: {s3.EstimatedCost} EGP");
            #endregion

            #region Point 4 - Shipment Methods Test
            Console.WriteLine("\n--- Shipment Methods Test ---");

            s2.UpdateDeliveryFee(-20);   // invalid -> ignored, stays 100
            s2.UpdateDeliveryFee(150);   // valid -> becomes 150
            s2.PrintShipment();
            #endregion
        }
    }
}
