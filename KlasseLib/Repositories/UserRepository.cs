using System;
using Microsoft.AspNetCore.Identity;

namespace KlasseLib.Repositories
{
    // Repository der holder styr på alle LoginKunde-objekter (i hukommelsen)
    public class UserRepository
    {
        private readonly List<LoginUser> _items = new List<LoginUser>();

        // Opretter repositoriet med testfrisører og en testkunde
        public UserRepository()
        {
            PasswordHasher<LoginUser> hasher = new PasswordHasher<LoginUser>();

            // Dorthe har adgang til både frisør og administration
            LoginUser dorthe = new LoginUser(1, "11111111", "Dorthe", "dorthe@frisoer.dk", "", "Frisoer", "Dameklip og farvning");
            dorthe.erFrisoer = true;
            dorthe.erAdmin = true;
            dorthe.password = hasher.HashPassword(dorthe, "Frisoer123!");
            Add(dorthe);

            // Mikkel har kun adgang til frisørdelen
            LoginUser mikkel = new LoginUser(2, "22222222", "Mikkel", "mikkel@frisoer.dk", "", "Frisoer", "Herreklip og skæg");
            mikkel.erFrisoer = true;
            mikkel.password = hasher.HashPassword(mikkel, "Frisoer123!");
            Add(mikkel);

            // Maaz har kun adgang til frisørdelen
            LoginUser maaz = new LoginUser(3, "33333333", "Maaz", "Maaz@frisoer.dk", "", "Frisoer", "Striber og hårkur");
            maaz.erFrisoer = true;
            maaz.password = hasher.HashPassword(maaz, "Frisoer123!");
            Add(maaz);

            // Testkunde
            LoginUser kunde = new LoginUser(4, "44444444", "Karen Jensen", "kunde@test.dk", "", "Kunde", "");
            kunde.password = hasher.HashPassword(kunde, "Kunde123!");
            Add(kunde);
        }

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
            return _items.Exists(x => x.email.Trim().ToLower() == email.Trim().ToLower());
        }

        // Finder en kunde ud fra e-mail - returnerer null hvis den ikke findes
        public LoginUser? GetByEmail(string email)
        {
            return _items.Find(x => x.email.Trim().ToLower() == email.Trim().ToLower());
        }

        // Henter alle brugere med en bestemt rolle (fx "Frisoer" eller "Kunde")
        public List<LoginUser> GetByRolle(string rolle)
        {
            return _items.FindAll(x => x.rolle.ToLower() == rolle.ToLower());
        }

        // Finder en frisør ud fra id - returnerer null hvis brugeren ikke findes eller ikke er frisør
        public LoginUser? GetFrisoer(int id)
        {
            LoginUser? user = GetById(id);
            if (user == null || user.rolle.ToLower() != "frisoer")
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
            // Største id + 1
            int id = 1;
            foreach (LoginUser user in _items)
            {
                if (user.userId >= id)
                {
                    id = user.userId + 1;
                }
            }
            return id;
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

