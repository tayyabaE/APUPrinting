using APUPrintingServiceApplication.Controller;
using System;
using System.Data;
using System.Windows.Forms;

namespace APUPrintingServiceApplication.View.Manager
{
    public partial class PaymentUI : Form
    {
        private readonly ManagerController controller;
        public PaymentUI()
        {
            InitializeComponent();
            controller = new ManagerController();
            LoadAllRequests();
        }

        private void LoadAllRequests()
        {
            dataGridView.DataSource = controller.GetAllRequests();
        }

        private void paymentButton_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                _ = MessageBox.Show("Please select a row first.");
                return;
            }
            // Get the selected request
            DataRowView dataRowView = (DataRowView)dataGridView.SelectedRows[0].DataBoundItem;


            DataRow dataRow = dataRowView.Row;
            int requestId = Convert.ToInt32(dataRow["RequestId"]);
            string status = Convert.ToString(dataRow["PaymentStatus"]);

            if (status == "Completed")
            {
                _ = MessageBox.Show("Payment is already accepted");
            }
            else
            {
                int result = controller.AcceptPayment(requestId, "Completed");

                if (result > 0)
                {
                    string customer = Convert.ToString(dataRow["UserId"]);
                    int serviceId = Convert.ToInt32(dataRow["ServiceId"]);
                    int Quantity = Convert.ToInt32(dataRow["Quantity"]);
                    bool isUrgent = Convert.ToBoolean(dataRow["Urgent"]);
                    decimal totalCost = Convert.ToDecimal(dataRow["TotalCost"]);
                    DateTime requestDate = Convert.ToDateTime(dataRow["RequestDate"]);


                    string urgentDisplay = isUrgent ? "Yes" : "No";
                    string receipt = $"Receipt\n" +
                                        $"--------------------------------\n" +
                                        $"Customer: {customer}\n" +
                                        $"Service ID: {serviceId}\n" +
                                        $"Quantity: {Quantity}\n" +
                                        $"Urgent: {urgentDisplay}\n" +
                                        $"Total Cost: {totalCost:C}\n" +
                                        $"Request Date: {requestDate:yyyy-MM-dd}\n" +
                                        $"--------------------------------\n" +
                                        $"Thank you for your business!";

                    _ = MessageBox.Show(receipt);
                    LoadAllRequests(); // Refresh the list

                }
                else
                {
                    _ = MessageBox.Show("Failed to accept payment.");
                }
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Hide();
            Form managerForm = new ManagerUI();
            managerForm.FormClosed += (s, args) => Close();
            managerForm.Show();
        }
    }
}
