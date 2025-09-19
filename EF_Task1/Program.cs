using EF_Task1.Data;
using EF_Task1.Models;

namespace EF_Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext db = new ApplicationDbContext();
            /* Add Categories */
            var category1 = new Category()
            {
                Name = "Category 1"
            };
            db.Categories.Add(category1);

            var category2 = new Category()
            {
                Name = "Category 2"
            };
            db.Categories.Add(category2);

            /* Add Products */
            var product1 = new Product()
            {
                Name = "Product 1",
                Price = 20.00,
                Description = "This is Product #1",
                Rate = 20
            };
            db.Products.Add(product1);

            var product2 = new Product()
            {
                Name = "Product 2",
                Price = 15.50,
                Description = "This is Product #2"
            };
            db.Products.Add(product2);
            db.SaveChanges();
        }
    }
}
