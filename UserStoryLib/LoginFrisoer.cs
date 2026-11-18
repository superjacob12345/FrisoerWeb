using System;
using System.Collections.Generic;
using System.Text;

namespace UserStoryLib
{
    public class LoginFrisoer
    {
        private int FrisoerId;
        private string PhoneNumber;
        private string Name;
        private string Email;
        private string Password;

        public LoginFrisoer(int frisoerId, string phoneNumber, string name, string email, string password)
        {
            FrisoerId = frisoerId;
            PhoneNumber = phoneNumber;
            Name = name;
            Email = email;
            Password = password;

            FrisoerId = 0;
            PhoneNumber = "";
            Name = "";
            Email = "";
            Password = "";
        }

        public int frisoerId
        {
            get { return FrisoerId; }
            set { FrisoerId = value; }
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
            return $"FrisoerId: {FrisoerId}, PhoneNumber: {PhoneNumber}, Name: {Name}, Email: {Email}, Password: {Password}";
        }
    }

}
    

