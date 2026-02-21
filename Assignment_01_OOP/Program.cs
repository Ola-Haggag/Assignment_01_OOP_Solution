namespace Assignment_01_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1 : Q1
            // class car reference type
            //Car c1 = new Car()
            //{
            //    Model = "Toyota",
            //    Brand = "Corolla",
            //    Year = 2020
            //};
         
            //Car c2 = c1;
            //c2.Model = "Chevrolet";
            //Console.WriteLine(c1.Model);
            //Console.WriteLine(c2.Model);
            //////////////////////////

            //struct person value type 
            //Person p1 = new Person()
            //{
            //    name = "Ali",
            //    age = 25
            //};
            //Person p2 = p1;
            //p2.name = "Mohamed";
            //Console.WriteLine(p1.name);
            //Console.WriteLine(p2.name);
            #endregion

            #region Part 1 : Q2
            //Employee E = new Employee();
            
            //E.Name = "Ola"; // public  can be accessed

            // E.Salary = 8000;  // private Cannot be accessed 
           
            //E.SetSalary(1000);
            //E.ShowInfo();
            #endregion

            #region Part 1 : Q3
            // 1. Create a new project → choose Class Library → name it → Create.
            // 2. Write classes and methods inside the class library.
            // 3. Create another project (e.g., Console App).
            // 4. Right-click the console project → Add → Project Reference.
            // 5. Select the Class Library → OK.
            #endregion

            #region Part 1 : Q4
            // A class library is a project that contains classes and methods only
            //It does NOT run by itself
            //It is used by other projects (like Console App, Web App, API)
            //In C#, a class library is compiled as a DLL file.

            // Why Do We Use Class Libraries?
            // 1 ) Reuse Code : Write code once, use it in many projects.
            // 2) Better Organization : Cleaner and easier to understand.
            // 3)Easy Maintenance : Fix or update code in one place
            #endregion

            #region Part 02
            //Console.Write("Movie name: ");
            //string movie = Console.ReadLine()!;

            //Console.Write("Type (0 Standard, 1 VIP, 2 IMAX): ");
            //TicketType type = (TicketType)int.Parse(Console.ReadLine()!);

            //Console.Write("Seat row (A, B, C...): ");
            //char row = char.Parse(Console.ReadLine()!);

            //Console.Write("Seat number: ");
            //int number = int.Parse(Console.ReadLine()!);

            //Console.Write("Price: ");
            //double price = double.Parse(Console.ReadLine()!);

            //Console.Write("Discount: ");
            //double discount = double.Parse(Console.ReadLine()!);

            //Ticket ticket = new Ticket(movie, type, new Seat(row, number), price);

            //ticket.PrintTicket(14);

            //ticket.ApplyDiscount(ref discount);

            //Console.WriteLine("After discount:");
            //ticket.PrintTicket(14);
            #endregion
        }
    }
}
