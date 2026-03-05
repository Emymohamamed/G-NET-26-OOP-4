using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_4
{
    internal class Cinema_Class
    {
       
            private Ticket[] tickets = new Ticket[10];
            private int count = 0;

            public void Open()
            {
                Console.WriteLine("Cinema is Open");
            }

            public void Close()
            {
                Console.WriteLine("Cinema is Closed");
            }

            public void AddTicket(Ticket t)
            {
                tickets[count] = t;
                count++;
            }

            public void PrintAllTickets()
            {
                for (int i = 0; i < count; i++)
                {
                    tickets[i].PrintTicket();
                }
            }

            public static void ProcessTicket(Ticket t)
            {
                t.PrintTicket();
            }
        }
    }

