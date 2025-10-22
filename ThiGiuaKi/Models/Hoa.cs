using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ThiGiuaKi.Models;

namespace ThiGiuaKi.Models
{
    public class Hoa
    {
        [Key]
        public string MaHoa { get; set; }

        [Required]
        public string TenHoa { get; set; }

        [ForeignKey("LoaiHoa")]
        public string MaLoai { get; set; }

        public double Gia { get; set; }
        public string Hinh { get; set; }
        public string MoTa { get; set; }

        public virtual LoaiHoa LoaiHoa { get; set; }
    }
}
