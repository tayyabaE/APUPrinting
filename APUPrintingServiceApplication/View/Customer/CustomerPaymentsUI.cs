using APUPrintingServiceApplication.Controller;
using APUPrintingServiceApplication.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace APUPrintingServiceApplication.View.Customer
{
    public partial class CustomerPaymentsUI : Form
    {
        
        private readonly CustomerController _customerController;
        private readonly string _customerName;

        public CustomerPaymentsUI(string username)
        {
            InitializeComponent();
            _customerController = new CustomerController();
            _customerName = username;
           
        }

        private void btnLoadPayments_Cick(object sender, EventArgs e)
        {
            CustomerController controller = new CustomerController();
            paymentGrid.DataSource = controller.GetCustomerPayments(_customerName);
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            Hide();
            Form customerForm = new CustomerUI(_customerName);
            customerForm.FormClosed += (s, args) => Close();
            customerForm.Show();
        }

        private void btnPayNow_Click(object sender, EventArgs e)
        {
            CustomerController controller = new CustomerController();
            string status = paymentGrid.SelectedRows[0].Cells["PaymentStatus"].Value.ToString();

            if (status == "Paid")
            {
                MessageBox.Show("This request is already paid.");
                return;
            }
            if (paymentGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a payment first.");
                return;
            }

            int transactionId = Convert.ToInt32(
                paymentGrid.SelectedRows[0].Cells["TransactionId"].Value
            );

            bool result = controller.PayTransaction(transactionId);

            if (result)
            {
                MessageBox.Show("Payment successful!");
                paymentGrid.DataSource = controller.GetCustomerPayments(_customerName);
            }
            else
            {
                MessageBox.Show("Payment failed.");
            }
        }
    }
}
