using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using WebBookStore.Models;

namespace WebBookStore.Controllers
{
    public class ADKhachHangController : Controller
    {
        private dbQLBookstore DbContext = new dbQLBookstore();

        // GET: ADKhachHang/Index
        // GET: ADKhachHang/Index
        public ActionResult Index(string searchString)
        {
            var khachHangs = from k in DbContext.KHACHHANGs
                             select k;

            if (!String.IsNullOrEmpty(searchString))
            {
                khachHangs = khachHangs.Where(k => k.HoTen.Contains(searchString) || k.TaiKhoan.Contains(searchString) || k.Email.Contains(searchString));
            }

            return View(khachHangs.ToList());
        }


        // GET: ADKhachHang/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ADKhachHang/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "HoTen,TaiKhoan,MatKhau,Email,DiachiKH,DienThoaiKH,NgaySinh")] KHACHHANG khachHang)
        {
            if (string.IsNullOrWhiteSpace(khachHang.HoTen))
            {
                ModelState.AddModelError("HoTen", "Họ tên không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(khachHang.TaiKhoan))
            {
                ModelState.AddModelError("TaiKhoan", "Tài khoản không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(khachHang.MatKhau))
            {
                ModelState.AddModelError("MatKhau", "Mật khẩu không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(khachHang.Email))
            {
                ModelState.AddModelError("Email", "Email không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(khachHang.DiachiKH))
            {
                ModelState.AddModelError("DiachiKH", "Địa chỉ không được để trống.");
            }
            if (string.IsNullOrWhiteSpace(khachHang.DienThoaiKH))
            {
                ModelState.AddModelError("DienThoaiKH", "Điện thoại không được để trống.");
            }
            if (khachHang.NgaySinh == default(DateTime))
            {
                ModelState.AddModelError("NgaySinh", "Ngày sinh không được để trống.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    DbContext.KHACHHANGs.Add(khachHang);
                    DbContext.SaveChanges(); // Lưu thay đổi vào cơ sở dữ liệu
                    return RedirectToAction("Index"); // Chuyển hướng về danh sách khách hàng
                }
                catch (Exception ex)
                {
                    // Ghi log lỗi hoặc hiển thị thông báo lỗi
                    ModelState.AddModelError("", "Lỗi khi lưu khách hàng: " + ex.Message);
                }
            }

            // Nếu có lỗi, quay lại view Create và hiển thị lỗi
            return View(khachHang);
        }

        // GET: ADKhachHang/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            KHACHHANG khachHang = DbContext.KHACHHANGs.Find(id);
            if (khachHang == null)
            {
                return HttpNotFound();
            }

            return View(khachHang);
        }

        // POST: ADKhachHang/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaKH,HoTen,TaiKhoan,MatKhau,Email,DiachiKH,DienThoaiKH,NgaySinh")] KHACHHANG khachHang)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    DbContext.Entry(khachHang).State = System.Data.Entity.EntityState.Modified;
                    DbContext.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi cập nhật khách hàng: " + ex.Message);
                }
            }

            return View(khachHang);
        }    

    // GET: ADKhachHang/Delete/5
    public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            KHACHHANG khachHang = DbContext.KHACHHANGs.Find(id);
            if (khachHang == null)
            {
                return HttpNotFound();
            }

            return View(khachHang);
        }

        // POST: ADKhachHang/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                KHACHHANG khachHang = DbContext.KHACHHANGs.Find(id);
                if (khachHang != null)
                {
                    DbContext.KHACHHANGs.Remove(khachHang);
                    DbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                // Ghi log lỗi hoặc hiển thị thông báo lỗi
                ModelState.AddModelError("", "Lỗi khi xóa khách hàng: " + ex.Message);
            }

            return RedirectToAction("Index");
        }


        ///// chức năng danh sách đơn hàng
        /// tát cả đơn hàng
        // GET: ADKhachHang/DonHang/5
        public ActionResult AllOrders()
        {
            var allOrders = DbContext.DONDATHANGs
                .Include(d => d.KHACHHANG)
                .OrderByDescending(d => d.NgayDH)
                .ToList();
            return View(allOrders);
        }
        /// tìm kiếm đơn hàng
        /// tìm kiếm đơn hàng
        /// 
        // GET: ADKhachHang/SearchOrders
        public ActionResult SearchOrders(string searchTerm)
        {
            // Nếu không có từ khóa tìm kiếm, trả về tất cả đơn hàng
            if (string.IsNullOrEmpty(searchTerm))
            {
                var allOrders = DbContext.DONDATHANGs
                    .Include(d => d.KHACHHANG)
                    .OrderByDescending(d => d.NgayDH)
                    .ToList();
                return View("AllOrders", allOrders);
            }

            // Nếu có từ khóa tìm kiếm, lọc theo tên khách hàng
            var filteredOrders = DbContext.DONDATHANGs
                .Include(d => d.KHACHHANG)
                .Where(d => d.KHACHHANG.HoTen.Contains(searchTerm)) // Tìm kiếm theo tên khách hàng
                .OrderByDescending(d => d.NgayDH)
                .ToList();

            return View("AllOrders", filteredOrders);
        }


        /// chi tiết đơn hàng
        // GET: ADKhachHang/OrderDetails/5OrderDetails
        public ActionResult OrderDetails(int id)
        {
            var donDatHang = DbContext.DONDATHANGs.Include("KHACHHANG").FirstOrDefault(d => d.SoDH == id);
            var chiTietDonHang = DbContext.ChiTietDHs.Include("SACH").Where(c => c.MaDH == id.ToString()).ToList();

            var viewModel = new OrderDetailsViewModel
            {
                DonDatHang = donDatHang,
                ChiTietDonHang = chiTietDonHang
            };

            return View(viewModel);
        }

        
        /// cập nhât trạng thái duyệt và chưa duyệt
        // GET: ADKhachHang/UpdateOrderStatus/5
        public ActionResult UpdateOrderStatus(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var order = DbContext.DONDATHANGs.Find(id);
            if (order == null)
            {
                return HttpNotFound();
            }

            return View(order);
        }

        // POST: ADKhachHang/UpdateOrderStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateOrderStatus(int id, bool? daThanhToan, bool? tinhTrangGiaoHang)
        {
            var order = DbContext.DONDATHANGs.Find(id);
            if (order == null)
            {
                return HttpNotFound();
            }

            if (daThanhToan.HasValue)
            {
                order.DaThanhToan = daThanhToan.Value;
            }

            if (tinhTrangGiaoHang.HasValue)
            {
                order.TinhTrangGiaoHang = tinhTrangGiaoHang.Value;
            }

            DbContext.Entry(order).State = EntityState.Modified;
            DbContext.SaveChanges();

            return RedirectToAction("OrderDetails", new { id = order.SoDH });
        }

        ///Đơn hàng đã và chưa duyệt
        ///
        // Danh sách đơn hàng đã duyệt
        public ActionResult DhDaDuyet()
        {
            var approvedOrders = DbContext.DONDATHANGs
                .Include(d => d.KHACHHANG)
                .Where(d => d.TinhTrangGiaoHang == true) // Giả sử true là đã duyệt
                .OrderByDescending(d => d.NgayDH)
                .ToList();
            return View(approvedOrders);
        }

        // Danh sách đơn hàng chưa duyệt
        public ActionResult DhChuaDuyet()
        {
            var unapprovedOrders = DbContext.DONDATHANGs
                .Include(d => d.KHACHHANG)
                .Where(d => d.TinhTrangGiaoHang == false) // Giả sử false là chưa duyệt
                .OrderByDescending(d => d.NgayDH)
                .ToList();
            return View(unapprovedOrders);
        }
        ///Đơn hàng đã thanh toán
        ///
        ///Đơn hàng đã thanh toán
        // GET: ADKhachHang/DhDaThanhToan
        public ActionResult DhDaThanhToan()
        {
            var approvedOrders = DbContext.DONDATHANGs
                .Where(d => d.DaThanhToan == true) // Lọc những đơn hàng đã thanh toán
                .Include(d => d.KHACHHANG)
                .OrderByDescending(d => d.NgayDH)
                .ToList();
            return View(approvedOrders);
        }



    }

}
////zimmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmm