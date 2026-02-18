using System;
using System.Collections.Generic;
using System.Linq;
class Program
{
    public static List<Order> orderDetails = new List<Order>();


}
class OrderItem
{
    public string	ProductName{get; set;}
    public double	Price{get; set;}
    public int	Quantity{get; set;}

}

public class InvalidQuantityException : Exception
{
    public InvalidQuantityException(string message): base(message){}
}

class Order
{
    
    public string	OrderId{get; set;}
    public List<OrderItem>	Items{get;set;}

    public double CalculateOrderTotal()
    {
        double total = 0;

        foreach(var item in Items)
        {
            total = item.Price * item.Quantity;
        }

        return total;
    }
    

}

class OrderUtility
{
    private List<OrderItem> _OrderItems;
    public OrderItems(List<OrderItem> orderItems)
    {
       _OrderItems = orderItems ;
    }
    public double GetTotalRevenue()
    {
        return _OrderItems.Sum(o => o.CalculateTotalOrder());
    }
    public string GetMostSoldProduct()
    {
        
    }
    public List<Order> GetHighValueOrders(double amount)
    {
        return _OrderItems.Where(o => o.CalculateTotalOrder() > amount).ToList();
    }
}

