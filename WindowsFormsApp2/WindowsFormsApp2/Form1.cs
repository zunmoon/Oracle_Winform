using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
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

            string sql = "SELECT OUTBOUND_DATE, OUTBOUND_BATCH, SUM(ORDER_QTY) AS ORDER_QTY, ROW_NUMBER() OVER(PARTITION BY OUTBOUND_DATE ORDER BY OUTBOUND_BATCH) AS DAY_RNK, SUM(SUM(ORDER_QTY)) OVER(PARTITION BY OUTBOUND_DATE ORDER BY OUTBOUND_BATCH) AS DAY_BATCH_SUM, SUM(SUM(ORDER_QTY)) OVER(PARTITION BY OUTBOUND_DATE) AS DAY_PART_SUM, SUM(SUM(ORDER_QTY)) OVER(ORDER BY OUTBOUND_DATE) AS DAY_ORDER_SUM, SUM(SUM(ORDER_QTY)) OVER() AS TOT_SUM, COUNT(1) OVER(PARTITION BY OUTBOUND_DATE) AS DAY_CNT, COUNT(1) OVER() AS TOT_CNT FROM LO_OUT_M M1 JOIN LO_OUT_D M2 ON M2.INVOICE_NO = M1.INVOICE_NO " +
                          "WHERE M1.OUTBOUND_DATE BETWEEN '2019-09-03' AND '2019-09-10'" +
                            "AND M1.OUT_TYPE_DIV = 'M11'" +
                          "GROUP BY M1.OUTBOUND_DATE, M1.OUTBOUND_BATCH";

            var cmd = new OracleCommand(sql, conn);

            OracleDataAdapter adapt = new OracleDataAdapter(cmd);

            adapt.Fill(dt);

            gridControl1.DataSource = dt;
        }
        
        


    }
}
