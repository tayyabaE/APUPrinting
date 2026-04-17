using APUPrintingServiceApplication.Controller;
using System;
using System.Data;
using System.Windows.Forms;

namespace APUPrintingServiceApplication.View
{
    public partial class ReportUI : Form
    {
        private readonly AdminController adminController;
        private readonly DateTime startDate;
        private readonly DateTime endDate;
        public ReportUI()
        {
            InitializeComponent();
            adminController = new AdminController();
            endDate = DateTime.Now;
            startDate = endDate.AddMonths(-1);
        }

        private void menuButton_Click(object sender, EventArgs e)
        {
            Hide();
            Form adminForm = new AdminUI();
            adminForm.FormClosed += (s, args) => Close();
            adminForm.Show();
        }

        private void requestsButton_Click(object sender, EventArgs e)
        {
            DataTable data = adminController.RequestReport(startDate, endDate);
            reportGridview.DataSource = null; // Clear all rows
            reportGridview.DataSource = data;
        }

        private void incomeButton_Click(object sender, EventArgs e)
        {
            DataTable data = adminController.IncomeReport(startDate, endDate);
            reportGridview.DataSource = null; // Clear all rows
            reportGridview.DataSource = data;
        }
    }
}
