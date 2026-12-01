using System;
using System.Security.Cryptography;
using System.Text;

namespace QuanLyNganHang.Helpers
{
    public static class MatKhauHelper
    {
        /// <summary>
        /// Bam SHA-256 -> 64 ky tu hex IN HOA
        /// (khop HASHBYTES('SHA2_256', ...) kieu 2 cua SQL Server).
        /// Kiem tra: BamSHA256("admin123") = 240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9
        /// </summary>
        public static string BamSHA256(string matKhau)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bam = sha.ComputeHash(Encoding.UTF8.GetBytes(matKhau));
                return BitConverter.ToString(bam).Replace("-", "");
            }
        }
    }
}
