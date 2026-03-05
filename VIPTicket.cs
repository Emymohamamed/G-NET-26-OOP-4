using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_4
{
    internal class VIPTicket: Ticket
        {
            public bool LoungeAccess { get; set; }
            public decimal ServiceFee { get; set; }

            public VIPTicket(string movie, bool lounge, decimal fee) : base(movie)
            {
                LoungeAccess = lounge;
                ServiceFee = fee;
            }

            public override void PrintTicket()
            {
                base.PrintTicket();
                Console.WriteLine("Lounge Access: " + LoungeAccess);
                Console.WriteLine("Service Fee: " + ServiceFee);
                Console.WriteLine("-----------------------");
            }
        }
    }

