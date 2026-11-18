using System;

namespace KlasseLib.Repositories
{
    // Repository der holder styr på alle LoginFrisoer-objekter (i hukommelsen)
    public class FrisoerRepository
    {
        private readonly List<LoginFrisoer> _items = new List<LoginFrisoer>();

        // Henter alle
        public List<LoginFrisoer> GetAll()
        {
            return new List<LoginFrisoer>(_items);
        }

        // Finder én ud fra id - returnerer null hvis den ikke findes
        public LoginFrisoer? GetById(int id)
        {
            return _items.Find(x => x.frisoerId == id);
        }

        // Tilføjer en ny - kaster fejl hvis id allerede findes
        public void Add(LoginFrisoer item)
        {
            if (GetById(item.frisoerId) != null)
            {
                throw new ArgumentException($"Der findes allerede en LoginFrisoer med id {item.frisoerId}");
            }
            _items.Add(item);
        }

        // Opdaterer en eksisterende ud fra id - returnerer false hvis den ikke findes
        public bool Update(LoginFrisoer item)
        {
            int index = _items.FindIndex(x => x.frisoerId == item.frisoerId);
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
            return _items.RemoveAll(x => x.frisoerId == id) > 0;
        }
    }
}

