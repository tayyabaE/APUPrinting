using APUPrintingServiceApplication.Data;
using System.Data;

namespace APUPrintingServiceApplication.Controller
{

    internal class WorkerController
    {
        private readonly DBManager dbManager;
        public WorkerController()
        {
            dbManager = new DBManager();
        }
        internal DataTable GetWorkerRequests(string workerId)
        {
            return dbManager.GetWorkerRequests(workerId);
        }

        internal int MarkAsCompleted(int requestId)
        {
            return dbManager.UpdateRequestStatus(requestId, "Completed");
        }
    }
}
