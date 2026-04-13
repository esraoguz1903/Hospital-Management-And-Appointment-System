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
    public partial class FrmDoctorDetails : Form
    {
        public FrmDoctorDetails()
        {
            InitializeComponent();
        }
        DBSqlConnection dBSqlConnection = new DBSqlConnection();
        public string nationalId, fullName;

        private void BtnEditInformation_Click(object sender, EventArgs e)
        {
            
            SqlCommand command = new SqlCommand("select DoctorId from Tbl_Doctors where DoctorNationalId = @p1",dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", nationalId);
            SqlDataReader dr = command.ExecuteReader();
            if (dr.Read())
            {
                FrmEditDoctorInformation editDoctorInformation = new FrmEditDoctorInformation(Convert.ToInt16(dr["DoctorId"]));
                editDoctorInformation.nationalId = LblNationalId.Text;
                editDoctorInformation.Show();
            }
            
        }

        private void BtnAnnouncements_Click(object sender, EventArgs e)
        {
            FrmAnnouncements frmAnnouncements = new FrmAnnouncements();
            frmAnnouncements.Show();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int selectedRow = dataGridView1.SelectedCells[0].RowIndex;
            RchAppointmentDetail.Text = dataGridView1.Rows[selectedRow].Cells[7].Value.ToString();
        }

        private void FrmDoctorDetails_Load(object sender, EventArgs e)
        {
            LblNationalId.Text = nationalId;
            LblFullName.Text = fullName;

            //Randevu Çekme
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("select * from Tbl_Appointments where AppointmentDoctor = @p1",dBSqlConnection.connection());
            da.SelectCommand.Parameters.AddWithValue("@p1", LblFullName.Text);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}
