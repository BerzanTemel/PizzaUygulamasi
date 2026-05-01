namespace PizzaSiparis.Client.Models
{
    public enum PizzaSizeEnum
    {
        Kucuk,
        Orta,
        Buyuk
    }

    public class PizzaSize
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public decimal Multiplier { get; set; } // 1.0, 1.2, 1.5 gibi
    }


    public static class PizzaSizeExtensions
    {
        public static string Display(this PizzaSizeEnum size)
        {
            return size switch
            {
                PizzaSizeEnum.Kucuk => "Küçük",
                PizzaSizeEnum.Orta => "Orta",
                PizzaSizeEnum.Buyuk => "Büyük",
                _ => size.ToString()
            };
        }
    }
}
