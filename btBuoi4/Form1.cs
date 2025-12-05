using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace btBuoi4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public class Employee
        {
            public string MSNV { get; set; }
            public string TenNV { get; set; }
            public long LuongCB { get; set; }

            public Employee() { }

            public Employee(string id, string name, long salary)
            {
                MSNV = id;
                TenNV = name;
                LuongCB = salary;
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormNhanVien f = new FormNhanVien();
            f.IsEdit = false;

            
            f.Sender = new FormNhanVien.SendData(AddEmployee);

            f.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn nhân viên muốn sửa!");
                return;
            }

           
            ListViewItem item = listView1.SelectedItems[0];
            Employee emp = new Employee(
                item.SubItems[0].Text,
                item.SubItems[1].Text,
                long.Parse(item.SubItems[2].Text)
            );

            FormNhanVien f = new FormNhanVien();
            f.IsEdit = true;    
            f.CurrentEmployee = emp;
            f.Sender = new FormNhanVien.SendData(UpdateEmployee);

            f.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn nhân viên để xóa!");
                return;
            }

            listView1.Items.Remove(listView1.SelectedItems[0]);
        }

        private void AddEmployee(Employee emp)
        {
            ListViewItem item = new ListViewItem(emp.MSNV);
            item.SubItems.Add(emp.TenNV);
            item.SubItems.Add(emp.LuongCB.ToString());

            listView1.Items.Add(item);
        }

        private void UpdateEmployee(Employee emp)
        {
            ListViewItem item = listView1.SelectedItems[0];

            item.SubItems[0].Text = emp.MSNV;
            item.SubItems[1].Text = emp.TenNV;
            item.SubItems[2].Text = emp.LuongCB.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
