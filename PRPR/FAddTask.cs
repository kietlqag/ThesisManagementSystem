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

namespace PRPR
{
    public partial class FAddTask : Form
    {
        CGiangVienDao gvdao = new CGiangVienDao();
        string ms;
        string madetai;
        public FAddTask(string ms, string madetai)
        {
            InitializeComponent();
            this.ms = ms;
            this.madetai = madetai; 
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            CNhiemVu nv = new CNhiemVu(textBox1.Text, textBox3.Text, ms, comboBox1.SelectedValue.ToString(), dateTimePicker1.Value.ToString(), "Chưa hoàn thành", madetai);
            gvdao.ThemNhiemVu(nv);
        }

        private void FAddTask_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'pR2DataSet.ThongTinSinhVien' table. You can move, or remove it, as needed.
            this.thongTinSinhVienTableAdapter.Fill(this.pR2DataSet.ThongTinSinhVien);
        }
    }
}
