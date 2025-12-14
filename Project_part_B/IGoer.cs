using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_part_B
{
    internal interface IGoer
    {
        public bool BuyTicket(Concert concert);
        public bool ReturnTicket(Concert concert);
    }
}
