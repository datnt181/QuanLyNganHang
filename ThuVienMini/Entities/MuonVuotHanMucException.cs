using System;

namespace ThuVienMini.Entities
{
    /// <summary>Nem khi the vuot han muc muon (giu 3 cuon) hoac muon trung dau sach.</summary>
    public class MuonVuotHanMucException : Exception
    {
        public MuonVuotHanMucException(string message) : base(message) { }
    }
}
