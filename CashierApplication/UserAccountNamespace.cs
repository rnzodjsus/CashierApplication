using System;

namespace UserAccountNamespace
{
  
    public class UserAccount
    {
        protected string full_name;
        protected string user_name;
        protected string user_password;

        public UserAccount(string name, string uName, string password)
        {
            full_name = name;
            user_name = uName;
            user_password = password;
        }

        public virtual bool validateLogin(string uName, string password)
        {
            return (uName == user_name && password == user_password);
        }

        public string getFullName()
        {
            return full_name;
        }
    }

   
    public class Cashier : UserAccount
    {
        private string department;

        public Cashier(string name, string department, string uName, string password)
            : base(name, uName, password)
        {
            this.department = department;
        }

        public override bool validateLogin(string uName, string password)
        {
            return base.validateLogin(uName, password);
        }

        public string getDepartment()
        {
            return department;
        }
    }
}
