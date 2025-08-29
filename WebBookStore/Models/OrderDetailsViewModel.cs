using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebBookStore.Models
{
    public class OrderDetailsViewModel
    {
        public DONDATHANG DonDatHang { get; set; }
        public IEnumerable<ChiTietDH> ChiTietDonHang { get; set; }
    }

}