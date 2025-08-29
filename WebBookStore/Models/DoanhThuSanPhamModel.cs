using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebBookStore.Models
{
    public class DoanhThuSanPhamModel
    {
        public string TenSanPham { get; set; }
        public decimal GiaBan { get; set; } // Thêm thuộc tính Giá bán
        public int SoLuong { get; set; } // Thêm thuộc tính số lượng
        public decimal DoanhThu { get; set; }
    }
}