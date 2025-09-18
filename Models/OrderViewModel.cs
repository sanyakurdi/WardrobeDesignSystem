using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WardrobeDesignSystem.Models
{
    public class OrderViewModel
    {
        public int Id { get; set; } // Добавлено для редактирования

        [Required(ErrorMessage = "Поле Имя клиента обязательно")]
        public string ClientName { get; set; }

        [Required(ErrorMessage = "Поле Телефон клиента обязательно")]
        [RegularExpression(@"^8\(\d{3}\)\d{3}-\d{2}-\d{2}$", ErrorMessage = "Телефон должен быть в формате 8(XXX)XXX-XX-XX")]
        public string ClientPhone { get; set; }

        public int[] SelectedWardrobeIds { get; set; } = new int[0]; // Необязательное поле

        public List<SelectListItem> AvailableWardrobes { get; set; } = new List<SelectListItem>();
    }
}