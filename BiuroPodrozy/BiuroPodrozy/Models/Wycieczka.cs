using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BiuroPodrozy.Models
{
    public class Wycieczka : Oferta
    {
        public string Kraj { get; set; }
        public DateTime DataWyjazdu { get; set; }
        public DateTime DataPowrotu { get; set; }

        public Wycieczka(int id, string nazwa, decimal cena, bool dostepna,
                         string kraj, DateTime wyjazd, DateTime powrot)
            : base(id, nazwa, cena, dostepna)
        {
            Kraj = kraj;
            DataWyjazdu = wyjazd;
            DataPowrotu = powrot;
        }
    }
}

