using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Oracle.ManagedDataAccess.Client;

namespace WindowsFormsTest
{
    public partial class Form1 : Form
    {
        string strConn = "USER ID=EDU_USER; PASSWORD=EDU_PWD; DATA SOURCE=210.116.77.208:2521/DEV2; Connection Timeout=5; HA Events=false; LOAD BALANCING=false";

        const int MAX_SLIDING_WIDTH = 150;
        const int MIN_SLIDING_WIDTH = 50;

        const int STEP_SLIDING = 10;

        int _posSliding = 150;
        public Form1()
        {
            InitializeComponent();

           // this.Load += Form1_Load;
            this.Click += button1_Click;
            this.Click += button3_Click;
        }

        //초기 상태 불러오기
        /* private void Form1_Load(object sender, EventArgs e)
         {
             DataTable dataTable = new DataTable();

             OracleConnection oraConn = new OracleConnection(strConn);

             string oraSelect = "SELECT * FROM Z_DAY17_1";

             var cmd = new OracleCommand(oraSelect, oraConn);

             OracleDataAdapter adapter = new OracleDataAdapter(cmd);

             adapter.Fill(dataTable);

             gridControl1.DataSource = dataTable;
         }*/


        // A_OUT_M ORDER_NM 변경하기
        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "";
            DataTable dataTable = new DataTable();

            OracleConnection oraConn = new OracleConnection(strConn);

            string oraUpdate = "UPDATE A_OUT_M SET ORDER_NM = '" + textBox2.Text + "' WHERE ORDER_NM = '" + textBox1.Text + "'";

            var cmd = new OracleCommand(oraUpdate, oraConn);

            OracleDataAdapter adapter = new OracleDataAdapter(cmd);

            adapter.Fill(dataTable);

            gridControl1.DataSource = dataTable;

        }

        // 새로고침
        private void button2_Click(object sender, EventArgs e)
        {
            DataTable dataTable = new DataTable();

            gridControl1.DataSource = null;
            gridView1.Columns.Clear();

            OracleConnection oraConn = new OracleConnection(strConn);

            string oraSelect = "SELECT * FROM Z_DAY17_1";

            var cmd = new OracleCommand(oraSelect, oraConn);

            OracleDataAdapter adapter = new OracleDataAdapter(cmd);

            adapter.Fill(dataTable);

            gridControl1.DataSource = dataTable;
        }

        //dateEdit1으로 설정한 날짜만 출력
        private void button3_Click(object sender, EventArgs e)
        {
            DataTable dataTable = new DataTable();

            OracleConnection oraConn = new OracleConnection(strConn);

            string oraSelect = "SELECT * FROM A_OUT_M WHERE OUTBOUND_DATE = '" + dateEdit1.Text + "'";

            var cmd = new OracleCommand(oraSelect, oraConn);

            OracleDataAdapter adapter = new OracleDataAdapter(cmd);

            adapter.Fill(dataTable);

            gridControl1.DataSource = dataTable;
        }

        //Form2 불러오기
        private void button4_Click(object sender, EventArgs e)
        {
            Form2 showForm2 = new Form2();
            showForm2.ShowDialog();
        }

        //comboBox1으로 원하는 테이블 결정 후 불러오기
        private void button5_Click(object sender, EventArgs e)
        {   
            try
            {
                DataTable dataTable = new DataTable();

                gridControl1.DataSource = null;
                gridView1.Columns.Clear();

                OracleConnection oraConn = new OracleConnection(strConn);

                string oraSelect = "SELECT * FROM " + comboBox1.Text;

                var cmd = new OracleCommand(oraSelect, oraConn);

                OracleDataAdapter adapter = new OracleDataAdapter(cmd);

                adapter.Fill(dataTable);

                gridControl1.DataSource = dataTable;
            }
            catch (Exception exception)
            {
                label1.Text = exception.ToString();
            }
        }

        //사이드 메뉴바
        private void checkBoxHide_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxHide.Checked)
            {
                button6.Text = "1";
                button7.Text = "2";
                button8.Text = "3";
                button9.Text = "4";
                button10.Text = "5";
                checkBoxHide.Text = ">";
            }
            else
            {
                button6.Text = "버튼1";
                button7.Text = "버튼2";
                button8.Text = "버튼3";
                button9.Text = "버튼4";
                button10.Text = "버튼5";
                checkBoxHide.Text = "<";
            }

            timerSliding.Start();
        }

        private void timerSliding_Tick(object sender, EventArgs e)
        {
            if (checkBoxHide.Checked == true)
            {
                _posSliding -= STEP_SLIDING;
                if (_posSliding <= MIN_SLIDING_WIDTH)
                {
                    timerSliding.Stop();
                }
            }
            else
            {
                _posSliding += STEP_SLIDING;
                if (_posSliding >= MAX_SLIDING_WIDTH)
                {
                    timerSliding.Stop();
                }
            }

            panelSideMenu.Width = _posSliding;
        }
    }
}
