using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_4
{
    internal class Ticket
    {
 
        private static int counter = 0;

        public int TicketId { get; }
        public string MovieName { get; set; }

        protected decimal Price;

        public Ticket(string movieName)
        {
            counter++;
            TicketId = counter;
            MovieName = movieName;
        }

        public decimal PriceAfterTax
        {
            get { return Price * 1.14m; }
        }

        // Method Overloading
        public void SetPrice(decimal price)
        {
            Price = price;
        }

        public void SetPrice(decimal basePrice, decimal multiplier)
        {
            Price = basePrice * multiplier;
        }

        public virtual void PrintTicket()
        {
            Console.WriteLine("Ticket Id: " + TicketId);
            Console.WriteLine("Movie Name: " + MovieName);
            Console.WriteLine("Price: " + Price);
            Console.WriteLine("Price After Tax: " + PriceAfterTax);
        }
    }
}

