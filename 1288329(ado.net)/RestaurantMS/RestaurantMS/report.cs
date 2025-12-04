using CrystalDecisions.CrystalReports.Engine;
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
    public partial class report : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-GRAC75K;Initial Catalog=RestaurantDB;Integrated Security=True");
        public report()
        {
            InitializeComponent();
            FillCombo();
            comboBox1.SelectedValueChanged += reportMeth;
        }
        private void FillCombo()
        {
            conn.Open();
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM foodCategory", conn);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet);
            comboBox1.DataSource = dataSet.Tables[0];
            comboBox1.DisplayMember = "categoryName";
            comboBox1.ValueMember = "categoryId";
            conn.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //conn.Open();
            //SqlDataAdapter adapter = new SqlDataAdapter("SELECT itemName, itemImage, Price FROM menuItem WHERE categoryId=@id", conn);
            //adapter.SelectCommand.Parameters.AddWithValue("@id", comboBox1.SelectedValue is DataRowView rv ? rv["categoryId"] : 0);
            //DataSet dataSet = new DataSet();
            //adapter.Fill(dataSet, "menuItem");

            //ReportDocument report = new ReportDocument();
            //report.Load(@"C:\Users\USSL\Desktop\1288329(ado.net)-20250818T091113Z-1-001\1288329(ado.net)\RestaurantMS\RestaurantMS\sortItemByCat.rpt");
            //report.SetDataSource(dataSet);
            //crystalReportViewer1.ReportSource = report;
            //conn.Close();
        }
        private void reportMeth(object sender, EventArgs e)
        {
            conn.Open();
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT itemName, itemImage, Price FROM menuItem WHERE categoryId=@id", conn);
            adapter.SelectCommand.Parameters.AddWithValue("@id", comboBox1.SelectedValue is DataRowView rv ? rv["categoryId"] : 0);
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "menuItem");

            ReportDocument report = new ReportDocument();
            report.Load(@"C:\Users\USSL\Desktop\1288329(ado.net)-20250818T091113Z-1-001\1288329(ado.net)\RestaurantMS\RestaurantMS\sortItemByCat.rpt");
            report.SetDataSource(dataSet);
            crystalReportViewer1.ReportSource = report;
            conn.Close();
        }
    }
}
