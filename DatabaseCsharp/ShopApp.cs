using DatabaseCsharp;

internal class ShopApp
{
    private readonly ShopDbContext dbContext;

    public ShopApp(ShopDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    internal void Init()
    {
        dbContext.Database.EnsureCreated();
        if (dbContext.Products.Count() == 0)
        {
            dbContext.Products.AddRange(
                new Product { Name = "Produkt 1", Description = "Beskrivning 1", Price = 100.00m },
                new Product { Name = "Produkt 2", Description = "Beskrivning 2", Price = 200.00m },
                new Product { Name = "Produkt 3", Description = "Beskrivning 3", Price = 300.00m }
            );
            dbContext.SaveChanges();
        }
    }

    internal void RunMenu()
    {
        bool exit = false;

        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("===== Välkommen till ShopApp =====\n");
            Console.WriteLine("Produkter:");
            foreach (var product in dbContext.Products)
            {
                Console.WriteLine($"Id: {product.Id}, Name: {product.Name}, Description: {product.Description}, Price: {product.Price:C}");
            }

            Console.WriteLine("\nMeny:");
            Console.WriteLine("1. Visa produkter igen");
            Console.WriteLine("Q. Avsluta");
            Console.Write("\nVälj ett alternativ: ");

            string choice = Console.ReadLine();

            if (choice?.ToUpper() == "Q")
            {
                exit = true;
            }
        }

        Console.WriteLine("\nTack för att du använde ShopApp! Tryck Enter för att avsluta...");
        Console.ReadLine(); // Väntar på Enter innan programmet stängs
    }
}
