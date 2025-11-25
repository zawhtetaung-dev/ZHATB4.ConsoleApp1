namespace ZHATB4.ConsoleApp1
{
    internal class Program
    {
        static List<Product> Products = new List<Product>();

        static void Main(string[] args)
        {

        Start:
            Console.WriteLine("  **** Mini POS ****  ");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. Product List");
            Console.WriteLine("3. Exit");

            Console.Write("Please choose an option: ");

            int option = Convert.ToInt32(Console.ReadLine());

            switch (option) {
                case 1: 
                    AddProduct();
                    goto Start;
                case 2:
                    GetProducts();
                    goto Start;
                case 3:
                default:
                    break;
            }

        }

        public static void AddProduct()
        {
            Console.WriteLine("Enter Product Name.");
            string name = Console.ReadLine();

            Console.WriteLine("Enter Product Price.");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("Enter Product Quantity.");
            int qty = Convert.ToInt32(Console.ReadLine());

            Product product = new Product(name, price, qty);

            Products.Add(product);
            Console.WriteLine("Product saved!.");

        }

        public static void GetProducts()
        {
            Console.WriteLine("**** Product Lists ****");
            Console.WriteLine("Product count is " + Products.Count);

            foreach (Product item in Products)
            {
                Console.WriteLine(
                                    $"Product Name : {item.Name}\n" +
                                    $"Price        : {item.price}\n" +
                                    $"Qty          : {item.qty}\n" +
                                    "--------------------------------------------");

            }
        }
        public class Product
        {
            public Product(string name, decimal price, int qty)
            {
                Name = name;
                this.price = price;
                this.qty = qty;
            }

            public string Name { get; set; }
            public decimal price { get; set; }
            public int qty { get; set; }
        }
    }
}
