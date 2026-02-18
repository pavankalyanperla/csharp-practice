// using System;
// using System.Collections.Generic;
// using System.Linq;


// class Jewellery
// {
//     public string Id{get; set;}
//     public string Type{get; set;}
//     public string Material{get; set;}
//     public int Price{get; set;}
// }
// class JewelleryUtility
// {
//     public Dictionary<string, string> GetJewelleryDetails(string id)
//     {
//     //This method is used to get the jewellery details from the dictionary jewelleryDetails based on theid passed as an argument.
//     //If the id is available in thejewelleryDetails, then concatenate type and material using underscore  then add the id and this as a dictionary, and return it.
//     //Format : <Jewellery id, Type_Material> If the id is not available in that dictionary, then return anempty dictionary.
//         Dictionary<string, string> result = new Dictionary<string, string>();
//         foreach(var item in Program.JewelleryDetails)
//         {
//             if (item.Value.Id == id)
//             {
//                 string typeMaterial = item.Value.Type + "_" + item.Value.Material;
//                 result.Add(item.Key.ToString(), typeMaterial);
//                 return result;
//             } 
//         }
//             return result;
//     }
    

//     public Dictionary<string, Jewellery> UpdateJewelleryPrice(string id, int price)
//     {
//         //This method is used to update the price of the jewellery based on the id passed as an argument.
//         //If the id is available in the jewelleryDetails ,then update the price, store the updated details in the dictionary, and return it.
//         //If the id is not available in that dictionary, then return an empty dictionary.
            
//         Dictionary<string, Jewellery> result = new Dictionary<string, Jewellery>();
//         foreach(var item in Program.JewelleryDetails)
//         {
//            if (item.Value.Id == id)
//             {
//                 item.Value.Price = price;
//                 result.Add(id, item.Value);
//                 return result;
//             }
//         }

//         return result; 
//     }
       
    
// }
// public class Program
// {
//     public static  Dictionary<int, Jewellery> JewelleryDetails  = new Dictionary<int, Jewellery>();

//     public static void Main(string[] args)
//     {
//         JewelleryDetails.Add(1, new Jewellery { Id = "JW01", Type = "Bracelet", Material = "Silver", Price = 5000 });
//         JewelleryDetails.Add(2, new Jewellery { Id = "JW02", Type = "Ring", Material = "Gold", Price = 7000 });
//         JewelleryDetails.Add(3, new Jewellery { Id = "JW03", Type = "Necklace", Material = "Gold", Price = 9000 });

//         JewelleryUtility utility = new JewelleryUtility();

//         while (true)
//         {
//             Console.WriteLine("1. Get Jewellery Details");
//             Console.WriteLine("2. Update Price");
//             Console.WriteLine("3. Exit");

//             Console.WriteLine("Enter your choice");
//             int choice = Convert.ToInt32(Console.ReadLine());

//             if (choice == 1)
//             {
//                 Console.WriteLine("Enter the jewellery id");
//                 string id = Console.ReadLine();

//                 var result = utility.GetJewelleryDetails(id);

//                 if (result.Count == 0)
//                 {
//                     Console.WriteLine("Jewellery id not found");
//                 }
//                 else
//                 {
//                     foreach (var item in result)
//                     {
//                         Console.WriteLine(item.Key + "   " + item.Value);
//                     }
//                 }
//             }
//             else if (choice == 2)
//             {
//                 Console.WriteLine("Enter the jewellery id");
//                 string id = Console.ReadLine();

//                 Console.WriteLine("Enter the price to be updated");
//                 int price = Convert.ToInt32(Console.ReadLine());

//                 var result = utility.UpdateJewelleryPrice(id, price);

//                 if (result.Count == 0)
//                 {
//                     Console.WriteLine("Jewellery id not found");
//                 }
//                 else
//                 {
//                     foreach (var item in result)
//                     {
//                         Console.WriteLine("Id : " + item.Value.Id +
//                                           ",    Type : " + item.Value.Type +
//                                           ",    Material : " + item.Value.Material +
//                                           ",    Price : " + item.Value.Price);
//                     }
//                 }
//             }
//             else if (choice == 3)
//             {
//                 Console.WriteLine("Thank you");
//                 break;
//             }
//         }
//     }
// }
