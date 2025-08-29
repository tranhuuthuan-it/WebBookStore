using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBookStore.Models;
using PagedList;
using PagedList.Mvc;
using System.IO;
using System.Data.Entity;
using System.Web.Security;

namespace WebBookStore.Controllers
{
    public class AdminController : Controller
    {
        //Tọa dôi tượng quản lý
        dbQLBookstore db = new dbQLBookstore();
        // GET: Admin
        public ActionResult Index()
        {
            return View();
        }
        //public ActionResult Sach(int? page)
        //{
        //    int pageNumber = (page ?? 1);
        //    int pageSize = 10;
        //    return View(db.SACHes.ToList().OrderBy(n => n.MaSach).ToPagedList(pageNumber, pageSize));
        //}
        public ActionResult Sach(string searchString, int? page)
        {
            var books = db.SACHes.Include(s => s.CHUDE).Include(s => s.NHAXUATBAN);

            if (!String.IsNullOrEmpty(searchString))
            {
                books = books.Where(s => s.TenSach.Contains(searchString));
            }

            int pageSize = 10;
            int pageNumber = (page ?? 1);

            return View(books.OrderBy(b => b.TenSach).ToPagedList(pageNumber, pageSize));
        }

        [HttpPost]
        public ActionResult Logout()
        {
            // Xóa thông tin phiên làm việc của người dùng
            Session.Clear();

            // Đăng xuất người dùng
            FormsAuthentication.SignOut();

            // Chuyển hướng về trang đăng nhập
            return RedirectToAction("login", "Admin");
        }

        // GET: Admin
        public ActionResult login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult login(FormCollection collection)
        {
            var tendn = collection["username"];
            var matkhau = collection["password"];
            if (String.IsNullOrEmpty(tendn))
            {
                ViewData["Loi1"] = "Tên đăng không được để trống";
            }
            else if (String.IsNullOrEmpty(matkhau))
            {
                ViewData["Loi2"] = "Mật khẩu không được để trống";
            }
            else
            {
                //gán giá trị vào
                ADMIN admin = db.ADMINs.SingleOrDefault(n => n.UserAdmin == tendn && n.PassAdmin == matkhau);
                if (admin != null)
                {
                    ViewBag.ThongBao = "Bạn đã đăng nhập thành công";
                    Session["TaiKhoan"] = admin;
                    return RedirectToAction("Index", "Admin");
                }
                else
                    ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng";
            }
            return View();
        }
        [HttpGet]
        public ActionResult ThemmoiSach()
        {
            ViewBag.MaCD = new SelectList(db.CHUDEs.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChude");
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs.ToList().OrderBy(n => n.TenNXB), "MaNXB", "TenNXB");
            return View();
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult ThemmoiSach(SACH sach, HttpPostedFileBase fileupload)
        {
            ViewBag.MaCD = new SelectList(db.CHUDEs.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChude");
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs.ToList().OrderBy(n => n.TenNXB), "MaNXB", "TenNXB");
            if (fileupload == null)
            {
                ViewBag.Thongbao = "Chọn ảnh thêm vào";
                return View();
            }
            else
            {
                if (ModelState.IsValid)
                {
                    //Luu teen file
                    var fileName = Path.GetFileName(fileupload.FileName);
                    //luu dương dẫn
                    var path = Path.Combine(Server.MapPath("~/product_imgs"), fileName);
                    if (System.IO.File.Exists(path))
                    {
                        ViewBag.Thongbao = "Hình ảnh đã tồn tại";
                    }
                    else
                    {
                        fileupload.SaveAs(path);
                    }
                    sach.AnhBia = fileName;
                    //luu file
                    db.SACHes.Add(sach);
                    db.SaveChanges();

                }
                return RedirectToAction("Sach");
            }

        }
        [HttpGet]
        public ActionResult Xoasach(int id)
        {
            //lấy dối tượng cần xóa
            SACH sach = db.SACHes.SingleOrDefault(n => n.MaSach == id);
            ViewBag.Masach = sach.MaSach;
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(sach);
        }
        [HttpPost, ActionName("Xoasach")]
        public ActionResult Xacnhanxoa(int id)
        {
            //lấy dối tượng cần xóa
            SACH sach = db.SACHes.SingleOrDefault(n => n.MaSach == id);
            ViewBag.Masach = sach.MaSach;
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            db.SACHes.Remove(sach);
            db.SaveChanges();
            return RedirectToAction("Sach");
        }
        // GET: Sach/Edit/5
        public ActionResult Suasach(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            SACH sach = db.SACHes.Find(id); // Tìm sách dựa trên ID
            if (sach == null)
            {
                return HttpNotFound();
            }

            // Tạo dropdown list cho Chủ đề và Nhà xuất bản
            ViewBag.MaCD = new SelectList(db.CHUDEs, "MaCD", "TenChuDe", sach.MaCD);
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs, "MaNXB", "TenNXB", sach.MaNXB);

            return View(sach); // Trả về view với thông tin sách
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Suasach([Bind(Include = "MaSach,TenSach,GiaBan,MoTa,AnhBia,NgayCapNhat,SoLuongTon,MaCD,MaNXB")] SACH sach, HttpPostedFileBase fileupload)
        {
            // Kiểm tra giá bán
          

            // Chỉ thực hiện xử lý nếu ModelState hợp lệ
            if (ModelState.IsValid)
            {
                if (sach.GiaBan < 0)
                {
                    ModelState.AddModelError("GiaBan", "Giá bán không được nhỏ hơn 0.");
                }

                // Kiểm tra số lượng tồn
                if (sach.SoLuongTon < 0)
                {
                    ModelState.AddModelError("SoLuongTon", "Số lượng tồn không được nhỏ hơn 0.");
                }
                var sachCu = db.SACHes.AsNoTracking().FirstOrDefault(s => s.MaSach == sach.MaSach);

                // Xử lý upload file
                if (fileupload != null && fileupload.ContentLength > 0)
                {
                    var fileName = System.IO.Path.GetFileName(fileupload.FileName);
                    var path = System.IO.Path.Combine(Server.MapPath("~/product_imgs"), fileName);
                    fileupload.SaveAs(path);
                    sach.AnhBia = fileName;
                }
                else
                {
                    sach.AnhBia = sachCu?.AnhBia;
                }

                // Cập nhật ngày
                sach.NgayCapNhat = DateTime.Now;

                // Cập nhật sách
                db.Entry(sach).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();

                // Gửi thông báo thành công
                TempData["SuccessMessage"] = "Cập nhật sách thành công!";
                return RedirectToAction("Sach");
            }

            // Nếu ModelState không hợp lệ, trả về view với danh sách lỗi
            ViewBag.MaCD = new SelectList(db.CHUDEs, "MaCD", "TenChuDe", sach.MaCD);
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs, "MaNXB", "TenNXB", sach.MaNXB);

            return View(sach);
        }


