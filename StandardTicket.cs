using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_4
{
    internal class StandardTicket :Ticket
    {
       
            public int SeatNumber { get; set; }

            public StandardTicket(string movie, int seat) : base(movie)
            {
                SeatNumber = seat;
            }

            public override void PrintTicket()
            {
                base.PrintTicket();
                Console.WriteLine("Seat Number: " + SeatNumber);
                Console.WriteLine("-----------------------");
            }
        }
    }

