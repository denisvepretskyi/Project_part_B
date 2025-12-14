using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_part_B
{
    public abstract class Goer : IInformable, IGoer
    {
        public string Name { get; set; }
        public abstract int  Age { get; set; }
        public Ticket Ticket { get; set; }        

        public Goer(string name, int age)
        {
            Name = name;
            Age = age;
        }
        
        public virtual bool BuyTicket(Concert concert)
        {
            if (Ticket != null)
                return false;
            Ticket = concert.SaleTicket();
            if (Ticket == null)
                return false;
            concert.AddGoerToList(this);
            return true;
        }

        public virtual bool ReturnTicket(Concert concert)
        {
            if (Ticket == null)
                return false;
            concert.Tickets.Add(Ticket);
            Ticket = null;
            concert.Goers.Remove(this);
            return true;
        }

        public string GetInfo()
        {
            string res = "\nІнформація про глядача:\n";
            res += $"Ім'я: {Name}\n";
            res += $"Вік: {Age}\n";
            if (Ticket == null)
                res += $"{Name} ще не купив(ла) квиток.";
            else
            {
                res += $"Номер квитка: {Ticket.Number}\n";
                res += $"Місце: {Ticket.Row} ряд, {Ticket.Place} місце";
            }
            return res;
        }
    }
}
