using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WardrobeDesignSystem.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Поле Имя клиента обязательно")]
        public string ClientName { get; set; }

        [Required(ErrorMessage = "Поле Телефон клиента обязательно")]
        [RegularExpression(@"^8\(\d{3}\)\d{3}-\d{2}-\d{2}$", ErrorMessage = "Телефон должен быть в формате 8(XXX)XXX-XX-XX")]
        public string ClientPhone { get; set; }

        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaymentTime { get; set; }
        public List<Wardrobe> Wardrobes { get; set; } = new List<Wardrobe>(); // Инициализация пустым списком
    }
}