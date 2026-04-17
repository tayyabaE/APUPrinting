using APUPrintingServiceApplication.Controller;
using System;
using System.Data;
using System.Windows.Forms;

namespace APUPrintingServiceApplication.View
{
    public partial class ViewRequestUI : Form
    {
        private readonly CustomerController customerController;
        private readonly string username;
        public ViewRequestUI(string _username)
        {
            InitializeComponent();
            customerController = new CustomerController();
            username = _username;
            LoadUserRequests(_username);
        }

        private void LoadUserRequests(string username)
        {
            DataTable requests = customerController.GetCustomerRequests(username);
            dataGridView.DataSource = requests;
        }

        private void menuButton_Click(object sender, EventArgs e)
        {
            Hide();
            Form customerForm = new CustomerUI(username);
            customerForm.FormClosed += (s, args) => Close();
            customerForm.Show();
        }
    }
}
