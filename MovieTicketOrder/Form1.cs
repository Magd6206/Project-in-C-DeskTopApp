using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MovieTicketOrder
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        void UpdateTypeMovie()
        {
            UpdateTotalPrice();
            if (rdAction.Checked)
            {
                lbTypeMovie.Text = rdAction.Text;
            }
            else if (rdKids.Checked)
            {
                lbTypeMovie.Text = rdKids.Text;
            }
            else if (rdDrama.Checked)
            {
                lbTypeMovie.Text = rdDrama.Text;
            }
        }
        void UpdateShowTime()
        {
            UpdateTotalPrice();
            if (rdMorning.Checked)
            {
                lbshowtime.Text = rdMorning.Text;
            }
            if(rdNight.Checked)
            {
                lbshowtime.Text = rdNight.Text;
            }
            if(rdAfterNoon.Checked)
            {
                lbshowtime.Text = rdAfterNoon.Text;
            }
        }
        void UpdateChairType()
        {
            UpdateTotalPrice();
            if (rdVIP.Checked)
            {
                lbchairtype.Text = rdVIP.Text;
                chbGlasses.Checked = true;
                chbIceDrink.Checked = true;
                chbPopCorn.Checked = true;
                gbAdditions.Enabled = false;

            }
            if (rdNormal.Checked)
            {
                lbchairtype.Text = rdNormal.Text;
                chbGlasses.Checked = false;
                chbIceDrink.Checked = false;
                chbPopCorn.Checked = false;
                chbGlasses.Enabled = false;
                gbAdditions.Enabled = true;
            }
        }
        void UpdateAdditions()
        {
            UpdateTotalPrice();
            string Additins = "";
            if (chbPopCorn.Checked)
            {
                Additins += "PC";
            }
            if (chbIceDrink.Checked)
            {
                Additins += ",\nID";
            }
            if(chbGlasses.Checked)
            {
                Additins += ",\n3DG";
            }
            if(Additins == "")
            {
                Additins = "No Additions";
            }
            lbadditions.Text = Additins;    
        }
        void PrivatKids() 
        {
            if (rdKids.Checked && rdNight.Checked)
            {
                if (MessageBox.Show("Kids movies are not allowed at night time!", "Action", MessageBoxButtons.OKCancel)== DialogResult.OK)
                {
                    rdNight.Checked = false;
                }
                else
                {
                    rdNight.Checked = false;
                }
                
            }
            
        }
     
        
        private void rdAction_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTypeMovie();
        }

        private void rdDrama_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTypeMovie();
        }

        private void rdKids_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTypeMovie();
            PrivatKids();
        }

        private void rdMorning_CheckedChanged(object sender, EventArgs e)
        {
            UpdateShowTime();
        }

        float UpdateSelectedTypeMovei()
        {
            float price = 0f;
            if (rdAction.Checked)
            {
                price = Convert.ToSingle(rdAction.Tag);
            }
            if(rdDrama.Checked)
            {
                price = Convert.ToSingle(rdDrama.Tag);
            }
            if(rdKids.Checked)
            {
                price = Convert.ToSingle(rdKids.Tag);
                price = (float)(price * 0.35);

            }
            lbPrice.Text = price.ToString();
            return price;
        }
        float UpdateSelectedTime()
        {
            float price = 0f;
            if (rdMorning.Checked)
            {
                price = Convert.ToSingle(rdMorning.Tag);
                price = (float)(price * 0.1);
            }
            if (rdAfterNoon.Checked)
            {
                price = Convert.ToSingle(rdAfterNoon.Tag);
            }
            if (rdNight.Checked)
            {
                price = Convert.ToSingle(rdNight.Tag);
            }
            lbPrice.Text = price.ToString();
            return price;
        }
        float UpdateSelectedChairType()
        {
            float price = 0f;
            if (rdVIP.Checked)
            {
                price = Convert.ToSingle(rdVIP.Tag);
                price = (float)(price * 0.22);

            }
            if (rdNormal.Checked)
            {
                price = Convert.ToSingle(rdNormal.Tag);
            }
            lbPrice.Text = price.ToString();
            return price;
        }
        float UpdateSelectedAdditions()
        {
            float price = 0f;
            if (chbPopCorn.Checked)
            {
                price += Convert.ToSingle(chbPopCorn.Tag);
            }
            if (chbIceDrink.Checked)
            {
                price += Convert.ToSingle(chbIceDrink.Tag);
            }
            if (chbGlasses.Checked)
            {
                price += Convert.ToSingle(chbGlasses.Tag);
            }
            lbPrice.Text = price.ToString();
            return price;
        }
        float UpdateTotalPrice()
        {
            float total = 0f;
            total += UpdateSelectedTypeMovei();
            total += UpdateSelectedTime();
            total += UpdateSelectedChairType();
            total += UpdateSelectedAdditions();
            lbPrice.Text = total.ToString();
            return total;
        }
       
        void CalculateTotalPrice()
        {
            float total = UpdateTotalPrice();
            lbPrice.Text = total.ToString();
        }

        private void rdAfterNoon_CheckedChanged(object sender, EventArgs e)
        {
            UpdateShowTime();
        }

        private void rdNight_CheckedChanged(object sender, EventArgs e)
        {
            UpdateShowTime();
            PrivatKids();
        }

        private void chbPopCorn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateAdditions();
        }

        private void chbIceDrink_CheckedChanged(object sender, EventArgs e)
        {
            UpdateAdditions();
        }

        private void chbGlasses_CheckedChanged(object sender, EventArgs e)
        {
            UpdateAdditions();
        }

        private void rdVIP_CheckedChanged(object sender, EventArgs e)
        {
            UpdateChairType();
        }

        private void rdNormal_CheckedChanged(object sender, EventArgs e)
        {
            UpdateChairType();
        }

        private void btnRevers_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Your Order is Reversed", "Action", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                gbAdditions.Enabled = false;
                gbChairType.Enabled = false;
                gbSchowTime.Enabled= false;
                gbTypeMove.Enabled = false;
                MessageBox.Show("Thank You for Your Order","StateOrder" , MessageBoxButtons.OK);
            }
            else
            {
                MessageBox.Show("You Can Edit Order", "Cancel", MessageBoxButtons.OK);

            }

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            gbAdditions.Enabled = true;
            gbChairType.Enabled = true;
            gbSchowTime.Enabled = true;
            gbTypeMove.Enabled = true;
            lbPrice.Text = "0";
            lbadditions.Text = "No Additions";
            lbchairtype.Text = "NoThing";
            lbshowtime.Text = "NoThing";
            lbTypeMovie.Text = "NoThing";
        }

        private void lbPrice_Click(object sender, EventArgs e)
        {
            CalculateTotalPrice();
        }
       /* private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color black = Color.FromArgb(255 , 0 , 0 , 0);
            Pen pen = new Pen(black , 5);
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            e.Graphics.DrawLine(pen,10 ,10 , 10 , 20);

        }
       */
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
