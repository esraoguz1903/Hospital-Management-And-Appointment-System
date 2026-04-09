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

namespace Project_Hospital
{
    public partial class FrmEditPatientInformation : Form
    {
        DBSqlConnection dBSqlConnection = new DBSqlConnection();
        public FrmEditPatientInformation()
        {
            InitializeComponent();
        }

        public string nationalId;
        private void FrmEditPatientInformation_Load(object sender, EventArgs e)
        {
            MskNationalId.Text = nationalId;
            SqlCommand command = new SqlCommand("select * From Tbl_Patients where PatientNationalId = @p1", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", MskNationalId.Text);
            SqlDataReader dr = command.ExecuteReader();
            while (dr.Read())
            {
                TxtName.Text = dr[1].ToString(); //0. indexte id var ama biz bu formda id çekmiyoruz o yüzden 1. indexten başlattık.
                TxtSurname.Text = dr[2].ToString();
                MskPhone.Text = dr[4].ToString();
                TxtPassword.Text = dr[5].ToString();
                CmbGender.Text = dr[6].ToString();
            } 
            dBSqlConnection.connection().Close();
        }

        private void BtnInfoUpdate_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("update Tbl_Patients set PatientFirstName = @p1, PatientLastName = @p2, PatientPhone = @p3, PatientPassword = @p4, PatientGender = @p5 where PatientNationalId = @p6", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", TxtName.Text);
            command.Parameters.AddWithValue("@p2", TxtSurname.Text);
            command.Parameters.AddWithValue("@p3", MskPhone.Text);
            command.Parameters.AddWithValue("@p4", TxtPassword.Text);
            command.Parameters.AddWithValue("@p5", CmbGender.Text);
            command.Parameters.AddWithValue("@p6", MskNationalId.Text);

            command.ExecuteNonQuery();
            dBSqlConnection.connection().Close();

            MessageBox.Show("Your information has been successfully updated.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
