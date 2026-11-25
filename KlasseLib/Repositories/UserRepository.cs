using System;

namespace KlasseLib.Repositories
{
    // Repository der holder styr på alle LoginKunde-objekter (i hukommelsen)
    public class UserRepository
    {
        private readonly List<LoginUser> _items = new List<LoginUser>();

        // Henter alle
        public List<LoginUser> GetAll()
        {
            return new List<LoginUser>(_items);
        }

        // Finder én ud fra id - returnerer null hvis den ikke findes
        public LoginUser? GetById(int id)
        {
            return _items.Find(x => x.userId == id);
        }
        // Tjekker om en e-mail allerede er i brug (store/små bogstaver er ligegyldige)
        public bool EmailFindes(string email)
        {
            return _items.Exists(x => string.Equals(x.email.Trim(), email.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        // Finder en kunde ud fra e-mail - returnerer null hvis den ikke findes
        public LoginUser? GetByEmail(string email)
        {
            return _items.Find(x => string.Equals(x.email.Trim(), email.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        // US-6: Henter kun brugere med rollen Frisoer
        public List<LoginUser> GetFrisoerer()
        {
            List<LoginUser> frisoerer = new List<LoginUser>();
            foreach (LoginUser u in _items)
            {
                if (u.rolle == "Frisoer")
                {
                    frisoerer.Add(u);
                }
            }
            return frisoerer;
        }

        // Henter alle brugere med en bestemt rolle (fx "Frisoer" eller "Kunde")
        public List<LoginUser> GetByRolle(string rolle)
        {
            return _items.FindAll(x => string.Equals(x.rolle, rolle, StringComparison.OrdinalIgnoreCase));
        }

        // Finder en frisør ud fra id - returnerer null hvis brugeren ikke findes eller ikke er frisør
        public LoginUser? GetFrisoer(int id)
        {
            LoginUser? user = GetById(id);
            if (user == null || !string.Equals(user.rolle, "Frisoer", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
            return user;
        }

        public void UpdateRolle(int id, string newRolle)
        {
            LoginUser? user = GetById(id);
            if (user != null)
            {
                user.rolle = newRolle;
            }
        }

        // Giver det næste ledige id
        public int NaesteId()
        {
            return _items.Count == 0 ? 1 : _items.Max(x => x.userId) + 1;
        }

        // Tilføjer en ny - kaster fejl hvis id allerede findes
        public void Add(LoginUser item)
        {
            if (GetById(item.userId) != null)
            {
                throw new ArgumentException($"Der findes allerede en LoginKunde med id {item.userId}");
            }
            _items.Add(item);
        }

        // Opdaterer en eksisterende ud fra id - returnerer false hvis den ikke findes
        public bool Update(LoginUser item)
        {
            int index = _items.FindIndex(x => x.userId == item.userId);
            if (index == -1)
            {
                return false;
            }
            _items[index] = item;
            return true;
        }

        public bool UpdatePassword(int id, string newPassword)
        {
            LoginUser? user = GetById(id);
            if (user == null)
            {
                return false;
            }
            user.password = newPassword;
            return true;
        }

        // Sletter ud fra id - returnerer false hvis den ikke findes
        public bool Delete(int id)
        {
            return _items.RemoveAll(x => x.userId == id) > 0;
        }
    }
}

