using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Project_part_B
{
    public class Band : IInformable, IBand
    {
        public string Name { get; set; }
        private string Genre { get; set; }
        public bool IsChecked { get;  set; }

        public Band(string name, string genre)
        {
            Name = name;
            Genre = genre;
            IsChecked = false;
        }
        public string GetInfo()
        {
            string res = "Інфомація про гурт:\n";
            res += $"Назва гурту: {Name}\n";
            res += $"Жанр: {Genre}";
            return res; 
        } 
        public void SoundCheck()
        {
            Random rand = new Random();
            int i = rand.Next(0, 9);
            if (i > 2) IsChecked = true;
            else
                IsChecked = false;
        }
        public bool PlayConcert()
        {
            if (IsChecked) return true;
            return false;
        }
    }
}
