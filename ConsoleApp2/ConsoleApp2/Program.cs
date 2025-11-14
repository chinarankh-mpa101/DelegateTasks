namespace ConsoleApp2
{
    internal class Program
    {
        public delegate bool ProductFilter(Product p);
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //CardPayment card=new CardPayment();
            //card.Pay(100);
            //card.GetPaymentInfo();

            //CashPayment cash=new CashPayment();
            //cash.Pay(200);
            //cash.GetPaymentInfo();

            // TASK 2
            IRepository<Student> students = new InMemoryRepository<Student>();
            students.Add(new Student { Id = 1, Name = "Chinara", SurName = "Karimzada" });
            students.Add(new Student { Id = 2, Name = "Raksana", SurName = "Allahverdiyeva" });
            students.Add(new Student { Id = 3, Name = "Adham", SurName = "Poladzade" });
            students.Add(new Student { Id = 4, Name = "Davud", SurName = "Memmedov" });
            students.Add(new Student { Id = 5, Name = "bvsjvnsl", SurName = "vlsvc" });
            students.Add(new Student { Id = 6, Name = "vnksvcls", SurName = "vjsvwsl" });
            students.Add(new Student { Id = 7, Name = "rugor", SurName = "evgnlos" });


            var allStudents = students.GetAll();
            var student3 = allStudents.FirstOrDefault(s => s.Id == 3);
            students.Remove(student3);

            foreach (var student in allStudents)
            {
                Console.WriteLine($"{student.Id} {student.Name} {student.SurName}");
            }


            // TASK 1
            List<IPayment> list = new List<IPayment>();
            list.Add(new CardPayment());
            list.Add(new CashPayment());
            foreach (var payment in list)
            {
                payment.Pay(100);
                payment.GetPaymentInfo();
            }


            // TASK 3 --  Product modeli yarat. ProductFilter adlı delegate yaz və bool qaytarsın. FilterProducts(products, filter) adlı metod yaz,
            // daxil olan delegata uyğun məhsulları süzsün. Main-də fərqli filter-lər yaradaraq siyahıda müxtəlif kriteriyalara görə filtrasiya et.

            List<Product> products = new List<Product>()
            {
        new Product { Name="Laptop", Price=1500, Category="Electronics" },
        new Product { Name="Mouse", Price=25, Category="Electronics" },
        new Product { Name="Table", Price=200, Category="Furniture" },
        new Product { Name="Chair", Price=120, Category="Furniture" },
        new Product { Name="Phone", Price=900, Category="Electronics" },
            };

            // 1) Qiymeti 100-dedn baha olanlar
            var expensive = FilterProducts(products, p => p.Price > 100);
            Console.WriteLine("Qiyməti 100-dən yuxarı:");
            foreach (var p in expensive) Console.WriteLine(p.Name);

            // 2) Electronics kateqoriyasındaki mehsullar
            var electronics = FilterProducts(products, p => p.Category == "Electronics");
            Console.WriteLine("\nElectronics:");
            foreach (var p in electronics) Console.WriteLine(p.Name);



        }

        public static List<Product> FilterProducts(List<Product> products, ProductFilter filter)
        {
            List<Product> result = new List<Product>();

            foreach (var product in products)
            {
                if (filter(product))
                {
                    result.Add(product);
                }
            }

            return result;
        }
    }
}
