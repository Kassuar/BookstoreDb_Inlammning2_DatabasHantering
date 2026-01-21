using BookstoreDb.Models;
using System;
using System.Threading.Tasks;






namespace BookstoreDb
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var context = new BookStoreContext();
            var dbService = new DbService(context);


            while (true)
            {
                Console.WriteLine("Welcome to my BookStore managment system");
                Console.WriteLine("1. View Stock");
                Console.WriteLine("2. Remove book");
                Console.WriteLine("3. Add book");
                Console.WriteLine("4  Exit to main Menu");


                string choice = Console.ReadLine()!;

                switch (choice)
                {
                    case "1":
                        await ViewStock(dbService);

                        break;

                    case "2":

                        await RemoveBook(dbService);
                        break;

                    case "3":
                        await AddBook(dbService);
                        break;

                    case "4":

                        break;

                    default:
                        Console.WriteLine("Invalid choice, please try again.");
                        break;
                }

            }

            static async Task ViewStock(DbService dbService)
            {

                var stocks = await dbService.GetAllStocks();
                foreach (var stock in stocks)
                {
                    Console.WriteLine($"Shop ID: {stock.ShopId}, Book ISBN: {stock.Isbn}, Quantity: {stock.Quantity}, Book Title: {stock.IsbnNavigation.Title}");
                }
            }



            static async Task RemoveBook(DbService dbService)
            {
                Console.Write("Enter shop ID 1-3: ");
                if (!int.TryParse(Console.ReadLine(), out int storeId))
                {

                    Console.WriteLine("Invalid shop ID.");
                    return;

                }


                var titles = await dbService.GetBookTitlesInShop(storeId);

                if (!titles.Any())
                {
                    Console.WriteLine("No books in this shop.");
                    return;
                }

                Console.WriteLine("\nBooks in shop:");
                for (int i = 0; i < titles.Count; i++)
                    Console.WriteLine($"{i + 1}. {titles[i]}");

                Console.Write("Choose book to remove (number): ");
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid choice.");
                    return;
                }

                await dbService.RemoveBookFromShopByIndex(storeId, choice - 1);
                Console.WriteLine("Book removed.");



            }

            static async Task AddBook(DbService dbService)
            {
                Console.Write("Enter Shop ID 1-3: ");
                if (!int.TryParse(Console.ReadLine(), out int shopId))
                    return;

                var books = await dbService.GetAllBooks();
                if (!books.Any())
                {
                    Console.WriteLine("No books available.");
                    return;
                }

                Console.WriteLine("Choose book:");
                for (int i = 0; i < books.Count; i++)
                    Console.WriteLine($"{i + 1}. {books[i].Title}");

                if (!int.TryParse(Console.ReadLine(), out int bookChoice))
                    return;

                Console.Write("Enter quantity: ");
                if (!int.TryParse(Console.ReadLine(), out int quantity))
                    return;

                await dbService.AddBookToShop(
                    shopId,
                    bookChoice - 1,
                    quantity
                );

                Console.WriteLine("Book added successfully.");
            }


        }
    }
}


