using System.Collections.Generic;
using System.Data.Entity;

namespace ThiGiuaKi.Models
{
    public class ShopHoaContext : DbContext
    {
        // Gọi chuỗi kết nối tên "ShopHoaConnection" trong Web.config
        public ShopHoaContext() : base("ShopHoaConnection") { }

        // Khai báo các bảng (DbSet)
        public DbSet<Hoa> Hoa { get; set; }
        public DbSet<LoaiHoa> LoaiHoa { get; set; }
    }
}
