public class RoomServiceModel
{
    public string Name {get; set;}
    public string Description {get; set;}
    public int Quantity {get; set;}
    public double Price {get; set;}
    public bool AllowQuantity {get; set;} = true;

    public RoomServiceModel(string name, string description , int quantity, double price, bool allowQuantity = true)
    {
        Name = name;
        Description = description;
        Quantity = quantity;
        Price = price;
        AllowQuantity = allowQuantity;
    }

    public RoomServiceModel() { }
    
}