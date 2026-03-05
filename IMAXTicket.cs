using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_4
{
    internal class IMAXTicket : Ticket
    {
      
            public bool Is3D { get; set; }

            public IMAXTicket(string movie, bool is3d) : base(movie)
            {
                Is3D = is3d;
            }

            public override void PrintTicket()
            {
                base.PrintTicket();
                Console.WriteLine("3D: " + Is3D);
                Console.WriteLine("-----------------------");
            }
        }
    }