        ////////chi tiết sách
        public ActionResult chitietSACH(int id)
        {
            // Retrieve the book by its ID
            SACH sach = db.SACHes.SingleOrDefault(n => n.MaSach == id);
            if (sach == null)
            {
                // If no book is found, return a 404 status code
                Response.StatusCode = 404;
                return null;
            }
            return View(sach);
        }

        //// Quản lý bình luận
        //// Quản lý bình luận
        // Danh sách bình luận
        public ActionResult QuanLyBinhLuan(int? page)
        {
            int pageNumber = (page ?? 1);
            int pageSize = 10;
            var binhLuanList = db.BinhLuanSPs
                                 .Include(b => b.SACH)    // Load thông tin sách
                                 .Include(b => b.KHACHHANG) // Load thông tin khách hàng
                                 .OrderByDescending(b => b.NgayBL)
                                 .ToPagedList(pageNumber, pageSize);
            return View(binhLuanList);
        }

        // Xác nhận xóa bình luận
        [HttpGet]
        public ActionResult XoaBinhLuan(int id)
        {
            var binhLuan = db.BinhLuanSPs.Include(b => b.SACH).SingleOrDefault(b => b.MaBL == id);
            if (binhLuan == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(binhLuan);
        }

        // Xóa bình luận
        [HttpPost, ActionName("XoaBinhLuan")]
        public ActionResult XacNhanXoaBinhLuan(int id)
        {
            var binhLuan = db.BinhLuanSPs.Find(id);
            if (binhLuan == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            db.BinhLuanSPs.Remove(binhLuan);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Xóa bình luận thành công!";
            return RedirectToAction("QuanLyBinhLuan");
        }
        ///phản hồi bình luận
        ///
        [HttpGet]
        public ActionResult PhanHoiBinhLuan(int id)
        {
            var binhLuan = db.BinhLuanSPs.Include(b => b.SACH).SingleOrDefault(b => b.MaBL == id);
            if (binhLuan == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(binhLuan);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PhanHoiBinhLuan(int id, string noiDungPhanHoi)
        {
            var binhLuan = db.BinhLuanSPs.Find(id);
            if (binhLuan == null)
            {
                Response.StatusCode = 404;
                return null;
            }

            // Cập nhật phản hồi
            binhLuan.PhanhoiBL = noiDungPhanHoi;
            db.Entry(binhLuan).State = EntityState.Modified;
            db.SaveChanges();

            TempData["SuccessMessage"] = "Phản hồi bình luận thành công!";
            return RedirectToAction("QuanLyBinhLuan");
        }



    }
}
/////////////////////////zzzzzzzzzzimmmmmmmmmmmmmmmmmmmmmmmm