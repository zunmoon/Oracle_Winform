using DevExpress.XtraEditors;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        string str = "USER ID=EDU_USER; PASSWORD=EDU_PWD; DATA SOURCE=210.116.77.208:2521/DEV2; Connection Timeout=5; HA Events=false; LOAD BALANCING=false";
        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            OracleConnection conn = new OracleConnection(str);
            string sql = "SELECT * FROM A_OUT_M";
            var cmd = new OracleCommand(sql, conn);
            OracleDataAdapter adapt = new OracleDataAdapter(cmd);
            adapt.Fill(dt);
            gridControl1.DataSource = dt;
        }

    }
}
