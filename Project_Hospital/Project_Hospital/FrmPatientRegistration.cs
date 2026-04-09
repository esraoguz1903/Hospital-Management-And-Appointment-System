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
    public partial class FrmPatientRegistration : Form
    {
        public FrmPatientRegistration()
        {
            InitializeComponent();
        }

        DBSqlConnection dBSqlConnection = new DBSqlConnection();
        private void BtnSignUp_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("insert into Tbl_Patients (PatientFirstName, PatientLastName, PatientNationalId, PatientPhone, PatientPassword, PatientGender) values (@p1, @p2, @p3, @p4, @p5, @p6)", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", TxtName.Text);
            command.Parameters.AddWithValue("p2", TxtSurname.Text);
            command.Parameters.AddWithValue("@p3", MskNationalId.Text);
            command.Parameters.AddWithValue("@p4", MskPhone.Text);
            command.Parameters.AddWithValue("@p5", TxtPassword.Text);
            command.Parameters.AddWithValue("@p6", CmbGender.Text);
            command.ExecuteNonQuery();
            dBSqlConnection.connection().Close();
            MessageBox.Show("Your registration was successful. Your password: " + TxtPassword.Text, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
             
        }
    }
}
