using static System.Runtime.InteropServices.JavaScript.JSType;

namespace G_NET_26_OOP_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            /*     
            Static Binding(Early)      🧠 Dynamic Binding(Late)
            When Compile                    Time Runtime
            Used In Overloading, non           -virtual methods Overriding, interfaces*/
            #endregion
            #region q2
            /*What is the difference between method overloading and method overriding?

            Method Overloading:Same method name, different parameter lists — within the same class. Resolved at compile time
            وجود أكثر من ميثود بنفس الاسم.

            لكن تختلف في عدد أو نوع البراميترز.

            يحدث داخل نفس الكلاس.

            يتم تحديده أثناء Compile Time.
            ex::
            SetPrice(decimal price)
            SetPrice(decimal basePrice, decimal multiplier)

                                          (Method Overriding)
            Derived class overrides a virtual method from the base class using the override keyword.
            إعادة تعريف ميثود موجودة في Base Class داخل Child Class.

            تستخدم لتغيير فى الميثود.

            يحدث أثناء Run Time.

             */
            #endregion
            #region q3 
            /*  What keywords are used for Method Overriding? What does each one mean ?
            virtual

            تستخدم في Base Class للسماح للـ child class بعمل override.
            ex::
            public virtual void PrintTicket()

              override

            تستخدم في Child Class علشان إعيدة تعريف الميثود.
            ex::
            public override void PrintTicket()

                        base

            تستخدم لاستدعاء الميثود الأصلية من Base Class.
            ex::
            base.PrintTicket();*/
            #endregion

            Cinema_Class cinema = new Cinema_Class();

            cinema.Open();

            StandardTicket t1 = new StandardTicket("Avengers", 12);
            VIPTicket t2 = new VIPTicket("Batman", true, 50);
            IMAXTicket t3 = new IMAXTicket("Avatar", true);

            t1.SetPrice(100);
            t2.SetPrice(100, 1.5m);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Cinema_Class.ProcessTicket(t1);

            cinema.Close();
        }
        }
    }
    

