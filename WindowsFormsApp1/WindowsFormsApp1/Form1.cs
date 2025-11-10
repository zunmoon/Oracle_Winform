using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;
using DevExpress.XtraGrid.Views.Grid;

namespace WindowsFormsApp1
{
    public partial class Form1 : DevExpress.XtraEditors.XtraForm
    {   
        //DB서버 연결에 필요한 user_id, pw, ip, port, service name  
        string sql = "USER ID=EDU_USER; PASSWORD=EDU_PWD; DATA SOURCE=210.116.77.208:2521/DEV2; Connection Timeout=5; HA Events=false; LOAD BALANCING = false";
        public Form1()
        {
            InitializeComponent();

            //폼 Load 이벤트 핸들러 += 는 이벤트 핸들러 연산자
            this.Load += Form1_Load;
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            //DataTable 정의
            DataTable ds = new DataTable();

            //sql 정보에 해당하는 오라클서버에 접속
            OracleConnection conn = new OracleConnection(sql); 

            //추출할 오라클서버 내 테이블 결정
            string sqltxt = "SELECT * FROM CS_CODE"; 

            //OracleCommand 클래스로 연결된 오라클서버에서 sqltxt의 데이터를 가져오도록 명령 
            var cmd = new OracleCommand(sqltxt, conn);

            //adapt를 매개 변수 cmd로 초기화
            OracleDataAdapter adapt = new OracleDataAdapter(cmd);

            // Fill 메서드로 adapt에 ds의 행을 추가함
            adapt.Fill(ds);

            //gridControl1의 데이터 소스를 ds로 바인딩(gridControl1과 표시할 데이터 연결)
            gridControl1.DataSource = ds;
        }
    }
}