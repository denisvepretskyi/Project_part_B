using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_part_B
{
    public class Concert : IConcert, IInformable
    {
        private DateOnly _date;
        private TimeOnly _time;
        public DateOnly Date
        { 
            get
            {
                return _date;
            }
            set
            {
                _date = value;
            }
        }

        public TimeOnly Time
        {
            get
            {
                return _time;
            }
            set
            {
                _time = value;
            }
        }

        public int TicketPrice { get; set; }
        public int TicketQuantity { get; set; }
        public List<Ticket> Tickets { get; private set; }
        public List<Goer> Goers { get; private set; }
        public decimal Income { get; set; }
        public Band Band { get; set; }

        public Concert(Band band, string date, string time, int ticketPrice, int ticketQuantity)
        {
            if(!DateOnly.TryParse(date, out _date))
                throw new ArgumentException("Невірний формат дати.");

            if(!TimeOnly.TryParse(time, out _time))
                throw new ArgumentException("Невірний формат часу.");

            TicketPrice = ticketPrice;
            TicketQuantity = ticketQuantity;
            Band = band;
            GenerateTickets(TicketQuantity);
            Goers = new List<Goer>();
        }

        public void GenerateTickets(int ticketQuantity)
        {
            int rows = TicketQuantity / 20;
            Tickets = new List<Ticket>();
            int counter = 1;

            for (int i = 1; i <= rows; i++)
            {
                for (int j = 1; j <= 20; j++)
                {
                    Ticket ticket = new(i, j, counter);
                    Tickets.Add(ticket);
                    counter++;
                }
            }
        }

        public Ticket SaleTicket()
        {
            Ticket saleTicket = null;
            if (Tickets.Count != 0)
            {
                saleTicket = Tickets[0];
                Tickets.RemoveAt(0);
            }
            return saleTicket;
        }

        public bool AddGoerToList(Goer goer)
        {
            if (goer.Ticket == null)
                return false;
            Goers.Add(goer);
            return true;
        }

        public string GetInfo()
        {
            string res = $"Назва гурту: {Band.Name}\n";
            res += $"Дата проведення: {Date}\n";
            res += $"Час проведення: {Time}\n";
            res += $"Ціна квитка: {TicketPrice}\n";
            res += $"Продано квитків: {Goers.Count}\n";
            res += $"Залишилось квитків: {TicketQuantity - Goers.Count}\n";
            res += $"Загальний дохід: {Income}\n";
            return res;
        }
    }
}
