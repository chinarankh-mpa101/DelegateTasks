using System.ComponentModel.DataAnnotations;

namespace ConsoleApp1
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Write username:");
            string username = Console.ReadLine();

            Console.WriteLine("Write password:");
            string password = Console.ReadLine();

            try
            {
                User user = new User(username, password);
                Console.WriteLine("User yaradildi");

            }
            catch (ValidationException ex)
            {
                Console.WriteLine(ex.Message); ;
            }



        }
    }
    class User
    {
        public string Name { get; set; }
        public string Password { get; set; }

        public User(string name, string password)
        {
            Name = name;
            if (password.Contains(name))
            {
                throw new ValidationException("Username pass-da ola bilmez");
            }
            else
            {
                Password = password;
            }
        }

    }

    class ValidationException : Exception
    {
        public ValidationException(string msg) : base(msg)
        {
            msg = "Username pass-da ola bilmez";
        }
    }
}
