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
using System.Data.SqlClient;


namespace Project_Hospital
{
    
    public partial class FrmDoctorPanel : Form
    {
        public FrmDoctorPanel()
        {
            InitializeComponent();
        }
        DBSqlConnection dBSqlConnection = new DBSqlConnection();
        private void FrmDoctorPanel_Load(object sender, EventArgs e)
        {
            //form yüklendiğinde datagrid e veriler çekilmiş olsun.
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("select * from Tbl_Doctors", dBSqlConnection.connection());
            da.Fill(dt);
            dataGridView3.DataSource = dt;


            //Branşları Çekme
            SqlCommand command = new SqlCommand("Select SpecialtyName from Tbl_Specialties", dBSqlConnection.connection());
            SqlDataReader dr = command.ExecuteReader();
            while (dr.Read())
            {
                cmbSpecialty.Items.Add(dr[0]);
            }

            dBSqlConnection.connection().Close();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("insert into Tbl_Doctors (DoctorFirstName, DoctorLastName, DoctorSpecialty, DoctorNationalId, DoctorPAssword) values (@p1, @p2, @p3, @p4, @p5)", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", TxtName.Text);
            command.Parameters.AddWithValue("@p2", TxtSurname.Text);
            command.Parameters.AddWithValue("@p3", cmbSpecialty.Text);
            command.Parameters.AddWithValue("@p4", MskNationalId.Text);
            command.Parameters.AddWithValue("@p5", TxtPassword.Text);

            command.ExecuteNonQuery();
            dBSqlConnection.connection().Close();

            MessageBox.Show("The doctor has been successfully added", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int selectedRow = dataGridView3.SelectedCells[0].RowIndex;

            TxtName.Text = dataGridView3.Rows[selectedRow].Cells[0].Value.ToString();
            TxtSurname.Text = dataGridView3.Rows[selectedRow].Cells[2].Value.ToString();
            cmbSpecialty.Text = dataGridView3.Rows[selectedRow].Cells[3].Value.ToString();
            MskNationalId.Text = dataGridView3.Rows[selectedRow].Cells[4].Value.ToString();
            TxtPassword.Text = dataGridView3.Rows[selectedRow].Cells[5].Value.ToString();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Delete from Tbl_Doctors where DoctorNationalId = @p1", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", MskNationalId.Text);
            command.ExecuteNonQuery();
            dBSqlConnection.connection().Close();

            MessageBox.Show("Record successfully deleted", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Update Tbl_Doctors set DoctorFirstName = @p1, DoctorLastName = @p2, DoctorSpecialty = @p3, DoctorPassword = @p5 where DoctorNationalId = @p4", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", TxtName.Text);
            command.Parameters.AddWithValue("@p2", TxtSurname.Text);
            command.Parameters.AddWithValue("@p3", cmbSpecialty.Text);
            command.Parameters.AddWithValue("@p4", MskNationalId.Text);
            command.Parameters.AddWithValue("@p5", TxtPassword.Text);
            command.ExecuteNonQuery();
            dBSqlConnection.connection().Close();

            MessageBox.Show("Record successfully updated", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


    }
}
