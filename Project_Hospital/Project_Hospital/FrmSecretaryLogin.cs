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
    public partial class FrmSecretaryLogin : Form
    {
        public FrmSecretaryLogin()
        {
            InitializeComponent();
        }
        DBSqlConnection dBSqlConnection = new DBSqlConnection(); 
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("select * from Tbl_Secretaries where  SecretaryNationalId = @p1 and SecretaryPassword = @p2", dBSqlConnection.connection());
            command.Parameters.AddWithValue("@p1", MskNationalId.Text);
            command.Parameters.AddWithValue("@p2", TxtPassword.Text);

            SqlDataReader dr = command.ExecuteReader();
            if (dr.Read())
            {
                FrmSecretaryDetails secretaryDetails = new FrmSecretaryDetails();
                secretaryDetails.nationalId = MskNationalId.Text;
               
                secretaryDetails.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(" National ID or password is incorrect");
            }
        }
    }
}
