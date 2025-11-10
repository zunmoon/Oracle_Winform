using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraGrid;
using Oracle.ManagedDataAccess.Client;

namespace WindowsFormsTest
{
    public partial class Form2 : Form
    {
        string strConn = "USER ID=EDU_USER; PASSWORD=EDU_PWD; DATA SOURCE=210.116.77.208:2521/DEV2; Connection Timeout=5; HA Events=false; LOAD BALANCING=false";
        public Form2()
        {
            InitializeComponent();
            this.Click += button1_Click;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string date = textBox1.Text;
            int sumQty = int.Parse(textBox2.Text);
            int col1 = int.Parse(textBox3.Text);
            int col2 = int.Parse(textBox4.Text);
            double 가 = double.MaxValue
        
            try
            {
                
                DataTable dataTable = new DataTable();

                OracleConnection oraConn = new OracleConnection(strConn);

                string oraInsert = "INSERT INTO Z_DAY17_1 (OUTBOUND_DATE, SUM_QTY, UPDATE_COL1,UPDATE_COL2) VALUES( TO_DATE('" + date + "'), " + sumQty + ", " + col1 + ", " + col2 +  ")";

                var cmd = new OracleCommand(oraInsert, oraConn);

                OracleDataAdapter adapter = new OracleDataAdapter(cmd);

                adapter.Fill(dataTable);

            }
            catch (Exception ex)
            {
                label6.Text = ex.ToString();
            }
        }
    }
}
