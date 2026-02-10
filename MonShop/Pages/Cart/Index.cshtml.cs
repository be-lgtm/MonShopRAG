using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MonShop.Data;
using MonShop.Models;
using MonShop.Helpers;  // 

namespace MonShop.Pages.Cart
{
    public class IndexModel : PageModel 
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<CartItem> CartItems { get; set; } = new List<CartItem>();
        public decimal Total { get; set; }

        public async Task OnGetAsync()
        {
            // ? Utiliser le helper
            string sessionId = SessionHelper.GetOrCreateSessionId(HttpContext);

            CartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.SessionId == sessionId)
                .ToListAsync();

            Total = CartItems.Sum(c => c.Product.Price * c.Quantity);
        }

        public async Task<IActionResult> OnPostIncreaseAsync(int id)
        {
            var item = await _context.CartItems.Include(c => c.Product).FirstOrDefaultAsync(c => c.Id == id);

            if (item != null && item.Product.Stock > 0)
            {
                item.Quantity++;
                item.Product.Stock--;
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDecreaseAsync(int id)
        {
            var item = await _context.CartItems.Include(c => c.Product).FirstOrDefaultAsync(c => c.Id == id);

            if (item != null)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                    item.Product.Stock++;
                }
                else
                {
                    item.Product.Stock += item.Quantity;
                    _context.CartItems.Remove(item);
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRemoveAsync(int id)
        {
            var item = await _context.CartItems.Include(c => c.Product).FirstOrDefaultAsync(c => c.Id == id);

            if (item != null)
            {
                item.Product.Stock += item.Quantity;
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostClearAsync()
        {
            // ? Utiliser le helper
            string sessionId = SessionHelper.GetOrCreateSessionId(HttpContext);
            var items = await _context.CartItems.Include(c => c.Product).Where(c => c.SessionId == sessionId).ToListAsync();

            foreach (var item in items)
            {
                item.Product.Stock += item.Quantity;
            }

            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}