using System;
using System.Collections.Generic;

class Program
{
    public static Dictionary<int, Product> productDetails = new Dictionary<int, Product>();

    public static void Main()
    {
        try
        {
            Console.WriteLine("Enter the number of items:");
            if (!int.TryParse(Console.ReadLine(), out int items)) return;
            for(int i = 0 ; i<= items; i++)
            {
                string input = Console.ReadLine();
                string[] parts = input.Split(" ");

                if(parts.Length < 3) continue;

                string ProdName = parts[0];
                double ProdPrice = double.Parse(parts[1]);
                int ProdStock = int.Parse(parts[2]);

                if(ProdStock < 0)
                {
                    throw new InvalidStockException("invalid stock value");
                }

                productDetails.Add(i, new Product{
                    ProductId = i,
                    Name = ProdName,
                    Price = ProdPrice,
                    Stock = ProdStock
                });
                
            }
            ProductUtility productUtility = new ProductUtility(productDetails);
            Console.WriteLine("Out Of Stock: ");
            
            var outOfStock = productUtility.GetOutOfStockProducts();
            Console.Write("\nOut of Stock: ");
            Console.WriteLine(string.Join(", ", outOfStock.Select(p => p.Name)));

            var topExpensive = productUtility.GetTopExpensiveProducts(2);
            Console.Write("Top 2 Expensive: ");
            Console.WriteLine(string.Join(", ", topExpensive.Select(p => p.Name)));



        }
        catch(InvalidStockException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch(Exception ex)
        {
            Console.WriteLine("Error: {0}", ex.Message);
        }
    }
}

class Product
{
    public int	ProductId{get; set;}
    public string	Name{get; set;}
    public double	Price{get; set;}
    public int	Stock{get; set;}
}

public class InvalidStockException : Exception
{
    public InvalidStockException(string message): base(message){}
}

class ProductUtility
{
    private Dictionary<int, Product> _products;

    public ProductUtility(Dictionary<int, Product> products)
    {
        _products = products;
    }
    public List<Product> GetOutOfStockProducts()
    {
        List<Product> OutOfStockProd = new List<Product>();
        foreach(var prod in _products)
        {
            if(prod.Value.Stock == 0)
            {
                OutOfStockProd.Add(prod.Value);
            }
        }

        return OutOfStockProd;
    }

    public List<Product> GetTopExpensiveProducts(int count)
    {
        return _products.Values.OrderByDescending(e => e.Price).Take(count).ToList();
    }

    public Dictionary<int, Product> UpdateStock(int productId, int stock)
    {
        if (!_products.ContainsKey(productId))
        {
            return new Dictionary<int, Product>();
        }
        if(stock < 0)
        {
            throw new InvalidStockException("Invalid stock value");
        }
        
        _products[productId].Stock = stock;
        return _products;
    }

}
