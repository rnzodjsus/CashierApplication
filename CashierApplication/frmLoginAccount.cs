using System;
using System.Windows.Forms;
using UserAccountNamespace;

namespace CashierApplication
{
    public partial class frmLoginAccount : Form
    {
        private Cashier cashier;

        public frmLoginAccount()
        {
            InitializeComponent();
            cashier = new Cashier("Clarisa Castro", "Finance", "cashier101", "password123");
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text; //cahier101
            string password = txtPassword.Text; //password123

            if (cashier.validateLogin(username, password))
            {
                MessageBox.Show($"Welcome {cashier.getFullName()} of {cashier.getDepartment()}", "Login Successful");

                frmPurchaseDiscountedItem purchaseForm = new frmPurchaseDiscountedItem();
                this.Hide();
                purchaseForm.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failedd");
            }
        }
    }
    }

