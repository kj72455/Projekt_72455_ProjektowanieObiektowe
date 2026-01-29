using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BiuroPodrozy.Models;

namespace BiuroPodrozy.Models
{
    public class Pracownik : Osoba
    {
        public int Id { get; set; }
        public string Stanowisko { get; set; }

        public Pracownik(int id, string imie, string nazwisko, string stanowisko)
            : base(imie, nazwisko)
        {
            Id = id;
            Stanowisko = stanowisko;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Stanowisko: {Stanowisko}";
        }
    }
}
