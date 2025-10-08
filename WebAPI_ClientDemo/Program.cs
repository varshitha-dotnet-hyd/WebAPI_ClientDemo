using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI_ClientDemo
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Base URL of the ASP.NET Core Web API
            string apiBaseUrl = "http://localhost:5057/api/Products";

            HttpClient client = new HttpClient();
            try
            {
                Console.WriteLine("Fetching products from the Web API...");

                // Make an HTTP GET request
                List<Product> products = await client.GetFromJsonAsync<List<Product>>(apiBaseUrl);

                if (products != null && products.Count > 0)
                {
                    //Console.WriteLine("List of Products from SQL Server Products Table:");
                    Console.WriteLine("List of Products from Products Collection:");
                    foreach (var product in products)
                    {
                        Console.WriteLine("Product ID:" + product.Id + ",  Name:" + product.Name + "  Price:" + product.Price);
                    }
                }
                else
                {
                    Console.WriteLine("No products found.");
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine("Exception from API:" + e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("Unknown Exception Occurred..!!:" + e.Message);
            }
        }
    }
}
