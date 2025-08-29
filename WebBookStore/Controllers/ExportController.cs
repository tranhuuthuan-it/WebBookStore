using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using WebBookStore.Models;
using System.Drawing;

namespace WebBookStore.Controllers
{
    public class ExportController : Controller
    {
        private readonly dbQLBookstore db = new dbQLBookstore();

        /// file excel danh sách khách hàng
        /// file excel danh sách khách hàng
        // Thay đổi tên phương thức để khớp với URL yêu cầu
        [HttpGet]
        [Route("Export/ExportCustomersToExcel")]
        public ActionResult ExportCustomersToExcel()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var customers = db.KHACHHANGs.ToList();

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Khach Hang");

                // Thêm tiêu đề cho báo cáo
                worksheet.Cells[1, 1].Value = "Báo cáo khách hàng";
                worksheet.Cells[1, 1, 1, 7].Merge = true; // Hợp nhất ô cho tiêu đề
                worksheet.Cells[1, 1].Style.Font.Bold = true;
                worksheet.Cells[1, 1].Style.Font.Size = 16; // Kích thước phông chữ lớn
                worksheet.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                // Thêm thời gian xuất
                worksheet.Cells[2, 1].Value = $"Thời gian xuất: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                worksheet.Cells[2, 1, 2, 7].Merge = true; // Hợp nhất ô cho thời gian
                worksheet.Cells[2, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                // Thêm tiêu đề cột
                string[] headers = { "Mã Khách Hàng", "Họ Tên", "Tài Khoản", "Email", "Địa Chỉ", "Điện Thoại", "Ngày Sinh" };
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[4, i + 1].Value = headers[i];
                    worksheet.Cells[4, i + 1].Style.Font.Bold = true;
                    worksheet.Cells[4, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid; // Thêm màu nền cho tiêu đề cột
                    worksheet.Cells[4, i + 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                }

                // Thêm dữ liệu vào các ô
                for (int i = 0; i < customers.Count; i++)
                {
                    worksheet.Cells[i + 5, 1].Value = customers[i].MaKH;
                    worksheet.Cells[i + 5, 2].Value = customers[i].HoTen;
                    worksheet.Cells[i + 5, 3].Value = customers[i].TaiKhoan;
                    worksheet.Cells[i + 5, 4].Value = customers[i].Email;
                    worksheet.Cells[i + 5, 5].Value = customers[i].DiachiKH;
                    worksheet.Cells[i + 5, 6].Value = customers[i].DienThoaiKH;
                    worksheet.Cells[i + 5, 7].Value = customers[i].NgaySinh?.ToString("dd/MM/yyyy");
                }

                // Điều chỉnh chiều rộng cột
                worksheet.Cells.AutoFitColumns();

                // Chuyển đổi ExcelPackage thành mảng byte
                byte[] fileContents;
                using (var stream = new MemoryStream())
                {
                    package.SaveAs(stream);
                    fileContents = stream.ToArray();
                }

                // Tạo tên file với timestamp
                string fileName = $"KhachHang_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

                // Trả về file kết quả
                return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }


        /////file excel sản phẩm tồn
        /////file excel sản phẩm tồn
        ///     
        [HttpGet]
        [Route("Export/ExportBooksInventoryToExcel")]
        public ActionResult ExportBooksInventoryToExcel()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var books = db.SACHes
                .OrderBy(s => s.SoLuongTon)
                .Select(s => new
                {
                    s.MaSach,
                    s.TenSach,
                    s.GiaBan,
                    s.SoLuongTon,
                    ChuDe = s.CHUDE.TenChuDe,
                    NhaXuatBan = s.NHAXUATBAN.TenNXB,
                    TacGia = s.TACGIA.TenTG
                })
                .ToList();

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Inventory");

                // Thêm tiêu đề
                worksheet.Cells["A1:G1"].Merge = true;
                worksheet.Cells["A1"].Value = "Báo cáo tồn kho sách";
                worksheet.Cells["A1"].Style.Font.Size = 16;
                worksheet.Cells["A1"].Style.Font.Bold = true;
                worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                // Thêm ngày xuất báo cáo
                worksheet.Cells["A2:G2"].Merge = true;
                worksheet.Cells["A2"].Value = $"Ngày xuất báo cáo: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                worksheet.Cells["A2"].Style.Font.Italic = true;
                worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                // Thêm tiêu đề cột
                string[] headers = { "Mã Sách", "Tên Sách", "Giá Bán", "Số Lượng Tồn", "Chủ Đề", "Nhà Xuất Bản", "Tác Giả" };
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[4, i + 1].Value = headers[i];
                    worksheet.Cells[4, i + 1].Style.Font.Bold = true;
                    worksheet.Cells[4, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[4, i + 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                }

                // Thêm dữ liệu vào các ô
                for (int i = 0; i < books.Count; i++)
                {
                    worksheet.Cells[i + 5, 1].Value = books[i].MaSach;
                    worksheet.Cells[i + 5, 2].Value = books[i].TenSach;
                    worksheet.Cells[i + 5, 3].Value = books[i].GiaBan;
                    worksheet.Cells[i + 5, 4].Value = books[i].SoLuongTon;
                    worksheet.Cells[i + 5, 5].Value = books[i].ChuDe;
                    worksheet.Cells[i + 5, 6].Value = books[i].NhaXuatBan;
                    worksheet.Cells[i + 5, 7].Value = books[i].TacGia;

                    // Đánh dấu các sách có số lượng tồn dưới 10
                    if (books[i].SoLuongTon < 10)
                    {
                        worksheet.Cells[i + 5, 4].Style.Font.Color.SetColor(Color.Red); // Sửa lại 'color.Red' thành 'Color.Red'
                        worksheet.Cells[i + 5, 4].Style.Font.Bold = true;
                    }
                }

                // Điều chỉnh chiều rộng cột
                worksheet.Cells.AutoFitColumns();

                // Thêm đường viền cho bảng
                var tableRange = worksheet.Cells[4, 1, books.Count + 4, 7];
                tableRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                tableRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                tableRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                tableRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                // Thêm tổng số lượng sách tồn kho
                int totalInventory = books.Sum(b => b.SoLuongTon ?? 0); 
                int lastRow = books.Count + 6;
                worksheet.Cells[lastRow, 3].Value = "Tổng số lượng sách tồn kho:";
                worksheet.Cells[lastRow, 3].Style.Font.Bold = true;
                worksheet.Cells[lastRow, 4].Value = totalInventory;
                worksheet.Cells[lastRow, 4].Style.Font.Bold = true;

                return CreateExcelFile(package, "BaoCaoTonKhoSach");
            }
        }

