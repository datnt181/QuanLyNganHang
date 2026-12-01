using System;
using System.Globalization;
using System.Windows.Forms;

namespace QuanLyNganHang.Forms
{
    /// <summary>Ham dinh dang dung chung cho phan code-behind cua cac form.</summary>
    internal static class Ui
    {
        public static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");

        public static string Date(DateTime d) { return d.ToString("dd/MM/yyyy"); }

        public static string Money(decimal amount)
        {
            return amount.ToString("N0", Vietnamese) + " đ";
        }

        public static void Error(Exception ex)
        {
            MessageBox.Show(ex.Message, "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        public static void Warn(string noiDung)
        {
            MessageBox.Show(noiDung, "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Info(string noiDung)
        {
            MessageBox.Show(noiDung, "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirm(string noiDung)
        {
            return MessageBox.Show(noiDung, "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
