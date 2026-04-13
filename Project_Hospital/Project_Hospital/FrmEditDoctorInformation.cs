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
    public partial class FrmEditDoctorInformation : Form
    {
        int _doctorId;
        
        public FrmEditDoctorInformation(int doctorId)
        {
            InitializeComponent();
            this._doctorId = doctorId;
        }
        DBSqlConnection dBSqlConnection = new DBSqlConnection();

        public string nationalId;
        private void FrmEditDoctorInformation_Load(object sender, EventArgs e)
        {
             MskNationalId.Text = nationalId;
            //Tc'ye göre EditDoctorInformation formuna diğer bilgileri getirme.
            SqlCommand command = new SqlCommand("select * from Tbl_Doctors where DoctorNationalId = @p1", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", MskNationalId.Text);
            SqlDataReader dr = command.ExecuteReader();
            if (dr.Read())
            {
                TxtName.Text = dr[1].ToString();
                TxtSurname.Text = dr[2].ToString();
                CmbSpecialty.Text = dr[4].ToString();
                TxtPassword.Text = dr[5].ToString();
            }
            dBSqlConnection.connection().Close();
        }

        private void BtnInfoUpdate_Click(object sender, EventArgs e)
        {

            SqlCommand command = new SqlCommand("update Tbl_Doctors set DoctorFirstName = @p1, DoctorLastName = @p2, DoctorSpecialty = @p3, DoctorNationalId = @p4, DoctorPassword = @p5 where DoctorId = @p6 ", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", TxtName.Text);
            command.Parameters.AddWithValue("@p2", TxtSurname.Text);
            command.Parameters.AddWithValue("@p3", CmbSpecialty.Text);
            command.Parameters.AddWithValue("@p4", MskNationalId.Text);
            command.Parameters.AddWithValue("@p5", TxtPassword.Text);
            command.Parameters.AddWithValue("@p6", _doctorId);

            command.ExecuteNonQuery();
            dBSqlConnection.connection().Close();

            MessageBox.Show("The doctor's information has been successfully updated");
        }
    }
}
