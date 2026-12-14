namespace Penne
{
    public class FoodItem
    {
        public int Id { get; }
        public string Name { get; }
        public decimal Price { get; }

        public FoodItem(int id, string name, decimal price)
        {
            Id = id;
            Name = name;
            Price = price;
        }
    }
}
