using APUPrintingServiceApplication.Data;
using APUPrintingServiceApplication.Model;

namespace APUPrintingServiceApplication.Controller
{
    internal class UserController
    {
        private readonly DBManager _dbManager;

        public UserController()
        {
            _dbManager = new DBManager();
        }

        internal bool addUser(User user)
        {
            return _dbManager.AddUser(user);
        }

        internal User authenticateUser(string username, string password, string role)
        {
            return _dbManager.AuthenticateUser(username, password, role);
        }



    }
}
