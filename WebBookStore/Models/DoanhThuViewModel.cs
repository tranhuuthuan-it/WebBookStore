using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebBookStore.Models
{
    //public class DoanhThuViewModel
    //{
    //    public DateTime? NgayDH { get; set; }
    //    public int? MaSach { get; set; }
    //    public string TenSach { get; set; }
    //    public int SoLuong { get; set; }
    //    public int DonGia { get; set; }
    //    public decimal ThanhTien { get; set; }
    //}
    public class DoanhThuViewModel
    {
        public int SoDH { get; set; }
        public DateTime? NgayDH { get; set; }
        public int MaSach { get; set; }
        public string TenSach { get; set; }
        public int SoLuong { get; set; }
        public int DonGia { get; set; }
        public decimal ThanhTien { get; set; }
        public bool TinhTrangGiaoHang { get; set; }
        public bool DaThanhToan { get; set; }
    }
}