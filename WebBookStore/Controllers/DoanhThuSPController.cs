using System;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using WebBookStore.Models;

namespace WebBookStore.Controllers
{
    public class DoanhThuSPController : Controller
    {
        private dbQLBookstore DbContext = new dbQLBookstore();

        // GET: DoanhThuSP
        public ActionResult Index()
        {
            var doanhThuNgay = DbContext.Database.SqlQuery<DoanhThuNgayModel>(
                "SELECT CAST(dh.ngayDH AS DATE) AS Ngay, " +
                "CAST(SUM(ct.GiaBan * ct.SoLuong) AS DECIMAL) AS DoanhThu " +
                "FROM DONDATHANG dh JOIN ChiTietDH ct ON dh.soDH = ct.MaDH " +
                "GROUP BY CAST(dh.ngayDH AS DATE) " +
                "ORDER BY Ngay"
            ).ToList();

            return View(doanhThuNgay);
        }
        // GET: DoanhThuSP/DoanhThuTheoMocThoiGian
        // GET: DoanhThuSP
        public ActionResult XemDoanhThu(DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            var query = "SELECT CAST(dh.ngayDH AS DATE) AS Ngay, " +
                       "CAST(SUM(ct.GiaBan * ct.SoLuong) AS DECIMAL) AS DoanhThu " +
                       "FROM DONDATHANG dh JOIN ChiTietDH ct ON dh.soDH = ct.MaDH ";

            if (tuNgay.HasValue || denNgay.HasValue)
            {
                query += "WHERE 1=1 ";
                if (tuNgay.HasValue)
                {
                    query += "AND CAST(dh.ngayDH AS DATE) >= @TuNgay ";
                }
                if (denNgay.HasValue)
                {
                    query += "AND CAST(dh.ngayDH AS DATE) <= @DenNgay ";
                }
            }

            query += "GROUP BY CAST(dh.ngayDH AS DATE) ORDER BY Ngay";

            var parameters = new SqlParameter[] {
                new SqlParameter("@TuNgay", tuNgay ?? (object)DBNull.Value),
                new SqlParameter("@DenNgay", denNgay ?? (object)DBNull.Value)
            };

            var doanhThuNgay = DbContext.Database.SqlQuery<DoanhThuNgayModel>(query, parameters).ToList();

            ViewBag.TuNgay = tuNgay;
            ViewBag.DenNgay = denNgay;

            return View(doanhThuNgay);
        }
        public ActionResult Doanhthuthang()
        {

            var doanhThuThang = DbContext.Database.SqlQuery<DoanhThuThangModel>(
                "SELECT MONTH(dh.ngayDH) AS Thang, YEAR(dh.ngayDH) AS Nam, " +
                "CAST(SUM(ct.GiaBan * ct.SoLuong) AS DECIMAL(18, 2)) AS DoanhThu " +
                "FROM DONDATHANG dh JOIN ChiTietDH ct ON dh.soDH = ct.MaDH " +
                "GROUP BY MONTH(dh.ngayDH), YEAR(dh.ngayDH) " +
                "ORDER BY Nam, Thang"
            ).ToList();


            return View(doanhThuThang);
        }

        ///xem doanh thu theo tháng
        ///
        public ActionResult XemDoanhThuThang(DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            var query = "SELECT MONTH(dh.ngayDH) AS Thang, YEAR(dh.ngayDH) AS Nam, " +
                        "CAST(SUM(ct.GiaBan * ct.SoLuong) AS DECIMAL(18, 2)) AS DoanhThu " +
                        "FROM DONDATHANG dh JOIN ChiTietDH ct ON dh.soDH = ct.MaDH ";

            if (tuNgay.HasValue || denNgay.HasValue)
            {
                query += "WHERE 1=1 ";
                if (tuNgay.HasValue)
                {
                    query += "AND CAST(dh.ngayDH AS DATE) >= @TuNgay ";
                }
                if (denNgay.HasValue)
                {
                    query += "AND CAST(dh.ngayDH AS DATE) <= @DenNgay ";
                }
            }

            query += "GROUP BY MONTH(dh.ngayDH), YEAR(dh.ngayDH) " +
                     "ORDER BY Nam, Thang";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@TuNgay", tuNgay ?? (object)DBNull.Value),
                new SqlParameter("@DenNgay", denNgay ?? (object)DBNull.Value)
            };

            var doanhThuThang = DbContext.Database.SqlQuery<DoanhThuThangModel>(query, parameters).ToList();

            ViewBag.TuNgay = tuNgay;
            ViewBag.DenNgay = denNgay;

            return View(doanhThuThang);
        }
        ///xem doanh thu theo bán chạy
        ///xem doanh thu theo bán chạy
        ///
        public ActionResult DoanhThuSanPhamBanChay()
        {
            var doanhThuSanPham = DbContext.Database.SqlQuery<DoanhThuSanPhamModel>(
                "SELECT sp.TenSach AS TenSanPham, " +
                "SUM(ct.SoLuong) AS SoLuong, " + // Tính tổng số lượng bán
                "CAST(SUM(ct.GiaBan * ct.SoLuong) AS DECIMAL(18, 2)) AS DoanhThu " +
                "FROM Sach sp JOIN ChiTietDH ct ON sp.MaSach = ct.MaSach " +
                "GROUP BY sp.TenSach " +
                "ORDER BY DoanhThu DESC"
            ).ToList();

            return View(doanhThuSanPham);
        }




    }
}
