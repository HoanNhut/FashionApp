using System;

namespace ThaoTacForm.DTO
{
     class Account
    {
        private string userName;
        private string passWord;

        public Account()
        {
        }

        public Account(string userName, string passWord)
        {
            this.userName = userName;
            this.passWord = passWord;
        }

        public string UserName { get => userName; set => userName = value; }
        public string PassWord { get => passWord; set => passWord = value; }
    }
}
