using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mini_Shop.Models;

namespace Mini_Shop.Controllers;

public class ProductsController : Controller
{
    private List<Product> products = new List<Product>
    {
        new Product{Id = 1 , Name = "Product 1" , Price = 10.99m , Category = "Category A" , Description = "This product is resposible for Higlighting"},
        new Product{Id = 2 , Name = "Product 2" , Price = 12.99m , Category = "Category B" , Description = "This product is resposible for Managing"},
        new Product{Id = 3 , Name = "Product 3" , Price = 9.99m , Category = "Category A" , Description = "This product is resposible for Decorating"},
        new Product{Id = 4 , Name = "Product 4" , Price = 10.5m , Category = "Category C" , Description = "This product is resposible for Reflecting"},
        new Product{Id = 5 , Name = "Product 5" , Price = 100.19m , Category = "Category C" , Description = "This product is resposible for Diving"}
    };
    public IActionResult Index(string? search)
    {
        var matched_products = products;
        if(search != null)
        {
            matched_products = products.FindAll(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));

        }
        return View(matched_products);
    }

    public IActionResult Details(int id)
    {
        var product = products.Find(p => p.Id == id) ;
        if(product == null)return NotFound();
        return View(product) ;
    }

    public IActionResult SearchByCategory(string? category)
    {
        var matched_categories = products;
        if(category != null)
        {
            matched_categories = products.FindAll(p => p.Category.Contains(category , StringComparison.OrdinalIgnoreCase));
        }
        return View(matched_categories);
    }
    
}
