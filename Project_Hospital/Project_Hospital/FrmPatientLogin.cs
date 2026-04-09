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
using Microsoft.SqlServer.Server;

namespace Project_Hospital
{
    public partial class FrmPatientLogin : Form
    {
        public FrmPatientLogin()
        {
            InitializeComponent();
        }

        private void LnkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmPatientRegistration patientRegistration = new FrmPatientRegistration();
            patientRegistration.Show();
            this.Hide();
        }


        DBSqlConnection dBSqlConnection = new DBSqlConnection();
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Select * from Tbl_Patients where PatientNationalId = @p1 and PatientPassword = @p2", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", MskNationalId.Text);
            command.Parameters.AddWithValue("@p2", TxtPassword.Text);
                SqlDataReader dr = command.ExecuteReader();
            
            
            if(dr.Read())
            {
                FrmPatientDetails patientDetails = new FrmPatientDetails();
                patientDetails.nationalId = MskNationalId.Text;
                patientDetails.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("National Id or Password is incorrect.");
            }
            dBSqlConnection.connection().Close();

        }
    }
}
