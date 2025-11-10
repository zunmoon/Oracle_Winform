using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void SingleButton_Click(object sender, EventArgs e)
        {
            string userId = id.Text;
            string userPassword = password.Text;

            if (userId.Equals("admin") && userPassword.Equals("qwe123"))
            {
                MessageBox.Show("로그인에 성공했습니다.");
            }
            else
            {
                MessageBox.Show("로그인에 실패했습니다.");
            }
        }
    }
}
