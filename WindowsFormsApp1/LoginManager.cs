using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public enum LoginResult
    {
        Success,
        BothEmpty,
        OneEmpty,
        BothIncorrect,
        OneCorrect
    }

    public class LoginManager
    {
        private readonly string expectedUser;
        private readonly string expectedPass;

        public LoginManager(string user = "admin", string pass = "123")
        {
            expectedUser = user;
            expectedPass = pass;
        }

        public LoginResult ValidateCredentials(string username, string password)
        {
            bool emptyUser = string.IsNullOrWhiteSpace(username);
            bool emptyPass = string.IsNullOrWhiteSpace(password);

            if (emptyUser && emptyPass)
                return LoginResult.BothEmpty;
            if (emptyUser || emptyPass)
                return LoginResult.OneEmpty;

            bool userCorrect = username == expectedUser;
            bool passCorrect = password == expectedPass;

            if (userCorrect && passCorrect)
                return LoginResult.Success;
            if (!userCorrect && !passCorrect)
                return LoginResult.BothIncorrect;

            return LoginResult.OneCorrect;
        }
    }
}
