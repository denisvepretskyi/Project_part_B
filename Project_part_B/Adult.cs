using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_part_B
{
    public class Adult : Goer
    {
        public Adult(string name, int age) : base(name, age)
        {
        }

        private int age;

        public override int Age
        {
            get { return age; }
            set
            {
                if (value < 18 || value >= 65)
                {
                    throw new ArgumentOutOfRangeException(null, "Дорослий має бути віком від 18 до 64 років!");
                }
                age = value;
            }
        }

        public override bool BuyTicket(Concert concert)
        {
            if (base.BuyTicket(concert) == true)
            {
                concert.Income += (decimal)(concert.TicketPrice);
                return true;
            }
            return false;
        }

        public override bool ReturnTicket(Concert concert)
        {
            if (base.ReturnTicket(concert) == true)
            {
                concert.Income -= (decimal)(concert.TicketPrice);
                return true;
            }
            return false;
        }
    }
}
