using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication2.Pages.Order
{
    public class DetailsModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Status { get; set; }

        [BindProperty]
        public string? CommentText { get; set; }

        public string? Message { get; set; }

        public void OnGet(int id, string? status)
        {
            Id = id;
            Status = status;
        }

        public void OnPost(int id, string? commentText)
        {
            Id = id;
            CommentText = commentText;
            Message = $"Received POST: id={Id}, commentText='{CommentText ?? "(null)"}'";
        }
    }
}
