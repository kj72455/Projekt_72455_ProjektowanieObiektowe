using BiuroPodrozy.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Klient : Osoba
{
    public int IdKlienta { get; set; }  

    public Klient(int id, string imie, string nazwisko) : base(imie, nazwisko)
    {
        IdKlienta = id;
    }

    public override string ToString()
    {
        return $"ID: {IdKlienta} | {base.ToString()}";
    }
}



