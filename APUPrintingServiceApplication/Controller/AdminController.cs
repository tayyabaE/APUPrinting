using APUPrintingServiceApplication.Data;
using System;
using System.Data;

namespace APUPrintingServiceApplication.Controller
{
    internal class AdminController
    {
        private readonly DBManager dbManager;
        public AdminController()
        {
            dbManager = new DBManager();
        }

        internal DataTable IncomeReport(DateTime startDate, DateTime endDate)
        {
            return dbManager.GetTotalIncomeByService(startDate, endDate);
        }

        internal DataTable RequestReport(DateTime startDate, DateTime endDate)
        {
            return dbManager.GenerateMonthlyRequestReport(startDate, endDate);
        }
    }
}
