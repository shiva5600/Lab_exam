namespace LabAssessment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string productName = "";
            double productPrice = 0;
            double productTotal = 0;
            int productQuantity = 0;
            double grandTotal = 0;
            int itemCounter = 0;

            Console.WriteLine("Enter your name:");
            string customerName = Console.ReadLine();

            Console.WriteLine("Number of items:");
            int numberOfItems = Int32.Parse(Console.ReadLine());

            for (int i = 0; i < numberOfItems; i++)
            {
                Console.WriteLine("Enter product name:");
                productName = Console.ReadLine();

                Console.WriteLine("Enter product price:");
                productPrice = Double.Parse(Console.ReadLine());

                Console.WriteLine("Enter product quantity:");
                productQuantity = Int32.Parse(Console.ReadLine());

                productTotal = productPrice * productQuantity;

                Console.WriteLine($"Item {itemCounter}: {productName}, Price: {productPrice}, Quantity: {productQuantity}, Total: {productTotal}");

                itemCounter++;
                grandTotal += productTotal;
            }

            Console.WriteLine($"Total Amount before discount: {grandTotal}");
            Console.WriteLine("Seasonal Discount 40%: 1");
            Console.WriteLine("Volume Discount 29%: 2");
            Console.WriteLine("Coupon Discount 60%: 3");
            Console.WriteLine("Type of discount:");
            int discountChoice = Int32.Parse(Console.ReadLine());

            switch (discountChoice)
            {
                case 1:
                    grandTotal *= 0.6;  // 40% off
                    break;
                case 2:
                    grandTotal *= 0.71; // 29% off
                    break;
                case 3:
                    grandTotal *= 0.40; // 60% off
                    break;
                default:
                    Console.WriteLine("Invalid discount type.");
                    break;
            }

            Console.WriteLine("--------------------------------------**-----------------------------------");
            Console.WriteLine($"Bill Id: {itemCounter}");
            Console.WriteLine($"Bill To: {customerName}");
            Console.WriteLine($"Total Amount Bill: {grandTotal}");
        }
    }
}
