using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBookStore.Models;

namespace WebBookStore.Controllers
{
    public class GioHangController : Controller
    {
        //Tọa dôi tượng
        dbQLBookstore DbContext = new dbQLBookstore();

        // Lấy giỏ hàng từ Session
        public List<Giohang> LayGiohang()
        {
            List<Giohang> lstGiohang = Session["Giohang"] as List<Giohang>;
            if (lstGiohang == null)
            {
                lstGiohang = new List<Giohang>();
                Session["Giohang"] = lstGiohang;
            }
            return lstGiohang;
        }

        // Thêm sản phẩm vào giỏ hàng
        public ActionResult ThemGiohang(int iMasach, string strURL)
        {
            List<Giohang> lstGiohang = LayGiohang();//hàm lấy dss htai
            Giohang sanpham = lstGiohang.Find(n => n.iMasach == iMasach);
            if (sanpham == null)
            {
                sanpham = new Giohang(iMasach);
                lstGiohang.Add(sanpham);
            }
            else
            {
                sanpham.iSoluong++;
            }
            return Redirect(strURL);
        }

        // Tính tổng số lượng
        private int TongSoLuong()
        {
            List<Giohang> lstGiohang = LayGiohang();
            return lstGiohang.Sum(n => n.iSoluong);
        }

        // Tính tổng tiền
        private double TongTien()
        {
            List<Giohang> lstGiohang = LayGiohang();
            return lstGiohang.Sum(n => n.dThanhtien);
        }

        // Hiển thị giỏ hàng
        public ActionResult Giohang()
        {
            List<Giohang> lstGiohang = LayGiohang();//hàm lấy dss htai
            if (lstGiohang == null || lstGiohang.Count == 0)
            {
                ViewBag.ThongBao = "Bạn chưa chọn sản phẩm nào!";
                return View();
            }

            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();
            return View(lstGiohang);
        }

        // Xóa sản phẩm khỏi giỏ hàng
        public ActionResult XoaGiohang(int iMaSP)
        {
            List<Giohang> lstGiohang = LayGiohang();
            Giohang sanpham = lstGiohang.SingleOrDefault(n => n.iMasach == iMaSP);
            if (sanpham != null)
            {
                lstGiohang.Remove(sanpham);
            }
            return RedirectToAction("Giohang");
        }

        // Cập nhật số lượng trong giỏ hàng
        public ActionResult CapnhatGiohang(int iMaSP, FormCollection f)
        {
            List<Giohang> lstGiohang = LayGiohang();
            Giohang sanpham = lstGiohang.SingleOrDefault(n => n.iMasach == iMaSP);
            if (sanpham != null)
            {
                sanpham.iSoluong = int.Parse(f["txtSoluong"]);
            }
            return RedirectToAction("Giohang");
        }

        [HttpGet]
        public ActionResult Dathang()
        {
            if (Session["Taikhoan"] == null)
            {
                return RedirectToAction("Dangnhap", "Nguoidung");
            }

            List<Giohang> lstGiohang = LayGiohang();
            if (lstGiohang.Count == 0)
            {
                return RedirectToAction("Index", "BookStore");
            }

            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();
            return View(lstGiohang);
        }

        [HttpPost]
            public ActionResult Dathang(FormCollection collection)
            {
           
                // Tạo đơn đặt hàng và chi tiết đơn hàng
                DONDATHANG ddh = new DONDATHANG
                {
                    MaKH = ((KHACHHANG)Session["Taikhoan"]).MaKH,
                    NgayDH = DateTime.Now,
                    TinhTrangGiaoHang = false,
                    DaThanhToan = false,
                    NgayGiao = collection["NgayGiao"],
                  
                };

                // Cập nhật thông tin khách hàng
                KHACHHANG kh = DbContext.KHACHHANGs.Find(ddh.MaKH);
                if (kh != null)
                {
                    kh.HoTen = collection["HoTen"];
                    kh.DiachiKH = collection["DiaChi"];
                    DbContext.Entry(kh).State = System.Data.Entity.EntityState.Modified;
                }
                
            // Lưu đơn hàng
             DbContext.DONDATHANGs.Add(ddh);
             DbContext.SaveChanges();
            
                int orderId = ddh.SoDH;
                List<Giohang> gh = LayGiohang();
                foreach (var item in gh)
                {
                    ChiTietDH ctdh = new ChiTietDH
                    {
                        MaDH = orderId.ToString(),
                        MaSach = item.iMasach,
                        SoLuong = item.iSoluong,
                        GiaBan = (int)item.dThanhtien / item.iSoluong,
                        DiaChi = kh.DiachiKH,
                        NgaySinh = kh.NgaySinh,
                        HoTen = kh.HoTen,
                        DienThoaiKH = kh.DiachiKH,
                        // Tính Thành Tiền
                        ThanhTien = (int)item.dThanhtien

                    };

                    DbContext.ChiTietDHs.Add(ctdh);
                }
          
                DbContext.SaveChanges();
                Session["Giohang"] = null;

                return RedirectToAction("Xacnhandonhang");
            }

        [HttpGet]
        public ActionResult Xacnhandonhang()
        {
            return View();
        }
    }
}
