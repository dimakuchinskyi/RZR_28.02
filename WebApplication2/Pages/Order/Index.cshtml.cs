using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication2.Models;

namespace WebApplication2.Pages.Order
{
    public class IndexModel : PageModel
    {
        // Используем полное имя типа, чтобы избежать конфликта с пространством имен "Order"
        public List<WebApplication2.Models.Order> Orders { get; set; } = new List<WebApplication2.Models.Order>();

        public void OnGet()
        {
            // Создаём тестовые данные вручную
            Orders = new List<WebApplication2.Models.Order>
            {
                new WebApplication2.Models.Order { Id = 1, CustomerName = "Alice", TotalAmount = 123.45m },
                new WebApplication2.Models.Order { Id = 2, CustomerName = "Bob", TotalAmount = 67.89m },
                new WebApplication2.Models.Order { Id = 3, CustomerName = "Charlie", TotalAmount = 250.00m }
            };
        }
    }
}
