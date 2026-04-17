using APUPrintingServiceApplication.Controller;
using System;
using System.Windows.Forms;

namespace APUPrintingServiceApplication.View
{
    public partial class AdminUI : Form
    {
        private readonly AdminController adminController;
        public AdminUI()
        {
            InitializeComponent();
            adminController = new AdminController();
        }

        private void addUserButton_Click(object sender, EventArgs e)
        {
            Hide();
            Form userForm = new UserForm();
            userForm.FormClosed += (s, args) => Close();
            userForm.Show();
        }

        private void reportsButton_Click(object sender, EventArgs e)
        {
            Hide();
            Form reportForm = new ReportUI();
            reportForm.FormClosed += (s, args) => Close();
            reportForm.Show();
        }

        private void logOutButton_Click(object sender, EventArgs e)
        {
            Hide();
            Form loginForm = new LoginUI();
            loginForm.FormClosed += (s, args) => Close();
            loginForm.Show();
        }
    }
}
