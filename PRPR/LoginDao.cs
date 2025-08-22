using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PRPR
{
    internal class LoginDao
    {
        DBConnection db = new DBConnection();
        public LoginDao() {}

        //Kiểm tra
        public DataTable KiemTra1(string ms)
        {
            DataTable dataTable = null;
            string sqlStr = string.Format("SELECT COUNT(*) AS Count FROM DangNhap WHERE ms = '{0}'", ms);
            dataTable = db.Excute(sqlStr);
            return dataTable;
        }

        //Lấy mật khẩu
        public DataTable MatKhau(string ms)
        {
            DataTable dataTable = null;
            string sqlStr = string.Format("SELECT matkhau, quyen FROM DangNhap WHERE ms = '{0}'", ms);
            dataTable = db.Excute(sqlStr);
            return dataTable;
        }

        //Cập nhật mật khẩu
        public void CapNhatMK(string mkmoi, string ms)
        {
            try
            {
                string sqlStr = string.Format("UPDATE DangNhap SET matkhau = '{0}' WHERE ms = '{1}'", mkmoi, ms);
                db.ExcuteNonQuery(sqlStr);
                MessageBox.Show("Cập nhật thành công.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cập nhật thất bại: " + ex.Message);
            }
        }
    }
}
