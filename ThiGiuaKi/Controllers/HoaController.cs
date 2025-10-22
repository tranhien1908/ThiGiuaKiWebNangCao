using System.Linq;
using System.Web.Mvc;
using ThiGiuaKi.Models;
using System.Data.Entity;

namespace ThiGiuaKi.Controllers
{
    public class HoaController : Controller
    {
        private ShopHoaContext db = new ShopHoaContext();

        public ActionResult DanhSach(string maloai)
        {
            var hoa = db.Hoa.Include(h => h.LoaiHoa)
                            .Where(h => h.MaLoai == maloai).ToList();
            return View(hoa);
        }   

        public ActionResult ChiTiet(string id)
        {
            var hoa = db.Hoa.Include(h => h.LoaiHoa)
                            .FirstOrDefault(h => h.MaHoa == id);
            if (hoa == null) return HttpNotFound();
            return View(hoa);
        }
    }
}
