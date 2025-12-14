using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_part_B
{
    internal interface IConcert
    {
        void GenerateTickets(int ticketQuantity);
        Ticket SaleTicket();
        bool AddGoerToList(Goer goer);
    }
}
