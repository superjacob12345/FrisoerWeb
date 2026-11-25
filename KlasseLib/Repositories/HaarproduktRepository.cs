using System;

namespace KlasseLib.Repositories
{
    // Repository der holder styr på alle Haarprodukter-objekter (i hukommelsen)
    public class HaarproduktRepository
    {
        private readonly List<Haarprodukter> _items = new List<Haarprodukter>();

        // Henter alle
        public List<Haarprodukter> GetAll()
        {
            return new List<Haarprodukter>(_items);
        }

        public void Read(Haarprodukter item)
        {
            Console.WriteLine($"Produkt ID: {item.ProduktID}, Produkt Navn: {item.ProduktNavn}, Produkt Mængde: {item.LagerBeholdning}, Produkt Pris: {item.ProduktPris}");
        }

        public void ReadAll(Haarprodukter item)
        {
            foreach (var i in _items)
            {
                Read(i);
            }
        } 

        // Finder én ud fra id - returnerer null hvis den ikke findes
        public Haarprodukter? GetById(int id)
        {
            return _items.Find(x => x.ProduktID == id);
        }

        // Tilføjer en ny - kaster fejl hvis id allerede findes
        public void Add(Haarprodukter item)
        {
            if (GetById(item.ProduktID) != null)
            {
                throw new ArgumentException($"Der findes allerede et Haarprodukt med id {item.ProduktID}");
            }
            _items.Add(item);
        }

        // Opdaterer en eksisterende ud fra id - returnerer false hvis den ikke findes
        public bool Update(Haarprodukter item)
        {
            int index = _items.FindIndex(x => x.ProduktID == item.ProduktID);
            if (index == -1)
            {
                return false;
            }
            _items[index] = item;
            return true;
        }

        // Sletter ud fra id - returnerer false hvis den ikke findes
        public bool Delete(int id)
        {
            return _items.RemoveAll(x => x.ProduktID == id) > 0;
        }
    }
}
