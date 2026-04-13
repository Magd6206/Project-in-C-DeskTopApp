using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFirstWinFormProject
{
    public partial class FormMessageBoxs : Form
    {
        public FormMessageBoxs()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (MessageBox.Show("Are you Sure", "Confirm", MessageBoxButtons.OKCancel,MessageBoxIcon.Question) == DialogResult.OK)
            {
                this.Close();

            }
            else
            {
                MessageBox.Show("Cancelled");
            }
        }

        private void FormMessageBoxs_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
            checkedListBox1.SelectedIndex = 0;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            linkLabel1.LinkVisited = true;
            System.Diagnostics.Process.Start("https://www.google.com");
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //notifyIcon1.Icon = SystemIcons.Application;
            //notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
            //notifyIcon1.BalloonTipTitle = "Notification";
            //notifyIcon1.BalloonTipText = "This is a sample notification";
            //notifyIcon1.ShowBalloonTip(5000);


            progressBar1.Value = 0;
            progressBar1.Maximum = 100;
            progressBar1.Minimum = 0;
            for (int i = 0; i <= 100; i+=10)
            {
                progressBar1.Value = i;
                System.Threading.Thread.Sleep(500);
                label1.Text = ((float) progressBar1.Value / progressBar1.Maximum * 100).ToString() + "%";
                progressBar1.Refresh();
                label1.Refresh();
            }
        }

        private void notifyIcon1_BalloonTipClosed(object sender, EventArgs e)
        {
            MessageBox.Show("Notification Closed" , "" , MessageBoxButtons.OK);
        }

        private void treeView1_DoubleClick(object sender, EventArgs e)
        {
            MessageBox.Show(treeView1.SelectedNode.Text);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            progressBar1.Value = 0;
            progressBar1.Maximum = 100;
            progressBar1.Minimum = 0;
            label1.Text = "0%";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
           ListViewItem item = new ListViewItem("2");
            item.SubItems.Add("ahmad");
            listView1.Items.Add(item);
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
           label1.Text = trackBar1.Value.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            saveFileDialog1.InitialDirectory = @"C:\";
            saveFileDialog1.Title = "Save your file";
            saveFileDialog1.DefaultExt = "txt";
            saveFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            saveFileDialog1.FilterIndex = 1;
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show(saveFileDialog1.FileName);
            }
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void deletTitleToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if(colorDialog1.ShowDialog() == DialogResult.OK)
            {
                button4.BackColor = colorDialog1.Color;
            }
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            if(fontDialog1.ShowDialog() == DialogResult.OK)
            {
                button4.Font = fontDialog1.Font;
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if(!string.IsNullOrEmpty(tbadd.Text))
                Member.Items.Add(tbadd.Text);
                tbadd.Text="";
            tbadd.Focus();
        }
    }
}
