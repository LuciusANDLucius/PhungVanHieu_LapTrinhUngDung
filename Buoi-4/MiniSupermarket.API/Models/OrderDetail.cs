using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    /// <summary>
    /// Thực thể chi tiết từng mặt hàng trong một hóa đơn - ánh xạ bảng [OrderDetails]
    /// </summary>
    [Table("OrderDetails")]
    public class OrderDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderDetailId { get; set; }

        // Khóa ngoại tham chiếu đến hóa đơn (Orders.OrderId)
        [Required]
        public int OrderId { get; set; }

        // Khóa ngoại tham chiếu đến sản phẩm (Products.ProductId)
        [Required]
        public int ProductId { get; set; }

        // Số lượng mua (tối thiểu là 1)
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng mua tối thiểu là 1!")]
        public int Quantity { get; set; }

        // Đơn giá bán tại thời điểm xuất hóa đơn
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        // Thành tiền dòng sản phẩm (LineTotal = Quantity * UnitPrice)
        [Column(TypeName = "decimal(18,2)")]
        public decimal LineTotal { get; set; }

        [ForeignKey(nameof(OrderId))]
        [JsonIgnore]
        public virtual Order? Order { get; set; }

        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }
    }
}
