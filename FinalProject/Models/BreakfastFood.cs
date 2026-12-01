namespace FinalProject.Models
{
    public class BreakfastFood
    {
        public int Id { get; set; }
        public string FoodName { get; set; } = "";
        public string Type { get; set; } = "";
        public int Calories { get; set; }
        public bool IsSweet { get; set; }
    }
}
