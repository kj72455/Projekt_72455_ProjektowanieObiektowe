using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BiuroPodrozy.Models
{
    public class Rezerwacja
    {
        public int Id { get; set; }
        public Klient Klient { get; set; }
        public Oferta Oferta { get; set; }
        public DateTime DataRezerwacji { get; set; }
        public string Status { get; set; }

        public Rezerwacja(int id, Klient klient, Oferta oferta)
        {
            Id = id;
            Klient = klient;
            Oferta = oferta;
            DataRezerwacji = DateTime.Now;
            Status = "Nowa";
        }
    }
}

