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
    public partial class FrmPatientDetails : Form
    {
        public FrmPatientDetails()
        {
            InitializeComponent();
        }
        DBSqlConnection dBSqlConnection = new DBSqlConnection();

        public string nationalId;
        private void FrmPatientDetails_Load(object sender, EventArgs e)
        {
            LblNationalId.Text = nationalId;

            //Ad Soyad Çekme 
            SqlCommand command = new SqlCommand("select PatientFirstName, PatientLastName from Tbl_Patients where PatientNationalId = @p1", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", LblNationalId.Text);
            SqlDataReader dr = command.ExecuteReader();
            while (dr.Read())
            {
                LblFullName.Text = dr[0] +" "+ dr[1];
            }
            dBSqlConnection.connection().Close();


            //Randevu Geçmişi Listeleme

            DataTable dt = new DataTable(); //RAM üzerinde geçici bir tablo (bellek alanı) oluşturur.
            SqlDataAdapter da = new SqlDataAdapter("Select * from Tbl_Appointments where PatientNationalId = " + nationalId, dBSqlConnection.connection());
            //Veritabanı ile C# arasında bir köprü kurar. Sorguyu hafızasına alır.
            da.Fill(dt);  //Bağlantıyı otomatik açar, verileri çeker, tabloyu doldurur ve bağlantıyı kapatır.
            dataGridView1.DataSource = dt;  //DataTable içindeki verileri ızgara (Grid) görünümünde kullanıcıya sunar.

            //


            //Branşları Çekme
            SqlCommand command2 = new SqlCommand("Select SpecialtyName from Tbl_Specialties", dBSqlConnection.connection());
            SqlDataReader dr2 = command2.ExecuteReader();
            while (dr2.Read())
            {
                CmbSpecialty.Items.Add(dr2[0]);
            }

            dBSqlConnection.connection().Close();

            
        }

        private void CmbSpecialty_SelectedIndexChanged(object sender, EventArgs e)
        {
            CmbDoktor.Items.Clear();
            //Doktorları Çekme
            SqlCommand command3 = new SqlCommand("select DoctorFirstName, DoctorLastName from Tbl_Doctors where DoctorSpecialty = @p1", dBSqlConnection.connection());
            command3.Parameters.AddWithValue("@p1", CmbSpecialty.Text);
            SqlDataReader dr3 = command3.ExecuteReader();
            while (dr3.Read())
            {
                CmbDoktor.Items.Add(dr3[0] + " " + dr3[1]);
            }
            dBSqlConnection.connection().Close();
        }

        private void CmbDoktor_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("select * from Tbl_Appointments where AppointmentSpecialty = @p1 and AppointmentDoctor = @p2 and AppointmentStatus = 0",dBSqlConnection.connection());
            da.SelectCommand.Parameters.AddWithValue("@p1", CmbSpecialty.Text);  //SqlDataAdapter nesnesinin doğrudan Parameters listesi olmadığı için parametreleri doğrudan comboboxlar ile eşleştiremeyiz
            //Bu yüzden de SelectCommand kullanıyoruz yazdığımız sorgudaki select kelimesini da nesnesi hemen SelectCommand a teslim ediyor ve onun içindeki Parameters listesi ile işlemn yapıyoruz. 
            da.SelectCommand.Parameters.AddWithValue("@p2", CmbDoktor.Text); 
            da.Fill(dt);
            dataGridView2.DataSource = dt;
        }

        private void LnkEditInformation_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmEditPatientInformation editPatientInformation = new FrmEditPatientInformation();
            editPatientInformation.nationalId = LblNationalId.Text;
            editPatientInformation.Show();
            
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int selectRow = dataGridView2.SelectedCells[0].RowIndex;
                TxtId.Text = dataGridView2.Rows[selectRow].Cells[0].Value.ToString();

        }

        private void BtnTakeAnAppointment_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("update Tbl_Appointments set AppointmentStatus = 1, PatientNationalId = @p1, PatientComplaint = @p2 where AppointmentId = @p3 ", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", LblNationalId.Text);
            command.Parameters.AddWithValue("@p2", RtxtComplaint.Text); 
            command.Parameters.AddWithValue("@p3", TxtId.Text);
            command.ExecuteNonQuery();
            dBSqlConnection.connection().Close();
            MessageBox.Show("An appointment has been scheduled");
            

        }
    }
}
