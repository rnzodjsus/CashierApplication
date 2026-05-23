using System;
using System.Windows.Forms;
using ItemNamespace;

namespace CashierApplication
{
    public partial class frmPurchaseDiscountedItem : Form
    {
        private DiscountedItem discountedItem; 

        public frmPurchaseDiscountedItem()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            string name = txtItem.Text;
            double price = Convert.ToDouble(txtPrice.Text);
            int quantity = Convert.ToInt32(txtQuantity.Text);
            double discount = Convert.ToDouble(txtDiscount.Text);

            discountedItem = new DiscountedItem(name, price, quantity, discount);
            double total = discountedItem.getTotalPrice();
            lblTotalAmount.Text = total.ToString("F2");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (discountedItem == null)
            {
                MessageBox.Show("Please compute the total first before submitting payment.");
                return;
            }

            double payment = Convert.ToDouble(txtPayment.Text);
            discountedItem.setPayment(payment);
            lblChangeAmount.Text = discountedItem.getChange().ToString("F2");


        }
        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLoginAccount loginForm = new frmLoginAccount();
            loginForm.Show();
            this.Close();
        }

        private void exitApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
