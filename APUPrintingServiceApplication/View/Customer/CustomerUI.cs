using APUPrintingServiceApplication.View.Customer;
using System;
using System.Windows.Forms;

namespace APUPrintingServiceApplication.View
{
    public partial class CustomerUI : Form
    {
        private readonly string _username;
        public CustomerUI(string username)
        {
            InitializeComponent();
            _username = username;
        }

        private void addRequestButton_Click(object sender, EventArgs e)
        {
            Hide();
            Form requestForm = new AddRequestUI(_username);
            requestForm.FormClosed += (s, args) => Close();
            requestForm.Show();
        }

        private void viewRequestsButton_Click(object sender, EventArgs e)
        {
            Hide();
            Form requestForm = new ViewRequestUI(_username);
            requestForm.FormClosed += (s, args) => Close();
            requestForm.Show();
        }

        private void logOutButton_Click(object sender, EventArgs e)
        {
            Hide();
            Form loginForm = new LoginUI();
            loginForm.FormClosed += (s, args) => Close();
            loginForm.Show();
        }

        private void viewServicesButton_click(object sender, EventArgs e)
        {
            Hide();
            Form serviceForm = new ViewServicesUI(_username);
            serviceForm.FormClosed += (s, args) => Close();
            serviceForm.Show();
        }

        private void btnViewPayments_clic(object sender, EventArgs e)
        {
            Hide();
            Form paymentsForm = new CustomerPaymentsUI(_username);
            paymentsForm.FormClosed += (s, args) => Close();
            paymentsForm.Show();
        }
    }
}
