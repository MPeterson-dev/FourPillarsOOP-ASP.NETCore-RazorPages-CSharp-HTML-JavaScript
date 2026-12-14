namespace OOP_Four_Pillars.Models
{
    public class Restaurant
    {
        private readonly string[] _menu = { "Cheeseburger", "Fries" };

        public string OrderFood(string item)
        {
            if(!Array.Exists(_menu, menuItem => 
            string.Equals(menuItem, item, StringComparison.OrdinalIgnoreCase)))
            {
                return "That item is not on the menu.";
            }
            return $"Order accepted: {item}.";
        }
    }
}
