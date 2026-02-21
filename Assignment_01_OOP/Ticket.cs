using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_01_OOP
{
    enum TicketType
    {
        Standard,
        VIP,
        IMAX
    }
    struct Seat
    {
        public char Row;
        public int Number;

        public Seat(char row, int number)
        {
            Row = row;
            Number = number;
        }
    }
    internal class Ticket
    {
        public string MovieName;
        public TicketType Type;
        public Seat Seat;
        private double Price;

        public Ticket(string movie, TicketType type, Seat seat, double price)
        {
            MovieName = movie;
            Type = type;
            Seat = seat;
            Price = price;
        }
        public Ticket(string movie)
           : this(movie, TicketType.Standard, new Seat('A', 1), 50)
        {

        }
        public double CalcTotal(double tax)
        {
            return Price + (Price * tax / 100);
        }
        public void ApplyDiscount(ref double discount)
        {
            if (discount > 0 && discount <= Price)
            {
                Price -= discount;
                discount = 0;
            }
        }
        public void PrintTicket(double tax)
        {
            Console.WriteLine("Movie : " + MovieName);
            Console.WriteLine("Type  : " + Type);
            Console.WriteLine("Seat  : " + Seat.Row + Seat.Number);
            Console.WriteLine("Price : " + Price);
            Console.WriteLine("Total (14% tax) : " + CalcTotal(tax));
        }
    }
}
