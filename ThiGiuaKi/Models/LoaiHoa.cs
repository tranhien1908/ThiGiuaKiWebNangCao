using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ThiGiuaKi.Models;

namespace ThiGiuaKi.Models
{
    public class LoaiHoa
    {
        [Key]
        public string MaLoai { get; set; }

        [Required]
        public string TenLoai { get; set; }

        public virtual ICollection<Hoa> DanhSachHoa { get; set; }
    }
}
