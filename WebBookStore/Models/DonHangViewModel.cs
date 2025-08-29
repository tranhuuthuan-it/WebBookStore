using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebBookStore.Models
{
    public class DonHangViewModel
    {
        public DONDATHANG DonHang { get; set; }
        public List<ChiTietDH> ChiTietDonHangs { get; set; }
    }

}