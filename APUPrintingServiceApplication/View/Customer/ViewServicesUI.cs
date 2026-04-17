using APUPrintingServiceApplication.Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APUPrintingServiceApplication.View.Customer
{
    public partial class ViewServicesUI : Form
    {
        private readonly CustomerController _customerController;
        private readonly string _customerName;
        
        public ViewServicesUI(string username)
        {
            InitializeComponent();
            _customerController = new CustomerController();
            _customerName = username;
        }

        private void mainMenu_Click(object sender, EventArgs e)
        {
            Hide();
            Form customerForm = new CustomerUI(_customerName);
            customerForm.FormClosed += (s, args) => Close();
            customerForm.Show();
        }

        private void loadServices_Click(object sender, EventArgs e)
        {
            CustomerController controller = new CustomerController();

            dgvServices.DataSource = controller.GetAllServices();
        }
    }
}
