using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tên nhóm hàng không được để trống!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên nhóm hàng phải từ 2 đến 100 ký tự!")]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Mô tả không được vượt quá 250 ký tự!")]
        public string? Description { get; set; }
    }
}
