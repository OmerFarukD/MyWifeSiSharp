//Kaç satır gireceği sorulsun.


using MyWifeSiSharp;

Console.WriteLine("Kaç satır Ürün girmek istersiniz.");
int adet = Convert.ToInt32(Console.ReadLine());

List<Product> products = new();

// Ürün bilgilerini al.

for (int i = 0; i<adet; i++)
{
    Console.WriteLine($"{i+1}. Ürün adını giriniz : ");
    string name = Console.ReadLine();

    Console.WriteLine($"{i + 1}. Ürün Fiyatını giriniz.");
    double price = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine($"{i + 1}. Ürün Adet giriniz.");
    int quantity = Convert.ToInt32(Console.ReadLine());


    Product product = new Product()
    {
        Name = name,
        Price = price,
        Quantity = quantity
    };
    products.Add(product);
}
Console.WriteLine("---------------Girilen Ürünler---------------");
foreach (Product p in products )
{
    Console.WriteLine(p);
}

Console.WriteLine("---------------ÖZET---------------");
double sumLineCost = products.Sum(p=> p.LineCost);
double kdv = sumLineCost * 1.2;
double nonKdv = kdv - sumLineCost;

Console.WriteLine($"Ara toplam : {sumLineCost} TL");
Console.WriteLine($"KDV (%20) : {nonKdv} TL");
Console.WriteLine($"Genel Toplam {kdv} TL");

Console.WriteLine("---------------En ler---------------");
Product MaxLineCost = products.MaxBy(p=> p.LineCost);
Product MaxQuantity = products.MaxBy(p => p.Quantity);

Console.WriteLine("En pahalı Satır : ");
Console.WriteLine(MaxLineCost);

Console.WriteLine("En çok adetli Satır : ");
Console.WriteLine(MaxQuantity);

Console.WriteLine("--------------- Satır Tutarına göre azalan Sıralama---------------");
List<Product> sorted = products.OrderByDescending(p=>p.LineCost).ToList();
sorted.ForEach(p=> Console.WriteLine(p));
