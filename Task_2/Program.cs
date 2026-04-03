using System;
using System.Collections.Generic;



class Product
{
    public string Name { get; set; }       
    public string Category { get; set; }   
    public double Price { get; set; }      
    public int Stock { get; set; }         


    public Product(string name, string category, double price, int stock)
    {
        Name = name;
        Category = category;
        Price = price;
        Stock = stock;
    }
}

class Program
{
    
    static List<Product> GetProducts()
    {
       
        return new List<Product>
        {
            new Product("Laptop",       "Electronics", 1200, 15),
            new Product("Phone",        "Electronics",  800, 30),
            new Product("T-Shirt",      "Clothing",      25, 100),
            new Product("Jeans",        "Clothing",      60,  50),
            new Product("Headphones",   "Electronics",   45,  10),
            new Product("Jacket",       "Clothing",     120,   5),
            new Product("Tablet",       "Electronics",  350,   0),  
            new Product("Sneakers",     "Clothing",      90,  25),
        };
    }

    static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
    {
        List<Product> result = new List<Product>(); 

        foreach (Product p in products)             
        {
            if (filter(p))                          
            {
                result.Add(p);                      
            }
        }

        return result; 
    }

    
    static void PrintReport(List<Product> products, Action<Product> action)
    {
        foreach (Product p in products) 
        {
            action(p); 
        }
    }

    
    static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
    {
        List<string> result = new List<string>();
                                                 
        foreach (Product p in products)          
        {                                        
            result.Add(transform(p));            
        }

        return result; 
    }

   
    static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
    {
        List<Product> result = new List<Product>();

        foreach (Product p in products)            
        {
            if (condition(p))                      
            {
                result.Add(p);                     
            }
        }

        return result; 
    }

   
   
   
    static void Main(string[] args)
    {
        List<Product> products = GetProducts(); 

        
        Console.WriteLine("===== Task 01: Smart Product Search =====\n");

        
        List<Product> electronics = SearchProducts(products, p => p.Category == "Electronics");
        Console.WriteLine("--- Electronics ---");
        foreach (Product p in electronics)
            Console.WriteLine($"  {p.Name} - ${p.Price}"); 

       
        List<Product> cheapProducts = SearchProducts(products, p => p.Price < 50);
        Console.WriteLine("\n--- Products cheaper than $50 ---");
        foreach (Product p in cheapProducts)
            Console.WriteLine($"  {p.Name} - ${p.Price}");

        
        List<Product> inStock = SearchProducts(products, p => p.Stock > 0);
        Console.WriteLine("\n--- Products in Stock ---");
        foreach (Product p in inStock)
            Console.WriteLine($"  {p.Name} - Stock: {p.Stock}");

       
        List<Product> clothingUnder100 = SearchProducts(products, p => p.Category == "Clothing" && p.Price < 100);
        Console.WriteLine("\n--- Clothing under $100 ---");
        foreach (Product p in clothingUnder100)
            Console.WriteLine($"  {p.Name} - ${p.Price}");

       
        Console.WriteLine("\n===== Task 03.1: Print Reports =====\n");

        
        Console.WriteLine("-- Short Report --");
        PrintReport(products, p => Console.WriteLine($"  {p.Name} - ${p.Price}"));

       
        Console.WriteLine("\n-- Detailed Report --");
        PrintReport(products, p => Console.WriteLine($"  [{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

        
        Console.WriteLine("\n===== Task 03.2: Transform Products =====\n");

        
        List<string> summaries = TransformProducts(products, p => $"{p.Name} (${p.Price})");
        Console.WriteLine("-- Summary List --");
        foreach (string s in summaries)
            Console.WriteLine($"  {s}");

       
        List<string> priceLabels = TransformProducts(products, p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
        Console.WriteLine("\n-- Price Labels --");
        foreach (string s in priceLabels)
            Console.WriteLine($"  {s}");

        
        Console.WriteLine("\n===== Task 03.3: Filter Products =====\n");

        
        List<Product> lowStock = FilterProducts(products, p => p.Stock < 20);
        Console.WriteLine("-- Low Stock Alert --");
        foreach (Product p in lowStock)
            Console.WriteLine($"  [LOW STOCK] {p.Name}: only {p.Stock} left!");
    }
}