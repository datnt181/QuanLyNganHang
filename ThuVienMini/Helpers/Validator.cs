using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace ThuVienMini.Helpers
{
    /// <summary>Chuan hoa va kiem tra rang buoc dung chung cho cac form.</summary>
    public static class Validator
    {
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

        /// <summary>Bo khoang trang thua, viet hoa chu cai dau moi tu.</summary>
        public static string ChuanHoaTen(string ten)
        {
            if (string.IsNullOrWhiteSpace(ten))
                return string.Empty;

            string[] tu = ten.Split(new[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < tu.Length; i++)
            {
                string t = tu[i].ToLower(Vi);
                tu[i] = char.ToUpper(t[0], Vi) + t.Substring(1);
            }

            return string.Join(" ", tu);
        }

        public static bool MaSachHopLe(string maSach)
        {
            return maSach != null && Regex.IsMatch(maSach, "^S[0-9]{3}$");
        }

        /// <summary>Dung 8 chu so (kiem tra bang char.IsDigit).</summary>
        public static bool MaTheHopLe(string maThe)
        {
            return maThe != null && maThe.Length == 8 && maThe.All(char.IsDigit);
        }

        public static bool UsernameHopLe(string username)
        {
            return username != null
                && username.Length >= 4 && username.Length <= 30
                && Regex.IsMatch(username, "^[A-Za-z0-9._]+$");
        }

        public static bool MatKhauHopLe(string matKhau)
        {
            return matKhau != null
                && matKhau.Length >= 6 && matKhau.Length <= 64
                && matKhau.IndexOf(';') < 0
                && matKhau.IndexOf('\n') < 0
                && matKhau.IndexOf('\r') < 0;
        }

        /// <summary>Mot ky tu @, co dau cham o phan ten mien, khong co khoang trang.</summary>
        public static bool EmailHopLe(string email)
        {
            if (string.IsNullOrEmpty(email) || email.Length > 100)
                return false;
            if (email.Any(char.IsWhiteSpace))
                return false;

            int at = email.IndexOf('@');
            if (at <= 0 || at != email.LastIndexOf('@'))
                return false;

            string tenMien = email.Substring(at + 1);
            int cham = tenMien.IndexOf('.');
            return cham > 0 && cham < tenMien.Length - 1;
        }

        /// <summary>So ngay tre = Max(0, (NgayTra - HanTra).Days).</summary>
        public static int SoNgayTre(DateTime hanTra, DateTime ngayTra)
        {
            return Math.Max(0, (ngayTra.Date - hanTra.Date).Days);
        }

        /// <summary>Phat 5.000 d/ngay, toi da 200.000 d.</summary>
        public static decimal TienPhat(DateTime hanTra, DateTime ngayTra)
        {
            return Math.Min(200000m, SoNgayTre(hanTra, ngayTra) * 5000m);
        }
    }
}
