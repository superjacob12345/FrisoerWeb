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

        // Finder én ud fra id - returnerer null hvis den ikke findes
        public Haarprodukter? GetById(int id)
        {
            return _items.Find(x => x.ProduktID == id);
        }

        // Giver det næste ledige id
        public int NaesteId()
        {
            int hoejesteId = 0;

            // Finder det højeste id i listen
            foreach (Haarprodukter p in _items)
            {
                if (p.ProduktID > hoejesteId)
                {
                    hoejesteId = p.ProduktID;
                }
            }

            return hoejesteId + 1;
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
