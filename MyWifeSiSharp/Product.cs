namespace MyWifeSiSharp;

public class Product
{
    public string Name { get; set; }

    public double Price { get; set; }

    public int Quantity { get; set; }

    public double LineCost => Price * Quantity;

    public double ClaculateLineCost()
    {
        return Price * Quantity;
    }

    public override string ToString()
    {
        return $"Ad : {Name}, Birim Fiyatı :{Price} TL Adet : {Quantity} Satır Tutarı : {LineCost}";
    }
}
