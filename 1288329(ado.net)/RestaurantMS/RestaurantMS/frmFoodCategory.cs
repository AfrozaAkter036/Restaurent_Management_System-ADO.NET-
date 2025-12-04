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
    public partial class frmFoodCategory : Form
    {
        SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-GRAC75K;Initial Catalog=RestaurantDB;Integrated Security=True");
        public frmFoodCategory()
        {
            InitializeComponent();
        }

        private void frmFoodCategory_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid()
        {
            SqlDataAdapter sqlda = new SqlDataAdapter("select * from foodCategory", sqlcon);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView2.DataSource = dt;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                sqlcon.Open();
                SqlCommand sqlcmd = new SqlCommand();
                sqlcmd.Connection = sqlcon;
                sqlcmd.CommandText = "insert into foodCategory(categoryId,categoryName) values(" + txtId.Text + ",'" + txtCategoryName.Text + "')";
                sqlcmd.ExecuteNonQuery();
                MessageBox.Show("Insert Successfully", "Insert Message");
                LoadGrid();
                txtId.Text = "";
                txtCategoryName.Text = "";
                sqlcon.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Valid Input\n" + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                sqlcon.Open();
                SqlCommand sqlcmd = new SqlCommand();
                sqlcmd.Connection = sqlcon;
                sqlcmd.CommandText = "update foodCategory set Category='" + txtCategoryName.Text
                    + "' where categoryId=" + txtId.Text + "";
                sqlcmd.ExecuteNonQuery();
                MessageBox.Show("Data Update Successfully", "Update info");
                LoadGrid();
                txtId.Text = "";
                txtCategoryName.Text = "";
                sqlcon.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data Update Successfully!!\n" + ex.Message);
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
                sqlcmd.CommandText = "delete from foodCategory where categoryId=" + txtId.Text + "";
                sqlcmd.ExecuteNonQuery();
                MessageBox.Show("Data Deleted Successfully!!", "Delete Message");
                LoadGrid();
                txtId.Text = "";
                txtCategoryName.Text = "";
                sqlcon.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data Delete Successfully!!\n" + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtId.Clear();
            txtCategoryName.Clear();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int id = Convert.ToInt32(dataGridView2.Rows[e.RowIndex].Cells[0].Value);
            sqlcon.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select categoryId,categoryName from foodCategory where categoryId=" + id + " ", sqlcon);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                txtId.Text = dt.Rows[0][0].ToString();
                txtCategoryName.Text = dt.Rows[0][1].ToString();
            }
            sqlcon.Close();
        }
    }
}
