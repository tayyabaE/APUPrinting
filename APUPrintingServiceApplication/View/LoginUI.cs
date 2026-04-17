using APUPrintingServiceApplication.Controller;
using System;
using System.Windows.Forms;

namespace APUPrintingServiceApplication.View
{
    public partial class LoginUI : Form
    {
        public LoginUI()
        {
            InitializeComponent();
        }

        private void signInButton_Click(object sender, EventArgs e)
        {
            string role = roleDropDown.SelectedItem?.ToString();
            string username = usernameField.Text;
            string password = passwordField.Text;

            UserController controller = new UserController();
            Model.User user = controller.authenticateUser(username, password, role);
            if (user != null)
            {
                if (user.Role == "Customer")
                {
                    Hide();
                    Form customerForm = new CustomerUI(username);
                    customerForm.FormClosed += (s, args) => Close();
                    customerForm.Show();
                }
                else if (user.Role == "Manager")
                {
                    Hide();
                    Form managerForm = new ManagerUI();
                    managerForm.FormClosed += (s, args) => Close();
                    managerForm.Show();
                }
                else if (user.Role == "Admin")
                {
                    Hide();
                    Form adminForm = new AdminUI();
                    adminForm.FormClosed += (s, args) => Close();
                    adminForm.Show();
                }
                else if (user.Role == "Worker")
                {
                    Hide();
                    Form workerForm = new WorkerUI(username);
                    workerForm.FormClosed += (s, args) => Close();
                    workerForm.Show();
                }


            }
            else
            {
                _ = MessageBox.Show("Invalid username or password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
