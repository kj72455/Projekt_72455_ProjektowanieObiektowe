using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiuroPodrozy.Models
{
    public abstract class Oferta
    {
        public int Id { get; set; }
        public string Nazwa { get; set; }
        public decimal Cena { get; set; }
        public bool Dostepna { get; set; }

        protected Oferta(int id, string nazwa, decimal cena, bool dostepna)
        {
            Id = id;
            Nazwa = nazwa;
            Cena = cena;
            Dostepna = dostepna;
        }
    }
}

