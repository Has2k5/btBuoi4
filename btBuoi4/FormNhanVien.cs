using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static btBuoi4.Form1;

namespace btBuoi4
{
    public partial class FormNhanVien : Form
    {
        public FormNhanVien()
        {
            InitializeComponent();
        }
        public bool IsEdit = false;                    
        public Employee CurrentEmployee = null;

        public delegate void SendData(Employee emp);
        public SendData Sender;

        private void FormNhanVien_Load(object sender, EventArgs e)
        {
            if (IsEdit && CurrentEmployee != null)
            {
                txtMSNV.Text = CurrentEmployee.MSNV;
                txtTenNV.Text = CurrentEmployee.TenNV;
                txtLuong.Text = CurrentEmployee.LuongCB.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee(
                txtMSNV.Text.Trim(),
                txtTenNV.Text.Trim(),
                long.Parse(txtLuong.Text.Trim())
            );

            Sender(emp);   
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
