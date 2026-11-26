using System;

namespace ThuVienMini.Helpers
{
    /// <summary>
    /// Bao hieu du lieu thay doi de cac form MDI dang mo tu lam moi
    /// (vi du muon/tra o frmMuonTra lam doi SoLuongCon ben frmSach).
    /// </summary>
    public static class SuKien
    {
        public static event EventHandler DuLieuThayDoi;

        public static void BaoThayDoi()
        {
            DuLieuThayDoi?.Invoke(null, EventArgs.Empty);
        }
    }
}
