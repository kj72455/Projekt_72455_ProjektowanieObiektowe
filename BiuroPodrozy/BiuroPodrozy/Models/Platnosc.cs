using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace BiuroPodrozy.Models
{
    public class Platnosc
    {
        public int Id { get; set; }
        public decimal Kwota { get; set; }
        public DateTime Data { get; set; }
        public string Status { get; set; }

        public Platnosc(int id, decimal kwota)
        {
            Id = id;
            Kwota = kwota;
            Data = DateTime.Now;
            Status = "Nieopłacona";
        }
    }
}

