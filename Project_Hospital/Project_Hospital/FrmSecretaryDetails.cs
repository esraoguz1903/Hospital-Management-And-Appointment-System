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
using System.Data.Common;

namespace Project_Hospital
{
    public partial class FrmSecretaryDetails : Form
    {
        public FrmSecretaryDetails()
        {
            InitializeComponent();
        }
        DBSqlConnection dBSqlConnection = new DBSqlConnection();
        public string nationalId, fullName;

        private void BtnSave_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("insert into Tbl_Appointments (AppointmentDate, AppointmentTime, AppointmentSpecialty, AppointmentDoctor, AppointmentStatus) values (@p1, @p2, @p3, @p4, @p5)",dBSqlConnection.connection());
            
            command.Parameters.AddWithValue("@p1", MskDate.Text);
            command.Parameters.AddWithValue("@p2", MskTime.Text);
            command.Parameters.AddWithValue("@p3", CmbSpecialty.Text);
            command.Parameters.AddWithValue("@p4", CmbDoctor.Text);
            command.Parameters.AddWithValue("@p5", ChkState.Checked);
            

            command.ExecuteNonQuery();
            dBSqlConnection.connection().Close();
            MessageBox.Show("Your appointment has been successfully scheduled.");

        }

        private void CmbSpecialty_SelectedIndexChanged(object sender, EventArgs e)
        {
            CmbDoctor.Items.Clear();
            SqlCommand command = new SqlCommand("select (DoctorFirstName + ' ' + DoctorLastName) as FullName from Tbl_Doctors where DoctorSpecialty = @p1", dBSqlConnection.connection());
            
            command.Parameters.AddWithValue("@p1", CmbSpecialty.Text);
            SqlDataReader dr = command.ExecuteReader();
            
            while (dr.Read())
            {
                CmbDoctor.Items.Add(dr[0]);
            }
            dBSqlConnection.connection().Close();
        }

        private void BtnCreateAnnouncement_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("insert into Tbl_Announcements (AnnouncementName) values (@p1)", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", RchAnnouncement.Text);
            command.ExecuteNonQuery();
            dBSqlConnection.connection().Close();
            MessageBox.Show("Your announcement has been successfully scheduled");
        }

        private void btnDoctorPanel_Click(object sender, EventArgs e)
        {
            FrmDoctorPanel doctorPanel = new FrmDoctorPanel();
            doctorPanel.Show();
            
        }

        private void BtnSpecialtyPanel_Click(object sender, EventArgs e)
        {
            FrmSpecialtyPanel specialtyPanel = new FrmSpecialtyPanel();
            specialtyPanel.Show();
        }

        private void btnAppointmentList_Click(object sender, EventArgs e)
        {
            FrmAppointmentList appointmentList = new FrmAppointmentList();
            appointmentList.Show();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmAnnouncements announcements = new FrmAnnouncements();
            announcements.Show();
        }

        private void FrmSecretaryDetails_Load(object sender, EventArgs e)
        {
            LblNationalId.Text = nationalId;

            //Ad Soyad Çekme

            SqlCommand command = new SqlCommand("select SecretaryFullName from Tbl_Secretaries where SecretaryNationalId = @p1",dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", LblNationalId.Text);
            SqlDataReader dr = command.ExecuteReader();
            if (dr.Read())
            {
                LblFullName.Text = dr[0].ToString();
            }
            dBSqlConnection.connection().Close();

            //Branşları Datagrid'e Çekme

            DataTable dt = new DataTable(); 
            SqlDataAdapter da = new SqlDataAdapter("select * from Tbl_Specialties", dBSqlConnection.connection());
            da.Fill(dt);
            dataGridView1.DataSource = dt;


            //Doktorları Datagrid'e Çekme
            DataTable dt2 = new DataTable();
            SqlDataAdapter da2 = new SqlDataAdapter("select (DoctorFirstName + ' ' + DoctorLastName) as DoctorFullName, DoctorSpecialty from Tbl_Doctors", dBSqlConnection.connection());
            da2.Fill(dt2);
            dataGridView2.DataSource = dt2;

            //Forma branşları getirme
            SqlCommand command2 = new SqlCommand("select SpecialtyName from Tbl_Specialties", dBSqlConnection.connection());
            SqlDataReader dr2 = command2.ExecuteReader();
            while (dr2.Read())
            {
                CmbSpecialty.Items.Add(dr2[0].ToString());  
            }
            dBSqlConnection.connection().Close();

        }
    }
}
