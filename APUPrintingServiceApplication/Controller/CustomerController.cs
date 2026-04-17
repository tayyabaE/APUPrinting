using APUPrintingServiceApplication.Data;
using APUPrintingServiceApplication.Model;
using System;
using System.Collections.Generic;
using System.Data;

namespace APUPrintingServiceApplication.Controller
{
    internal class CustomerController
    {
        private readonly DBManager _dbManager;
        public CustomerController()
        {
            _dbManager = new DBManager();
        }

        internal int AddNewRequest(string customerName, int serviceId, int quantity, bool isUrgent, decimal subtotal)
        {
            Request request = new Request
            {
                UserId = customerName,
                ServiceId = serviceId,
                Quantity = quantity,
                Urgent = isUrgent,
                TotalCost = subtotal,
                RequestDate = DateTime.Now,

            };
            return _dbManager.AddRequest(request);
        }

        internal bool AddNewTransaction(int requestId)
        {
            Transaction transaction = new Transaction
            {
                RequestId = requestId
            };

            return _dbManager.AddTransaction(transaction);
        }

        internal List<Service> GetAllServices()
        {
            DataTable serviceTable = _dbManager.GetAllServices();
            List<Service> services = new List<Service>();

            foreach (DataRow row in serviceTable.Rows)
            {
                services.Add(new Service
                {
                    ServiceId = Convert.ToInt32(row["ServiceId"]),
                    ServiceType = row["ServiceType"].ToString(),
                    Fee = Convert.ToDecimal(row["Fee"])
                });
            }

            return services;
        }

        internal DataTable GetCustomerRequests(string username)
        {
            return _dbManager.GetUserRequests(username);
        }
        public DataTable GetCustomerPayments(string username)
        {
            return _dbManager.GetCustomerPayments(username);
        }
        public bool PayTransaction(int transactionId)
        {
            return _dbManager.PayTransaction(transactionId);
        }
    }
}
