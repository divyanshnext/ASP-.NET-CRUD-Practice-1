using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practice.Models.Data;
using Practice.Models.Data.Dto;

namespace Practice.Controllers
{
    [Authorize]
    public class DashboardController(AppDbContext context) : Controller
    {
        public IActionResult Index()
        {
            var list = context.Products.Select(x=> new ProductDto { Id = x.Id, Color = x.Color, Description = x.Description, Price = x.Price, ProductName = x.ProductName}).ToList();
            return View(list); 
        }

        public IActionResult ProductForm() => View();

        public IActionResult UpdateProductForm(int id)
        {
            var data = context.Products.Select(x=>new ProductDto { Id = x.Id, ProductName = x.ProductName, Color=x.Color, Description=x.Description, Price=x.Price}).FirstOrDefault(x => x.Id == id);
            return View(data);
        }
        public async Task<IActionResult> CreateProduct(ProductDto dto)
        {
            if(dto == null)
            {
                ViewBag.ErrorMessage = "Please! Fill all the details";
                return View("ProductForm");
            }

            context.Products.Add(new Models.Product
            {
                Price = dto.Price,
                Description = dto.Description,
                ProductName = dto.ProductName,
                Color = dto.Color
            });

            await context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        

        public async Task<IActionResult> DeleteProduct(int productid)
        {
            var product = await context.Products.FirstOrDefaultAsync(x=> x.Id == productid);
            context.Products.Remove(product);
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> UpdateProduct(ProductDto dto)
        {
            if (dto == null)
            {
                ViewBag.ErrorMessage = "Please fill All the details";
                return View("UpdateProductForm");
            }

            var data = context.Products.FirstOrDefault(x => x.Id == dto.Id);
            data.Price = dto.Price;
            data.ProductName = dto.ProductName;
            data.Color = dto.Color;
            data.Description = dto.Description;

            context.Products.Update(data);
            await context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
