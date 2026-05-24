using Microsoft.AspNetCore.Mvc.Rendering;
using Prj_Web_BanMayTinh.Constans;
using System.ComponentModel.DataAnnotations;

namespace Prj_Web_BanMayTinh.Models.DTOs
{
    public class UpdateOrderStatusModel
    {
        public int OrderId { get; set; }

        [Required]
        public int OrderStatus { get; set; }

        public IEnumerable<SelectListItem>? OrderStatusList { get; set; }
    }
}
