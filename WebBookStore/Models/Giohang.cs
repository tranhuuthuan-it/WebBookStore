using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebBookStore.Models;

namespace WebBookStore.Models
{
    public class Giohang
    {

        //Tọa dôi tượng
        dbQLBookstore DbContext = new dbQLBookstore();
        public int iMasach { set; get; }
        public String sTensach { set; get; }
        public String sAnhbia { set; get; }
        public Double dDongia { set; get; }
        public int iSoluong { set; get; }
        public Double dThanhtien
        {
            get { return iSoluong * dDongia; }
        }
        public Giohang (int Masach)
        {
            iMasach = Masach;
            SACH sach = DbContext.SACHes.Single(n => n.MaSach == iMasach);
            sTensach = sach.TenSach;
            sAnhbia = sach.AnhBia;
            dDongia = double.Parse(sach.GiaBan.ToString());
            iSoluong = 1;
        }
        // thêm cái này mới
        // View Models
     



    }

}
//public class BinhLuanSP
//{
//    internal int MaSach;

//    public int MaBL { get; set; }
//    public string NoiDung { get; set; }
//    public DateTime NgayBL { get; set; }
//    public bool PhanhoiBL { get; set; } // Thêm trường này
//    public virtual KHACHHANG KHACHHANG { get; set; }
//    public virtual SACH SACH { get; set; }
//}
