using APUPrintingServiceApplication.Data;
using APUPrintingServiceApplication.Model;
using System.Collections.Generic;
using System.Data;

namespace APUPrintingServiceApplication.Controller
{

    internal class ManagerController
    {
        private readonly DBManager dbManager;

        public ManagerController()
        {
            dbManager = new DBManager();
        }

        internal int AcceptPayment(int requestId, string status)
        {
            return dbManager.UpdatePaymentStatus(requestId, status);
        }

        internal int AssignRequestToWorker(int requestId, string username)
        {
            return dbManager.AssignRequestToWorker(requestId, username);
        }

        internal DataTable GetAllRequests()
        {
            return dbManager.GetAllRequests();
        }

        internal List<User> GetAllWorkers()
        {
            return dbManager.GetAllWorkers();
        }
    }
}
