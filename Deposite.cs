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

namespace ATMManagmentSystem
{
    public partial class Deposite : Form
    {
        public Deposite()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\bibek\OneDrive\Documents\ATMDB.mdf;Integrated Security=True;Connect Timeout=30");

        private void guna2Button1_Click(object sender, EventArgs e)
        {
             if(DepoAmtTb.Text == "" || Convert.ToInt32( DepoAmtTb.Text) <=0)
            {
                MessageBox.Show("Enter the amount to deposit");
            }
            else
            {
                string Acc = Login.AccNumber;
                try
                {
                    Con.Open();
                    string query = "update AccountTbl set Balance = "+DepoAmtTb.Text+" where AccNum ="+Acc+" ";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Success Deposit ");
                    Con.Close();
                }
                catch (Exception ex) 
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
