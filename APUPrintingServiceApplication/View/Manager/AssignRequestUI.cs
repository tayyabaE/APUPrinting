using APUPrintingServiceApplication.Controller;
using APUPrintingServiceApplication.Model;
using System;
using System.Data;
using System.Windows.Forms;

namespace APUPrintingServiceApplication.View.Manager
{
    public partial class AssignRequestUI : Form
    {
        private readonly ManagerController controller;
        public AssignRequestUI()
        {
            InitializeComponent();
            controller = new ManagerController();
            LoadAllRequests();
            LoadWorkers();
        }

        private void LoadWorkers()
        {
            System.Collections.Generic.List<User> workers = controller.GetAllWorkers();
            workersDropDown.DataSource = workers;
            workersDropDown.DisplayMember = "Username";
        }

        private void LoadAllRequests()
        {
            requestGridView.DataSource = controller.GetAllRequests();
        }

        private void assignRequestButton_Click(object sender, EventArgs e)
        {
            DataRowView dataRowView = (DataRowView)requestGridView.SelectedRows[0].DataBoundItem;

            if (dataRowView == null)
            {
                _ = MessageBox.Show("Please select the Transaction First");
            }

            else
            {
                User selectedWorker = (User)workersDropDown.SelectedItem;

                DataRow dataRow = dataRowView.Row;
                int requestId = Convert.ToInt32(dataRow["RequestId"]);
                string status = Convert.ToString(dataRow["Status"]);

                if (status != "New")
                {
                    _ = MessageBox.Show("Alreay worker is assigned to this Request");
                }
                else
                {
                    // Assign the request to the worker
                    int result = controller.AssignRequestToWorker(requestId, selectedWorker.Username);

                    if (result > 0)
                    {
                        _ = MessageBox.Show("Request assigned successfully.");
                        LoadAllRequests(); // Refresh the list
                    }
                    else
                    {
                        _ = MessageBox.Show("Failed to assign request.");
                    }
                }


            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Hide();
            Form form = new ManagerUI();
            form.FormClosed += (s, args) => Close();
            form.Show();
        }
    }
}
