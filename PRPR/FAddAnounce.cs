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
    public partial class FAddAnounce : Form
    {
        CGiangVienDao gvdao = new CGiangVienDao();
        string ms;
        public FAddAnounce(string ms)
        {
            InitializeComponent();
            this.ms = ms;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            CThongBao tb = new CThongBao(textBox1.Text, textBox3.Text, ms, comboBox1.SelectedValue.ToString(), null, null);
            gvdao.ThemThongBao(tb);
        }

        private void FAddAnounce_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'pR2DataSet.ThongTinSinhVien' table. You can move, or remove it, as needed.
            this.thongTinSinhVienTableAdapter.Fill(this.pR2DataSet.ThongTinSinhVien);

        }
    }
}
