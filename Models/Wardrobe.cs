using System.ComponentModel.DataAnnotations;

namespace WardrobeDesignSystem.Models
{
    public class Wardrobe
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ширина обязательна.")]
        [Range(30, 500, ErrorMessage = "Ширина должна быть от 30 до 500 см.")]
        public double Width { get; set; }

        [Required(ErrorMessage = "Высота обязательна.")]
        [Range(100, 350, ErrorMessage = "Высота должна быть от 100 до 350 см.")]
        public double Height { get; set; }

        [Required(ErrorMessage = "Глубина обязательна.")]
        [Range(30, 100, ErrorMessage = "Глубина должна быть от 30 до 100 см.")]
        public double Depth { get; set; }

        public bool HasFloor { get; set; }
        public bool HasCeiling { get; set; }
        public bool HasBackWall { get; set; }
        public bool HasMezzanine { get; set; }

        [Required(ErrorMessage = "Укажите количество дверей.")]
        [Range(1, 10, ErrorMessage = "Количество дверей должно быть от 1 до 10.")]
        public int DoorCount { get; set; }

        [Required(ErrorMessage = "Материал обязателен.")]
        public string Material { get; set; }

        [Required(ErrorMessage = "Цвет обязателен.")]
        public string Color { get; set; }

        public bool HasInternalLighting { get; set; }
        public bool HasClothingRod { get; set; }
        public bool HasMirror { get; set; }
        public bool HasBuiltInSocket { get; set; }
        public bool HasPullOutIroningBoard { get; set; }

        public decimal TotalCost { get; set; }
        public int? OrderId { get; set; }
        public Order? Order { get; set; }
    }
}