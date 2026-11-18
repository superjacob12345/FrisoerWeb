namespace KlasseLib
{
    public class LoginKunde
    {
        // instance variables

        private int KundeId;
        private string PhoneNumber;
        private string Name;
        private string Email;
        private string Password;

        public LoginKunde(int kundeId, string phoneNumber, string name, string email, string password)
        {
            KundeId = kundeId;
            PhoneNumber = phoneNumber;
            Name = name;
            Email = email;
            Password = password;

            KundeId=0;
            PhoneNumber = "";
            Name = "";
            Email = "";
            Password = "";
        }

        public int kundeId
        {
            get { return KundeId; }
            set { KundeId = value; }
        }

        public string phoneNumber
        {
            get { return PhoneNumber; }
            set { PhoneNumber = value; }
        }

        public string name
        {
            get { return Name; }
            set { Name = value; }
        }

        public string email
        {
            get { return Email; }
            set { Email = value; }
        }

        public string password
        {
            get { return Password; }
            set { Password = value; }
        }


        public override string ToString()
        {
            return $"KundeId: {KundeId}, PhoneNumber: {PhoneNumber}, Name: {Name}, Email: {Email}, Password: {Password}";
        }
    }
    
}
