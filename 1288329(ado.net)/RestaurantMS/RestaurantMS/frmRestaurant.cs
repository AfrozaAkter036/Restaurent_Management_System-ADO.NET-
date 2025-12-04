using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantMS
{
    public partial class frmRestaurant : Form
    {
        SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-GRAC75K;Initial Catalog=RestaurantDB;Integrated Security=True");
        public frmRestaurant()
        {
            InitializeComponent();
        }

        private void frmRestaurant_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid()
        {
            SqlDataAdapter sqlda = new SqlDataAdapter("select * from restaurantInfo", sqlcon);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                sqlcon.Open();
                SqlCommand sqlcmd = new SqlCommand();
                sqlcmd.Connection = sqlcon;
                sqlcmd.CommandText = "insert into restaurantInfo(Id,restaurantName) values(" + txtId.Text + ",'" + txtRestaurantName.Text + "')";
                sqlcmd.ExecuteNonQuery();
                MessageBox.Show(" Inserted SuccessFull !!", "Insert Message");
                LoadGrid();
                txtId.Text = "";
                txtRestaurantName.Text = "";
                sqlcon.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Valid Data!!\n" + ex.Message);
                sqlcon.Close();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                sqlcon.Open();
                SqlCommand sqlcmd = new SqlCommand();
                sqlcmd.Connection = sqlcon;
                sqlcmd.CommandText = "update restaurantInfo set restaurantName='" + txtRestaurantName.Text
                    + "' where Id=" + txtId.Text + "";
                sqlcmd.ExecuteNonQuery();
                MessageBox.Show(" Update SuccessFull !!", "Update Message");
                LoadGrid();
                txtId.Text = "";
                txtRestaurantName.Text = "";
                sqlcon.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Valid Data!!\n" + ex.Message);
                sqlcon.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                sqlcon.Open();
                SqlCommand sqlcmd = new SqlCommand();
                sqlcmd.Connection = sqlcon;
                sqlcmd.CommandText = "delete from restaurantInfo where Id=" + txtId.Text + "";
                sqlcmd.ExecuteNonQuery();
                MessageBox.Show(" Delete SuccessFull !!", "Delete Message");
                LoadGrid();
                txtId.Text = "";
                txtRestaurantName.Text = "";
                sqlcon.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Valid Data!!\n" + ex.Message);
                sqlcon.Close();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtId.Clear();
            txtRestaurantName.Clear();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
            sqlcon.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select Id,restaurantName from restaurantInfo where Id=" + id + " ", sqlcon);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                txtId.Text = dt.Rows[0][0].ToString();
                txtRestaurantName.Text = dt.Rows[0][1].ToString();
            }
            sqlcon.Close();
        }
    }
}
