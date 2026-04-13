using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectPizza
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        void UpdateSize()
        {
            UpdateTotalPrice();
            if (rdkurz.Checked)
            {
                labsizeteig.Text = rdkurz.Text;
            }
            if (rdMitte.Checked)
            {
                labsizeteig.Text = rdMitte.Text;
            }
            if (rdGroS.Checked)
            {
                labsizeteig.Text = rdGroS.Text;
            }
        }

        void UpdateTeig()
        {
            UpdateTotalPrice();
            if (rdschlank.Checked)
            {
                labtyp.Text = rdschlank.Text;
            }
            if (rdFitt.Checked)
            {
                labtyp.Text = rdFitt.Text;
            }
        }
        void UpdateToppings()
        {
            UpdateTotalPrice();
            string sToppings = "";
            if (chbextra.Checked)
            {
                sToppings = "Extra schees";
            }
            if (chbmuchroom.Checked)
            {
                sToppings += " , maushrooms" ;
            }
            if (chbolivs.Checked)
            {
                sToppings = ", oliv " ;
            }
            if(chbonin.Checked)
            {
                sToppings += " ,onion";
            }
            if (chbprppers.Checked)
            {
                sToppings += " , perppes";
            }
            if (chbtomato.Checked)
            {
                sToppings += ", tommato " ;
            }
            if(sToppings.StartsWith(" ,"))
            {
                sToppings = sToppings.Substring(1 ,sToppings.Length - 1).Trim();
            }
            if(sToppings == "")
            {
                sToppings = "No Toppings selected";
            }
            labtpen.Text = sToppings;
        }
        float GetSelectedSizePrice() 
        {
            if (rdFitt.Checked)
            {
               return Convert.ToSingle(rdFitt.Tag);
            }
            else
            {
                return Convert.ToSingle(rdschlank.Tag);
            }
        }
        float GetSelectedSizePizzaPrice() 
        {
            if (rdkurz.Checked)
            {
                return Convert.ToSingle(rdkurz.Tag);
            }
            else if (rdMitte.Checked)
            {
                return Convert.ToSingle(rdMitte.Tag);
            }
            else
            {
                return Convert.ToSingle(rdGroS.Tag);
            }
        }
        float GetSelectedToppingsPrice()
        {
            float fToppingsPrice = 0;
            if (chbextra.Checked)
            {
                fToppingsPrice += Convert.ToSingle(chbextra.Tag);
            }
             if (chbmuchroom.Checked)
            {
                fToppingsPrice += Convert.ToSingle(chbmuchroom.Tag);
            }
             if (chbolivs.Checked)
            {
                fToppingsPrice += Convert.ToSingle(chbolivs.Tag);
            }
             if (chbonin.Checked)
            {
                fToppingsPrice += Convert.ToSingle(chbonin.Tag);
            }
             if (chbprppers.Checked)
            {
                fToppingsPrice += Convert.ToSingle(chbprppers.Tag);
            }
             if (chbtomato.Checked)
            {
                fToppingsPrice += Convert.ToSingle(chbtomato.Tag);
            }
           return fToppingsPrice;
        }
        float CalculateTotalPrice()
        {
            float fTotalPrice = 0;
            fTotalPrice += GetSelectedSizePrice();
            fTotalPrice += GetSelectedSizePizzaPrice();
            fTotalPrice += GetSelectedToppingsPrice();
            return fTotalPrice;
        }

        void UpdateTotalPrice() 
        {
            float fTotalPrice = CalculateTotalPrice();
            labpraiczero.Text = "Total Price: $" + fTotalPrice.ToString("0.00");
        }
        private void rdkurz_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize(); 
        }

        private void rdMitte_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rdGroS_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rdschlank_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTeig();
        }

        private void rdFitt_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTeig();
        }

        private void chbextra_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chbmuchroom_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chbtomato_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chbonin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chbolivs_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chbprppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void btnfrage_Click(object sender, EventArgs e)
        {
          if(MessageBox.Show("Confirm order?" , "Confirm Order" , MessageBoxButtons.OKCancel , MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order confirmed! Thank you for ordering Pizza!" , "Order Confirmed" , MessageBoxButtons.OK , MessageBoxIcon.Information);
                btnfrage.Enabled = false;
                GBSize.Enabled = false;
                GBTeig.Enabled = false;
                GBToppings.Enabled = false;
                groupBox1.Enabled = false;
            }
           
        }

        private void btnanfrodern_Click(object sender, EventArgs e)
        {
            btnfrage.Enabled = true;
            GBSize.Enabled = true;
            GBTeig.Enabled = true;
            GBToppings.Enabled = true;
            groupBox1.Enabled = true;
        }
    }
}
