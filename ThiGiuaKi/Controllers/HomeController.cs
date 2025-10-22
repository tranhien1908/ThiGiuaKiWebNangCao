using System.Linq;
using System.Web.Mvc;
using ThiGiuaKi.Models;

namespace ThiGiuaKi.Controllers
{
    public class HomeController : Controller
    {
        private ShopHoaContext db = new ShopHoaContext();

        public ActionResult Index()
        {
            var loaiHoa = db.LoaiHoa.ToList();
            return View(loaiHoa);
        }
    }
}