        /// <summary>
        /// Tạo và trả về file Excel
        /// </summary>
        /// <param name="package">ExcelPackage đã được điền dữ liệu</param>
        /// <param name="fileNamePrefix">Tiền tố cho tên file</param>
        /// <returns>FileResult chứa file Excel</returns>
        private FileResult CreateExcelFile(ExcelPackage package, string fileNamePrefix)
        {
            byte[] fileContents;
            using (var stream = new MemoryStream())
            {
                package.SaveAs(stream);
                fileContents = stream.ToArray();
            }

            string fileName = $"{fileNamePrefix}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        /// file excel đơn đặt hàng
        /// file excel đơn đặt hàng
        [HttpGet]
        [Route("Export/ExportOrdersToExcel")]
        public ActionResult ExportOrdersToExcel()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Hoặc Commercial nếu bạn có giấy phép

            // Fetch the order data using SQL query
            //var orders = db.Database.SqlQuery<OrderExportModel>(
            //    @"SELECT dh.SoDH, kh.HoTen, dh.NgayDH, dh.DaThanhToan, dh.TinhTrangGiaoHang,
            //CAST(SUM(ct.ThanhTien) AS DECIMAL(18, 2)) AS TongTien
            //FROM DONDATHANG dh
            //LEFT JOIN KHACHHANG kh ON dh.MaKH = kh.MaKH
            //LEFT JOIN ChiTietDH ct ON dh.SoDH = ct.MaDH
            //GROUP BY dh.SoDH, kh.HoTen, dh.NgayDH, dh.DaThanhToan, dh.TinhTrangGiaoHang
            //ORDER BY dh.NgayDH DESC"
            //).ToList();
            var orders = db.Database.SqlQuery<OrderExportModel>(
            @"SELECT 
        dh.SoDH, 
        kh.HoTen, 
        dh.NgayDH, 
        dh.DaThanhToan, 
        dh.TinhTrangGiaoHang,
        COALESCE(CAST(SUM(ct.ThanhTien) AS DECIMAL(18, 2)), 0) AS TongTien
    FROM DONDATHANG dh
    LEFT JOIN KHACHHANG kh ON dh.MaKH = kh.MaKH
    LEFT JOIN ChiTietDH ct ON dh.SoDH = ct.MaDH
    GROUP BY 
        dh.SoDH, 
        kh.HoTen, 
        dh.NgayDH, 
        dh.DaThanhToan, 
        dh.TinhTrangGiaoHang
    ORDER BY dh.NgayDH DESC"
        ).ToList();

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Đơn đặt hàng");

                // Add title
                worksheet.Cells[1, 1].Value = "Báo cáo đơn đặt hàng";
                worksheet.Cells[1, 1, 1, 6].Merge = true; // Merge cells for title
                worksheet.Cells[1, 1].Style.Font.Bold = true;
                worksheet.Cells[1, 1].Style.Font.Size = 16; // Increase font size
                worksheet.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                // Add export time
                worksheet.Cells[2, 1].Value = $"Thời gian xuất: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                worksheet.Cells[2, 1, 2, 6].Merge = true; // Merge cells for export time
                worksheet.Cells[2, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                // Add headers
                string[] headers = { "Số đơn hàng", "Khách hàng", "Ngày đặt hàng", "Đã thanh toán", "Tình trạng giao hàng", "Tổng tiền" };
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[4, i + 1].Value = headers[i];
                    worksheet.Cells[4, i + 1].Style.Font.Bold = true;
                    worksheet.Cells[4, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid; // Add background color
                    worksheet.Cells[4, i + 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                }

                // Add data
                for (int i = 0; i < orders.Count; i++)
                {
                    worksheet.Cells[i + 5, 1].Value = orders[i].SoDH;
                    worksheet.Cells[i + 5, 2].Value = orders[i].HoTen;
                    worksheet.Cells[i + 5, 3].Value = orders[i].NgayDH?.ToString("dd/MM/yyyy HH:mm:ss");
                    worksheet.Cells[i + 5, 4].Value = orders[i].DaThanhToan ? "Đã thanh toán" : "Chưa thanh toán";
                    worksheet.Cells[i + 5, 5].Value = orders[i].TinhTrangGiaoHang ? "Đã giao hàng" : "Chưa giao hàng";
                    worksheet.Cells[i + 5, 6].Value = orders[i].TongTien;
                    worksheet.Cells[i + 5, 6].Style.Numberformat.Format = "#,##0";
                }

                // Adjust column width
                worksheet.Cells.AutoFitColumns();

                // Add summary
                int lastRow = orders.Count + 6;
                worksheet.Cells[lastRow, 1].Value = "Tổng số đơn hàng:";
                worksheet.Cells[lastRow, 2].Value = orders.Count;
                worksheet.Cells[lastRow, 5].Value = "Tổng doanh thu:";
                worksheet.Cells[lastRow, 6].Value = orders.Sum(o => o.TongTien);
                worksheet.Cells[lastRow, 6].Style.Numberformat.Format = "#,##0";

                // Convert the ExcelPackage to a byte array
                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                // Return the file result
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "BaoCaoDonDatHang.xlsx");
            }
        }

    }
}