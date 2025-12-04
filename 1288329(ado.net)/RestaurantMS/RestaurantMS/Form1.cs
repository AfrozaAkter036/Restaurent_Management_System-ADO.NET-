using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantMS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void insertUpdateDelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRestaurant fr = new frmRestaurant();
            fr.Show();
        }

        private void insertUpdateDeleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFoodCategory ffc = new frmFoodCategory();
            ffc.Show();
        }


        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMenuInfo fmi = new frmMenuInfo(sender,e);
            fmi.Show();
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void reportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            report rp = new report();
            rp.Show();
        }
    }
}
