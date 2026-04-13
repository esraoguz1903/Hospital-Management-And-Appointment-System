using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Project_Hospital
{
    public partial class FrmSpecialtyPanel : Form
    {
        public FrmSpecialtyPanel()
        {
            InitializeComponent();
        }

        DBSqlConnection dBSqlConnection = new DBSqlConnection();
        private void FrmSpecialtyPanel_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("select * from Tbl_Specialties", dBSqlConnection.connection());
            da.Fill(dt);
            dataGridView1.DataSource = dt;

        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("insert into Tbl_Specialties (SpecialtyName) values (@p1)", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", TxtSpecialtyName.Text);
            command.ExecuteNonQuery();
            dBSqlConnection.connection().Close();

            MessageBox.Show("The specialty has been successfully added. ");
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("delete from Tbl_Specialties where SpecialtyId = @p1", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", TxtSpecialtyId.Text);
            command.ExecuteNonQuery();
            dBSqlConnection.connection().Close();
            MessageBox.Show("The specialty has been successfully deleted.");
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int selectedRow = dataGridView1.SelectedCells[0].RowIndex;
            TxtSpecialtyId.Text = dataGridView1.Rows[selectedRow].Cells[0].Value.ToString();
            TxtSpecialtyName.Text = dataGridView1.Rows[selectedRow].Cells[1].Value.ToString();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("update Tbl_Specialties set SpecialtyName = @p1 where SpecialtyId = @p2", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", TxtSpecialtyName.Text);
            command.Parameters.AddWithValue("@p2", TxtSpecialtyId.Text);
            command.ExecuteNonQuery();
            dBSqlConnection.connection().Close();
            MessageBox.Show("The specialty has been successfully updated.");
        }
    }
}
