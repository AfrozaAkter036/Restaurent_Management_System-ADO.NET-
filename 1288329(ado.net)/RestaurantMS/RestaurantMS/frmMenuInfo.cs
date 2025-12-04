using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantMS
{
    public partial class frmMenuInfo : Form
    {
        SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-GRAC75K;Initial Catalog=RestaurantDB;Integrated Security=True");
        SqlTransaction tran;
        public frmMenuInfo(object sender, EventArgs e)
        {
            InitializeComponent();
        }

        private void frmMenuInfo_Load(object sender, EventArgs e)
        {
            LoadGrid(sender, e);
            LoadRestaurantCombo(sender, e);
            LoadCategoryCombo(sender, e);
            PositionComboBox(sender, e);
        }

        private void PositionComboBox(object sender, EventArgs e)
        {
            sqlcon.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("select * from Position", sqlcon);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            DataRow TopItem = dt.NewRow();
            TopItem[0] = "-1";
            TopItem[1] = "--select--";
            dt.Rows.InsertAt(TopItem, 0);
            dgvcmbPosition.ValueMember = "PositionId";
            dgvcmbPosition.DisplayMember = "PositionName";
            dgvcmbPosition.DataSource = dt;

            sqlcon.Close();
        }

        private void LoadCategoryCombo(object sender, EventArgs e)
        {
            sqlcon.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("select * from foodCategory", sqlcon);
            DataSet ds = new DataSet();
            sqlda.Fill(ds);
            DataRow newRow = ds.Tables[0].NewRow();
            newRow[0] = "-1";
            newRow[1] = "---Select Category---";
            ds.Tables[0].Rows.InsertAt(newRow, 0);
            cmbCategoryId.DataSource = ds.Tables[0];
            cmbCategoryId.DisplayMember = "categoryName";
            cmbCategoryId.ValueMember = "categoryId";
            sqlcon.Close();
        }

        private void LoadRestaurantCombo(object sender, EventArgs e)
        {
            sqlcon.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter("select * from restaurantInfo", sqlcon);
            DataSet ds = new DataSet();
            sqlda.Fill(ds);
            DataRow newRow = ds.Tables[0].NewRow();
            newRow[0] = "-1";
            newRow[1] = "---Select restaurant---";
            ds.Tables[0].Rows.InsertAt(newRow, 0);
            cmbId.DataSource = ds.Tables[0];
            cmbId.DisplayMember = "restaurantName";
            cmbId.ValueMember = "Id";
            sqlcon.Close();
        }

        private void LoadGrid(object sender, EventArgs e)
        {
            sqlcon.Open();
            SqlDataAdapter sqlda = new SqlDataAdapter(@"select itemId ,itemName,restaurantName,categoryName,itemImage,price from menuItem m join restaurantInfo c on m.Id=c.Id join foodCategory f on m.categoryId=f.categoryId", sqlcon);
            DataTable dt = new DataTable();
            sqlda.Fill(dt);
            dataGridView2.DataSource = dt;
            sqlcon.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clearData(sender,e);
        }

        private void clearData(object sender, EventArgs e)
        {
            txtId.Clear();
            txtItemName.Clear();
            cmbId.SelectedIndex = 0;
            cmbCategoryId.SelectedIndex = 0;
            txtPicture.Clear();
            pictureBox1.Image = null;
            txtMrp.Clear();
            if (dataGridView1.DataSource == null)
            {
                dataGridView1.Rows.Clear();

            }
            else
            {
                dataGridView1.DataSource = (dataGridView1.DataSource as DataTable).Clone();

            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Image img = Image.FromFile(openFileDialog1.FileName);
                this.pictureBox1.Image = img;
                txtPicture.Text = openFileDialog1.FileName;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPicture.Text) || !File.Exists(txtPicture.Text))
                {
                    MessageBox.Show("Please select a valid image file.", "Error");
                    return;
                }
                Image img = Image.FromFile(txtPicture.Text);
                MemoryStream ms = new MemoryStream();
                img.Save(ms, ImageFormat.Bmp);
                if (sqlcon == null)
                {
                    sqlcon = new SqlConnection("YOUR_CONNECTION_STRING_HERE");
                }

                sqlcon.Open();
                tran = sqlcon.BeginTransaction();

                using (SqlCommand sqlcmd = new SqlCommand("INSERT INTO menuItem(itemId,itemName,Id,categoryId,itemImage,Price) VALUES (@i,@n,@ci,@fi,@p,@m)", sqlcon, tran))
                {
                    sqlcmd.Parameters.AddWithValue("@i", txtId.Text);
                    sqlcmd.Parameters.AddWithValue("@n", txtItemName.Text);
                    sqlcmd.Parameters.AddWithValue("@ci", cmbId.SelectedValue ?? DBNull.Value);
                    sqlcmd.Parameters.AddWithValue("@fi", cmbCategoryId.SelectedValue ?? DBNull.Value);
                    sqlcmd.Parameters.Add(new SqlParameter("@p", SqlDbType.VarBinary) { Value = ms.ToArray() });
                    sqlcmd.Parameters.AddWithValue("@m", txtMrp.Text);
                    sqlcmd.ExecuteNonQuery();
                }

                foreach (DataGridViewRow dgvRow in dataGridView1.Rows)
                {
                    if (dgvRow.IsNewRow) continue;

                    var supplierName = dgvRow.Cells["dgvtxtSupplierName"].Value;
                    var position = dgvRow.Cells["dgvcmbPosition"].Value;

                    if (supplierName == null || position == null) continue;

                    using (SqlCommand sqlcmd1 = new SqlCommand("INSERT INTO foodSupplier(itemId,supplierName,PositionId) VALUES(@mi,@sn,@sa)", sqlcon, tran))
                    {
                        sqlcmd1.Parameters.AddWithValue("@mi", Convert.ToInt32(txtId.Text));
                        sqlcmd1.Parameters.AddWithValue("@sn", supplierName);
                        sqlcmd1.Parameters.AddWithValue("@sa", position);
                        sqlcmd1.ExecuteNonQuery();
                    }
                }
                tran.Commit();
                MessageBox.Show("Insert Successful", "Insert Alert");

                clearData(sender, e);
            }
            catch (Exception ex)
            {
                if (tran != null)
                {
                    try { tran.Rollback(); } catch { }
                }

                MessageBox.Show("Invalid Input\n" + ex.Message, "Error");
            }
            finally
            {
                if (sqlcon != null && sqlcon.State == ConnectionState.Open)
                {
                    sqlcon.Close();
                }
            }
            LoadGrid(sender, e);
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int id = Convert.ToInt32(dataGridView2.Rows[e.RowIndex].Cells[0].Value);
            sqlcon.Open();
            SqlDataAdapter sda = new SqlDataAdapter(@"select itemId,itemName,Id,categoryId,itemImage,Price from menuItem where itemId=" + id + "", sqlcon);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                txtId.Text = dt.Rows[0][0].ToString();
                txtItemName.Text = dt.Rows[0][1].ToString();
                cmbId.SelectedValue = dt.Rows[0][2].ToString();
                cmbCategoryId.SelectedValue = dt.Rows[0][3].ToString();
                MemoryStream ms = new MemoryStream((byte[])dt.Rows[0][4]);
                Image img = Image.FromStream(ms);
                pictureBox1.Image = img;
                txtMrp.Text = dt.Rows[0][5].ToString();
            }

            SqlDataAdapter sda1 = new SqlDataAdapter(@"select id,supplierName,PositionId from foodSupplier where itemId=" + id + "", sqlcon);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            dataGridView1.DataSource = dt1;

            sqlcon.Close();

        }

        private void loadGridData(int id)
        {
            sqlcon.Open();
            SqlDataAdapter sda = new SqlDataAdapter(@"select itemId,itemName,Id,categoryId,itemImage,Price from menuItem where itemId=" + id + "", sqlcon);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                txtId.Text = dt.Rows[0][0].ToString();
                txtItemName.Text = dt.Rows[0][1].ToString();
                cmbId.SelectedValue = dt.Rows[0][2].ToString();
                cmbCategoryId.SelectedValue = dt.Rows[0][3].ToString();
                MemoryStream ms = new MemoryStream((byte[])dt.Rows[0][4]);
                Image img = Image.FromStream(ms);
                pictureBox1.Image = img;
                txtMrp.Text = dt.Rows[0][5].ToString();
            }
            sqlcon.Close();

            sqlcon.Open();
            SqlDataAdapter sda1 = new SqlDataAdapter(@"select id,supplierName,PositionId from foodSupplier where itemId=" + id + "", sqlcon);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            dataGridView1.DataSource = dt1;

            sqlcon.Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                sqlcon.Open();
                tran = sqlcon.BeginTransaction();
                if (txtPicture.Text != "")
                {
                    Image img = Image.FromFile(txtPicture.Text);
                    MemoryStream ms = new MemoryStream();
                    img.Save(ms, ImageFormat.Bmp);
                    SqlCommand sqlcmd = new SqlCommand(@"update menuItem set itemName=@n,Id=@ci ,
            categoryId=@fi ,itemImage=@p,Price=@m where itemId=@i", sqlcon, tran);
                    sqlcmd.Parameters.AddWithValue("@i", txtId.Text);
                    sqlcmd.Parameters.AddWithValue("@n", txtItemName.Text);
                    sqlcmd.Parameters.AddWithValue("@ci", cmbId.SelectedValue);
                    sqlcmd.Parameters.AddWithValue("@fi", cmbCategoryId.SelectedValue);
                    sqlcmd.Parameters.Add(new SqlParameter("@p", SqlDbType.VarBinary) { Value = ms.ToArray() });
                    sqlcmd.Parameters.AddWithValue("@m", txtMrp.Text);
                    sqlcmd.ExecuteNonQuery();
                }
                else
                {
                    SqlCommand sqlcmd = new SqlCommand(@"update menuItem set itemName=@n,Id=@ci ,
            categoryId=@fi ,itemImage=@p,Price=@m where itemId=@i", sqlcon, tran);
                    sqlcmd.Parameters.AddWithValue("@i", txtId.Text);
                    sqlcmd.Parameters.AddWithValue("@n", txtItemName.Text);
                    sqlcmd.Parameters.AddWithValue("@ci", cmbId.SelectedValue);
                    sqlcmd.Parameters.AddWithValue("@fi", cmbCategoryId.SelectedValue);
                    sqlcmd.Parameters.AddWithValue("@m", txtMrp.Text);
                    sqlcmd.ExecuteNonQuery();
                }
                foreach (DataGridViewRow dgvRow in dataGridView1.Rows)
                {
                    if (dgvRow.IsNewRow) break;
                    else
                    {
                        if (dgvRow.Cells["dgvtxtId"].Value.ToString() != "")
                        {
                            SqlCommand sqlcmd1 = new SqlCommand(@"update foodSupplier set supplierName=@sn, PositionId=@sa where id=@id", sqlcon, tran);
                            sqlcmd1.Parameters.AddWithValue("@id", Convert.ToInt32(dgvRow.Cells["dgvtxtId"].Value));
                            sqlcmd1.Parameters.AddWithValue("@sn", dgvRow.Cells["dgvtxtSupplierName"].Value);
                            sqlcmd1.Parameters.AddWithValue("@sa", dgvRow.Cells["dgvcmbPosition"].Value);
                            sqlcmd1.ExecuteNonQuery();
                        }
                        else
                        {
                            SqlCommand sqlcmd1 = new SqlCommand(@"insert into foodSupplier(itemId,supplierName,PositionId) values(@mi,@sn,@sa)", sqlcon, tran);
                            sqlcmd1.Parameters.AddWithValue("@mi", Convert.ToInt32(txtId.Text));
                            sqlcmd1.Parameters.AddWithValue("@sn", dgvRow.Cells["dgvtxtSupplierName"].Value);
                            sqlcmd1.Parameters.AddWithValue("@sa", dgvRow.Cells["dgvcmbPosition"].Value);

                            sqlcmd1.ExecuteNonQuery();
                        }
                    }
                }
                tran.Commit();
                MessageBox.Show("Update SuccessFully!!", "Update Message");
                sqlcon.Close();
            }
            catch (Exception ex)
            {
                tran.Rollback();
                MessageBox.Show("Invalid Input!!\n" + ex.Message);
                sqlcon.Close();
            }
            LoadGrid(this, EventArgs.Empty);
            loadGridData(Convert.ToInt32(txtId.Text));
            dataGridView2.CurrentCell = dataGridView2.Rows[Convert.ToInt32(txtId.Text) - 1].Cells[0];

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                sqlcon.Open();

                tran = sqlcon.BeginTransaction();

                SqlCommand sqlcmd1 = new SqlCommand(@"delete from foodSupplier where itemId=" + Convert.ToInt32(txtId.Text) + " ", sqlcon, tran);
                sqlcmd1.ExecuteNonQuery();

                SqlCommand sqlcmd = new SqlCommand(@"delete from menuItem where itemId=" + txtId.Text + " ", sqlcon, tran);
                sqlcmd.ExecuteNonQuery();

                tran.Commit();

                MessageBox.Show("Delete Successfully !!", "Delete Message");
                clearData(sender, e);
                sqlcon.Close();
            }
            catch (Exception ex)
            {
                tran.Rollback();
                MessageBox.Show("Data Not Valid !!" + ex.Message);
                sqlcon.Close();
            }
            LoadGrid(sender, e);
        }
    }
}
