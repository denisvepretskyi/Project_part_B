using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_part_B
{
    public class Child : Goer
    {
        public Child(string name, int age) : base(name, age)
        {
        }

        private int age;

        public override int Age
        {
            get { return age; }
            set
            {                 
                if (value < 0 || value >= 18)
                {
                    throw new ArgumentOutOfRangeException(null, "Дитина має бути віком від 0 до 18 років");
                }
                age = value;
            }
        }

        public override bool BuyTicket(Concert concert)
        {
            if(base.BuyTicket(concert) == true)
            {
                concert.Income += (decimal)(concert.TicketPrice * 0.5);
                return true;
            }
            return false;
        }

        public override bool ReturnTicket(Concert concert)
        {
            if (base.ReturnTicket(concert) == true)
            {
                concert.Income -= (decimal)(concert.TicketPrice * 0.5);
                return true;
            }
            return false;
        }

    }
}
