using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ItemNamespace;

namespace CashierApplication
{
    public partial class frmPurchaseDiscountedItem : Form
    {
        DiscountedItem discountedItem;

        public frmPurchaseDiscountedItem()
        {
            InitializeComponent();
        }

        private void frmPurchaseDiscountedItem_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_Compute_Click(object sender, EventArgs e)
        {
            string name = txtItem.Text;
            double price = Convert.ToDouble(txtPrice.Text);
            int quantity = Convert.ToInt32(txtQuantity.Text);
            double discount = Convert.ToDouble(txtDiscount.Text);

            discountedItem = new DiscountedItem(name, price, quantity, discount);

            double total = discountedItem.getTotalPrice();
            lblTotal.Text = total.ToString();
        }

        private void btn_Submit_Click(object sender, EventArgs e)
        {
            double payment = Convert.ToDouble(txtPayment.Text);

            discountedItem.setPayment(payment);
            double change = discountedItem.getChange();

            lblChange.Text = change.ToString();
        }

        private void lbl_totalamount_Click(object sender, EventArgs e)
        {

        }

        private void lbl_Change_Click(object sender, EventArgs e)
        {

        }
    }
}
