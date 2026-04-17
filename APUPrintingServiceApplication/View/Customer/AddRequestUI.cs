using APUPrintingServiceApplication.Controller;
using APUPrintingServiceApplication.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace APUPrintingServiceApplication.View
{
    public partial class AddRequestUI : Form
    {
        private readonly CustomerController _customerController;
        private readonly string _customerName;
        private decimal _totalAmount;
        public AddRequestUI(string username)
        {
            InitializeComponent();
            _customerController = new CustomerController();
            _customerName = username;
            _totalAmount = 0;
            LoadHeader();
            LoadServicesIntoComboBox();
        }

        private void LoadHeader()
        {
            productListBox.Items.Clear();

            string header = string.Format("{0,-6} {1,-40} {2,-10} {3,-15} {4,-10} {5,-15}",
                              "SCode", "Service", "Quantity", "Unit Price", "Is Urgent", "Subtotal");
            _ = productListBox.Items.Add(header);
        }

        private void LoadServicesIntoComboBox()
        {
            List<Service> services = _customerController.GetAllServices();
            serviceDropDown.DisplayMember = "ServiceType";
            serviceDropDown.ValueMember = "ServiceId";
            serviceDropDown.DataSource = services;
        }

        private void AddProduct(int code, string name, int quantity, decimal unitPrice, bool isUrgent, decimal subtotal)
        {
            string productInfo = string.Format("{0,-10} {1,-43} {2,-10} {3,-15:C} {4,-12} {5,-15:C}",
                                       code, name, quantity, unitPrice, isUrgent ? "Yes" : "No", subtotal);

            _ = productListBox.Items.Add(productInfo);
        }

        private void RemoveLastProduct()
        {
            int numberOfItems = productListBox.Items.Count;

           if (numberOfItems > 1)
            {
                string item = productListBox.Items[numberOfItems - 1].ToString();
                _ = item.Substring(0, 6).Trim();
                _ = item.Substring(6, 43).Trim();
                _ = int.Parse(item.Substring(49, 10).Trim());
                _ = decimal.Parse(item.Substring(59, 15).Trim(), NumberStyles.Currency);
                _ = item.Substring(74, 12).Trim();
                decimal subtotal = decimal.Parse(item.Substring(86).Trim(), NumberStyles.Currency);

                _totalAmount -= subtotal;
                totalAmountField.Text = $"RM {_totalAmount}";
                productListBox.Items.RemoveAt(numberOfItems - 1);
            }
            else
            {
                _ = MessageBox.Show("There are no items to remove.");
            }
        }


        private void addProductButton_Click(object sender, EventArgs e)
        {
            if (serviceDropDown.SelectedIndex == -1 || string.IsNullOrWhiteSpace(quantityField.Text))
            {
                _ = MessageBox.Show("Please select a service and enter the quantity.");
                return;
            }

            Service selectedService = (Service)serviceDropDown.SelectedItem;
            if (!int.TryParse(quantityField.Text, out int quantity))
            {
                _ = MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            bool isUrgent = urgentCheckBox.Checked;
            decimal unitPrice = selectedService.Fee;
            decimal subtotal = unitPrice * quantity;

            // Apply surcharge for urgent requests
            if (isUrgent)
            {
                subtotal *= 1.3m; // Adding a 30% surcharge
            }
            _totalAmount += subtotal;
            totalAmountField.Text = $"RM {_totalAmount}";

            AddProduct(selectedService.ServiceId, selectedService.ServiceType, quantity, unitPrice, isUrgent, subtotal);
        }

        private void cancelLastEntityButton_Click(object sender, EventArgs e)
        {
            RemoveLastProduct();
        }

        private void menuButton_Click(object sender, EventArgs e)
        {
            Hide();
            Form customerForm = new CustomerUI(_customerName);
            customerForm.FormClosed += (s, args) => Close();
            customerForm.Show();
        }

        private void paymentButton_Click(object sender, EventArgs e)
        {
            // Check if the ListBox has any items besides the header
            if (productListBox.Items.Count <= 1)
            {
                _ = MessageBox.Show("Please add at least one service to proceed with payment.");
                return;
            }

            for (int i = 1; i < productListBox.Items.Count; i++)
            {
                string item = productListBox.Items[i].ToString();
                // Assuming the productInfo string format is consistent and uses tabs for separation
                _ = item.Split('\t');

                // Extract data from the split string parts
                int serviceId = int.Parse(item.Substring(0, 6).Trim());
                _ = item.Substring(6, 43).Trim();
                int quantity = int.Parse(item.Substring(49, 10).Trim());
                _ = decimal.Parse(item.Substring(59, 15).Trim(), NumberStyles.Currency);
                string isUrgentString = item.Substring(74, 12).Trim();
                bool isUrgent = isUrgentString.Equals("Yes", StringComparison.OrdinalIgnoreCase);

                decimal subtotal = decimal.Parse(item.Substring(86).Trim(), NumberStyles.Currency);

                int requestId = _customerController.AddNewRequest(_customerName, serviceId, quantity, isUrgent, subtotal);


                if (requestId > 0)
                {
                    // Assuming you have a method to add a transaction
                    bool ret = _customerController.AddNewTransaction(requestId);
                    if (!ret)
                    {
                        _ = MessageBox.Show("Failed to add Transaction");
                    }
                }
                else
                {
                    // Handle the error appropriately
                    _ = MessageBox.Show($"Failed to add request for service ID: {serviceId}");
                    return; // Optionally stop processing further items
                }
            }

            // Clear the ListBox after processing all items
            productListBox.Items.Clear();
            LoadHeader();
            totalAmountField.Text = string.Empty;
            _ = MessageBox.Show("All services have been processed and payment is pending.");
        }

        private void serviceDropDown_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (serviceDropDown.SelectedIndex != -1)
            {
                Service selectedService = (Service)serviceDropDown.SelectedItem;
                feeLabel.Text = selectedService.Fee.ToString("C");
            }
        }
    }
}
