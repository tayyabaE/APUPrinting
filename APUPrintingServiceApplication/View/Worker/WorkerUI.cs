using APUPrintingServiceApplication.Controller;
using System;
using System.Data;
using System.Windows.Forms;

namespace APUPrintingServiceApplication.View
{
    public partial class WorkerUI : Form
    {
        private readonly WorkerController controller;
        private readonly string workerId;
        public WorkerUI(string username)
        {
            InitializeComponent();
            controller = new WorkerController();
            workerId = username;
            LoadWorkerRequests();
        }

        private void LoadWorkerRequests()
        {
            requestGridView.DataSource = controller.GetWorkerRequests(workerId);
        }

        private void markCompleteButton_Click(object sender, EventArgs e)
        {
            DataRowView dataRowView = (DataRowView)requestGridView.SelectedRows[0].DataBoundItem;

            if (dataRowView == null)
            {
                _ = MessageBox.Show("Please select the Transaction First");
            }
            else
            {
                DataRow dataRow = dataRowView.Row;
                int requestId = Convert.ToInt32(dataRow["RequestId"]);
                string status = Convert.ToString(dataRow["Status"]);

                if (status == "Completed")
                {
                    _ = MessageBox.Show("This Request is already Completed");
                }
                else
                {
                    // Assign the request to the worker
                    int result = controller.MarkAsCompleted(requestId);

                    if (result > 0)
                    {
                        _ = MessageBox.Show("Request completed successfully.");
                        LoadWorkerRequests(); // Refresh the list
                    }
                    else
                    {
                        _ = MessageBox.Show("Failed to complete request.");
                    }
                }
            }
        }

        private void logOutButton_Click(object sender, EventArgs e)
        {
            Hide();
            Form form = new LoginUI();
            form.FormClosed += (s, args) => Close();
            form.Show();
        }
    }
}
