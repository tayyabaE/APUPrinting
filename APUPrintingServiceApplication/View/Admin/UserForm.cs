using APUPrintingServiceApplication.Controller;
using APUPrintingServiceApplication.Model;
using System;
using System.Windows.Forms;

namespace APUPrintingServiceApplication.View
{

    public partial class UserForm : Form
    {
        private readonly UserController controller;
        public UserForm()
        {
            InitializeComponent();
            controller = new UserController();

        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            User user = new User
            {
                Username = usernameField.Text,
                Password = passwordField.Text,
                Role = roleDropdown.SelectedItem.ToString(),
                Email = emailField.Text,
                ContactNumber = phoneField.Text
            };
            _ = controller.addUser(user)
                ? MessageBox.Show("User added successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                : MessageBox.Show("Please provide correct details", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Hide();
            Form adminUI = new AdminUI();
            adminUI.FormClosed += (s, args) => Close();
            adminUI.Show();
        }
    }
}
