using APUPrintingServiceApplication.View.Manager;
using System;
using System.Windows.Forms;

namespace APUPrintingServiceApplication.View
{
    public partial class ManagerUI : Form
    {
        public ManagerUI()
        {
            InitializeComponent();
        }

        private void requestsButton_Click(object sender, EventArgs e)
        {
            Hide();
            Form form = new AssignRequestUI();
            form.FormClosed += (s, args) => Close();
            form.Show();
        }

        private void paymentsButton_Click(object sender, EventArgs e)
        {
            Hide();
            Form form = new PaymentUI();
            form.FormClosed += (s, args) => Close();
            form.Show();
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
