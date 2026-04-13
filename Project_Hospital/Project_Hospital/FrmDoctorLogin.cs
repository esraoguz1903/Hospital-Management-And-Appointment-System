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
    public partial class FrmDoctorLogin : Form
    {
        public FrmDoctorLogin()
        {
            InitializeComponent();
        }
        DBSqlConnection dBSqlConnection = new DBSqlConnection();
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("select * from Tbl_Doctors where DoctorNationalId = @p1 and DoctorPassword = @p2", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", MskNationalId.Text);
            command.Parameters.AddWithValue("@p2", TxtPassword.Text);
            SqlDataReader dr = command.ExecuteReader();
            if (dr.Read())
            {
                FrmDoctorDetails doctorDetails = new FrmDoctorDetails();
                doctorDetails.nationalId = MskNationalId.Text;
                doctorDetails.fullName = dr[1] + " " + dr[2];
                doctorDetails.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("National Id or Password is incorrect");
            }
            dBSqlConnection.connection().Close();


        }
    }
}
