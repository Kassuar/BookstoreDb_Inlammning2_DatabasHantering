using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using static BookstoreDb.Models.Stock;
using static BookstoreDb.Models.Shop;

namespace BookstoreDb.Models
{
    public class DbService
    {
        private readonly BookStoreContext _context;

        public DbService(BookStoreContext context)
        {
            _context = context;
        }



        public async Task<List<Stock>> GetAllStocks()
        {
            return await _context.Stocks
                           .Include(s => s.IsbnNavigation)
                           .ToListAsync();
        }





        public async Task<List<string>> GetBookTitlesInShop(int storeId)
        {
            return await _context.Stocks
                .Where(s => s.ShopId == storeId)
                .Select(s => s.IsbnNavigation.Title)
                .ToListAsync();
        }

        public async Task RemoveBookFromShopByIndex(int storeId, int index)
        {
            var stocks = await _context.Stocks
                .Where(s => s.ShopId == storeId)
                .Include(s => s.IsbnNavigation)
                .ToListAsync();

            if (!stocks.Any())
                throw new Exception("No books found in this shop.");

            if (index < 0 || index >= stocks.Count)
                throw new Exception("Invalid selection.");

            _context.Stocks.Remove(stocks[index]);
            await _context.SaveChangesAsync();
        }



        public async Task<List<Book>> GetAllBooks()
        {
            return await _context.Books
                .AsNoTracking()
                .OrderBy(b => b.Title)
                .ToListAsync();
        }

        public async Task AddBookToShop(int shopId, int bookIndex, int quantity)
        {
            if (quantity <= 0)
                throw new Exception("Quantity must be greater than zero.");

            bool shopExists = await _context.Shops
                .AnyAsync(s => s.ShopId == shopId);

            if (!shopExists)
                throw new Exception("Shop ID does not exist.");

            var books = await GetAllBooks();

            if (bookIndex < 0 || bookIndex >= books.Count)
                throw new Exception("Invalid book selection.");

            var book = books[bookIndex];

            var stock = await _context.Stocks
                .FirstOrDefaultAsync(s => s.ShopId == shopId && s.Isbn == book.Isbn);

            if (stock == null)
            {
                _context.Stocks.Add(new Stock
                {
                    ShopId = shopId,
                    Isbn = book.Isbn,
                    Quantity = quantity
                });
            }
            else
            {
                stock.Quantity += quantity;
            }

            await _context.SaveChangesAsync();








        }
    }
}




