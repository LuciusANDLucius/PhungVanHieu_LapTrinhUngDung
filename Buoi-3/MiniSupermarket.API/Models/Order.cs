using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    /// <summary>
    /// Thực thể hóa đơn bán lẻ tại quầy thu ngân - ánh xạ bảng [Orders]
    /// </summary>
    [Table("Orders")]
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        // Mã hóa đơn nghiệp vụ in trên hóa đơn (VD: HD20261201-001), duy nhất
        [Required]
        [StringLength(50)]
        public string OrderCode { get; set; } = string.Empty;

        // Ngày giờ lập hóa đơn
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Khóa ngoại tham chiếu về khách hàng
        [Required]
        public int CustomerId { get; set; }

        // Tên tài khoản thu ngân lập hóa đơn
        [Required]
        [StringLength(50)]
        public string CashierUsername { get; set; } = string.Empty;

        // Tổng số lượng món hàng trong hóa đơn
        public int TotalItems { get; set; }

        // Tổng tiền thanh toán thực tế
        [Column(TypeName = "decimal(18,2)")]
        public decimal FinalAmount { get; set; }

        // Điểm thưởng cộng cho khách từ hóa đơn này (1 điểm / 10.000đ)
        public int RewardPoints { get; set; } = 0;

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer? Customer { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
