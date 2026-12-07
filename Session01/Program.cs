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
        }
    }
}
