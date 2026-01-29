using System;

namespace BiuroPodrozy.Models
{
    public class Bilet
    {
        public int Id { get; set; }
        public int RezerwacjaId { get; set; }
        public int KlientId { get; set; }
        public int OfertaId { get; set; }
        public DateTime DataWystawienia { get; set; }

        public Bilet(int id, int rezerwacjaId, int klientId, int ofertaId)
        {
            Id = id;
            RezerwacjaId = rezerwacjaId;
            KlientId = klientId;
            OfertaId = ofertaId;
            DataWystawienia = DateTime.Now;
        }
    }
}

