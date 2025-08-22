using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace PRPR
{
    public partial class FLogin : Form
    {
        LoginDao logindao = new LoginDao();
        public FLogin()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked || radioButton2.Checked)
            {
                DataTable dataTable = logindao.KiemTra1(textBox1.Text);

                if (dataTable.Rows.Count > 0)
                {
                    int count = Convert.ToInt32(dataTable.Rows[0]["Count"]);
                    if (count > 0)
                    {
                        DataTable dataTable1 = logindao.MatKhau(textBox1.Text);
                        if (dataTable1.Rows.Count > 0)
                        {
                            string password = dataTable1.Rows[0]["matkhau"].ToString();
                            string quyen = dataTable1.Rows[0]["quyen"].ToString();
                            if (password == textBox2.Text)
                            {
                                // Kiểm tra quyền truy cập của người dùng
                                if (quyen == "Sinh viên")
                                {
                                    if (radioButton1.Checked)
                                    {
                                        FSinhVien fSinhVien = new FSinhVien(textBox1.Text);
                                        this.Hide();
                                        fSinhVien.Show();
                                    }
                                    else if (radioButton2.Checked)
                                    {
                                        MessageBox.Show("Bạn không có quyền truy cập vào giao diện giáo viên.");
                                    }
                                }
                                else if (quyen == "Giảng viên")
                                {
                                    if (radioButton1.Checked)
                                    {
                                        MessageBox.Show("Bạn không có quyền truy cập vào giao diện sinh viên.");
                                    }
                                    else if (radioButton2.Checked)
                                    {
                                        FGiangVien fGiangVien = new FGiangVien(textBox1.Text);
                                        this.Hide();
                                        fGiangVien.Show();
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show("Mật khẩu không đúng.");
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Tên đăng nhập không tồn tại.");
                    }
                }
            }

        }


        private void label3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn thoát không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DataTable dataTable = logindao.KiemTra1(textBox1.Text);
            if (dataTable.Rows.Count > 0)
            {
                int count = Convert.ToInt32(dataTable.Rows[0]["Count"]);
                if (count > 0)
                {
                    if (!string.IsNullOrEmpty(textBox1.Text))
                    {
                        this.Hide();
                        FGetMail fGetMail = new FGetMail(textBox1.Text);
                        fGetMail.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Vui lòng nhập tên đăng nhập.");
                    }
                }
                else
                {
                    MessageBox.Show("Tài khoản không tồn tại.");
                }
            }

        }
    }
}