using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBookStore.Models;

namespace WebBookStore.Controllers
{
    public class ADNXB2Controller : Controller
    {
        private dbQLBookstore DbContext = new dbQLBookstore();

        // GET: ADNXB2
        public ActionResult Index()
        {
            return View();
        }

        // GET: ADNXB2/QLNhaXuatBan
        //public ActionResult QLNhaXuatBan()
        //{
        //    var nhaxuatban = DbContext.NHAXUATBANs.ToList();
        //    return View(nhaxuatban);
        //}
        public ActionResult QLNhaXuatBan()
        {
            var nhaxuatban = DbContext.NHAXUATBANs.Where(c => c.TrangThai == true).ToList();
            return View(nhaxuatban);
        }
        // ẩn nhà xuất bản
        // Action để hiển thị view xác nhận ẩn nhà xuất bản
        public ActionResult AnNhaXuatBan(int id)
        {
            var nhaxuatban = DbContext.NHAXUATBANs.Find(id);
            if (nhaxuatban == null)
            {
                return HttpNotFound();
            }

            return View(nhaxuatban); // Hiển thị view AnChuDe.cshtml
        }

        // Action để cập nhật trạng thái sau khi xác nhận ẩn
        [HttpPost]
        public ActionResult AnNhaXuatBanConfirmed(int id)
        {
            var nhaxuatban = DbContext.NHAXUATBANs.Find(id);
            if (nhaxuatban == null)
            {
                return HttpNotFound();
            }

            // Cập nhật trạng thái
            nhaxuatban.TrangThai = false;
            DbContext.SaveChanges();

            return RedirectToAction("QLNhaXuatBan"); // Trở về trang QLChuDe sau khi ẩn
        }
        public ActionResult DanhSachAnNXB()
        {
            var NXBAn = DbContext.NHAXUATBANs.Where(c => c.TrangThai == false).ToList();
            return View(NXBAn);
        }
        public ActionResult HienNhaXuatBan(int id)
        {
            var nhaxuatban = DbContext.NHAXUATBANs.Find(id);
            if (nhaxuatban == null)
            {
                return HttpNotFound();
            }

            // Cập nhật trạng thái
            nhaxuatban.TrangThai = true; // Set trạng thái ẩn lại thành false
            DbContext.SaveChanges();

            return RedirectToAction("DanhSachAnNXB");
        }
        // GET: ADNXB2/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ADNXB2/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "TenNXB,DiaChi,DienThoai")] NHAXUATBAN nhaxuatban)
        {
            // Kiểm tra và thêm lỗi vào ModelState nếu các trường bắt buộc bị bỏ trống
            if (string.IsNullOrWhiteSpace(nhaxuatban.TenNXB))
            {
                ModelState.AddModelError("TenNXB", "Tên nhà xuất bản không được để trống.");
            }

            if (string.IsNullOrWhiteSpace(nhaxuatban.DiaChi))
            {
                ModelState.AddModelError("DiaChi", "Địa chỉ không được để trống.");
            }

            if (string.IsNullOrWhiteSpace(nhaxuatban.DienThoai))
            {
                ModelState.AddModelError("DienThoai", "Điện thoại không được để trống.");
            }

            // Kiểm tra tính hợp lệ của ModelState
            if (ModelState.IsValid)
            {
                // Kiểm tra trùng lặp tên NXB
                var isNameExist = DbContext.NHAXUATBANs.Any(n => n.TenNXB == nhaxuatban.TenNXB);
                if (isNameExist)
                {
                    ModelState.AddModelError("TenNXB", "Tên nhà xuất bản đã tồn tại. Vui lòng kiểm tra lại.");
                }

                // Kiểm tra trùng lặp địa chỉ
                var isAddressExist = DbContext.NHAXUATBANs.Any(n => n.DiaChi == nhaxuatban.DiaChi);
                if (isAddressExist)
                {
                    ModelState.AddModelError("DiaChi", "Địa chỉ đã tồn tại. Vui lòng kiểm tra lại.");
                }

                // Kiểm tra trùng lặp điện thoại
                var isPhoneExist = DbContext.NHAXUATBANs.Any(n => n.DienThoai == nhaxuatban.DienThoai);
                if (isPhoneExist)
                {
                    ModelState.AddModelError("DienThoai", "Điện thoại đã tồn tại. Vui lòng kiểm tra lại.");
                }

                // Nếu không có lỗi trùng lặp, thêm dữ liệu
                if (ModelState.IsValid)
                {
                    nhaxuatban.TrangThai = true;
                    DbContext.NHAXUATBANs.Add(nhaxuatban);
                    DbContext.SaveChanges();
                    return RedirectToAction("QLNhaXuatBan");
                }
            }

            // Nếu không hợp lệ, trả về view với thông tin và lỗi
            return View(nhaxuatban);
        }

        // GET: ADNXB2/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }
            NHAXUATBAN nhaxuatban = DbContext.NHAXUATBANs.Find(id);
            if (nhaxuatban == null)
            {
                return HttpNotFound();
            }
            return View(nhaxuatban);
        }

        // POST: ADNXB2/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaNXB,TenNXB,DiaChi,DienThoai")] NHAXUATBAN nhaxuatban)
        {
            if (ModelState.IsValid)
            {
                nhaxuatban.TrangThai = true; // Thêm trạng thái mặc định là true
                DbContext.Entry(nhaxuatban).State = System.Data.Entity.EntityState.Modified;
                DbContext.SaveChanges();
                return RedirectToAction("QLNhaXuatBan");
            }
            return View(nhaxuatban);
        }

        // GET: ADNXB2/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }
            NHAXUATBAN nhaxuatban = DbContext.NHAXUATBANs.Find(id);
            if (nhaxuatban == null)
            {
                return HttpNotFound();
            }
            return View(nhaxuatban);
        }

        // POST: ADNXB2/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            NHAXUATBAN nhaxuatban = DbContext.NHAXUATBANs.Find(id);
            DbContext.NHAXUATBANs.Remove(nhaxuatban);
            DbContext.SaveChanges();
            return RedirectToAction("QLNhaXuatBan");
        }
    }
}
