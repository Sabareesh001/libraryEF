using library.Contexts;
using library.Models;
using library.Models.Enums;
using library.Repositories;
using library.Services;
using library.Seeders;
using Microsoft.EntityFrameworkCore;
using Npgsql;

// Setup
var connectionString = "Host=localhost;Database=library;Username=postgres;Password=root";

var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
dataSourceBuilder.EnableUnmappedTypes();
dataSourceBuilder.MapEnum<BorrowingStatus>("borrowing_status");
dataSourceBuilder.MapEnum<BookCopyStatus>("book_copy_status");
dataSourceBuilder.MapEnum<MembershipStatus>("membership_status");
dataSourceBuilder.MapEnum<FineStatus>("fine_status");

var dataSource = dataSourceBuilder.Build();
var options = new DbContextOptionsBuilder<LibraryContext>()
    .UseNpgsql(dataSource, o =>
    {
        o.MapEnum<BorrowingStatus>("borrowing_status");
        o.MapEnum<BookCopyStatus>("book_copy_status");
        o.MapEnum<MembershipStatus>("membership_status");
        o.MapEnum<FineStatus>("fine_status");
    })
    .Options;

var context = new LibraryContext(options);
await context.Database.MigrateAsync();

// Seed initial data
var membershipSeeder = new MembershipSeeder(context);
await membershipSeeder.SeedAsync();

var bookCategorySeeder = new BookCategorySeeder(context);
await bookCategorySeeder.SeedAsync();

// Initialize repositories
var memberRepository = new MemberRepository(context);
var bookRepository = new BookRepository(context);
var bookCopyRepository = new BookCopyRepository(context);
var bookCategoryRepository = new BookCategoryRepository(context);
var membershipRepository = new MembershipRepository(context);
var borrowingRepository = new BorrowingRepository(context);
var returnRepository = new ReturnRepository(context);
var fineRepository = new FineRepository(context);

// Initialize services
var validationService = new ValidationService(memberRepository, bookRepository, bookCopyRepository, borrowingRepository, fineRepository);
var crudService = new CrudService(memberRepository, bookRepository, bookCopyRepository, bookCategoryRepository, membershipRepository);
var borrowingService = new BorrowingService(context, borrowingRepository, bookCopyRepository, validationService);
var returnService = new ReturnService(context, returnRepository, borrowingRepository, fineRepository, bookCopyRepository);
var reportingService = new ReportingService(memberRepository, bookRepository, borrowingRepository, returnRepository, fineRepository, bookCopyRepository);
var storedFunctionService = new StoredFunctionService(context);

bool running = true;

while (running)
{
    Console.Clear();
    Console.WriteLine("========== LIBRARY MANAGEMENT SYSTEM ==========\n");
    Console.WriteLine("1. Member Management");
    Console.WriteLine("2. Book Management");
    Console.WriteLine("3. Borrow Book");
    Console.WriteLine("4. Return Book");
    Console.WriteLine("5. Fine Management");
    Console.WriteLine("6. Reports");
    Console.WriteLine("7. Exit");
    Console.WriteLine("________________\n");
    Console.Write("Enter your choice (1-7): ");
    
    string? choice = Console.ReadLine();
    
    try
    {
        switch (choice)
        {
            case "1":
                await MemberManagement();
                break;
            case "2":
                await BookManagement();
                break;
            case "3":
                await BorrowBook();
                break;
            case "4":
                await ReturnBook();
                break;
            case "5":
                await FineManagement();
                break;
            case "6":
                await Reports();
                break;
            case "7":
                running = false;
                Console.WriteLine("\nThank you for using Library Management System. Goodbye!");
                break;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                System.Threading.Thread.Sleep(2000);
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n❌ Error: {ex.Message}");
        if (ex.InnerException != null)
            Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }
}

// ==================== MEMBER MANAGEMENT ====================
async Task MemberManagement()
{
    bool memberMenuRunning = true;
    
    while (memberMenuRunning)
    {
        Console.Clear();
        Console.WriteLine("========== MEMBER MANAGEMENT ==========\n");
        Console.WriteLine("1. Add Member");
        Console.WriteLine("2. View All Members");
        Console.WriteLine("3. Search Member");
        Console.WriteLine("4. View Member Details");
        Console.WriteLine("5. Back to Main Menu");
        Console.WriteLine("________________\n");
        Console.Write("Enter your choice (1-5): ");
        
        string? choice = Console.ReadLine();
        
        switch (choice)
        {
            case "1":
                await AddMember();
                break;
            case "2":
                await ViewAllMembers();
                break;
            case "3":
                await SearchMember();
                break;
            case "4":
                await ViewMemberDetails();
                break;
            case "5":
                memberMenuRunning = false;
                break;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                System.Threading.Thread.Sleep(2000);
                break;
        }
    }
}

async Task AddMember()
{
    Console.Clear();
    Console.WriteLine("========== ADD MEMBER ==========\n");
    
    Console.Write("Enter member name: ");
    string? name = Console.ReadLine();
    
    Console.Write("Enter email: ");
    string? email = Console.ReadLine();
    
    Console.Write("Enter phone number: ");
    string? phone = Console.ReadLine();
    
    Console.WriteLine("\nAvailable Memberships:");
    var memberships = await membershipRepository.GetAllAsync();
    foreach (var m in memberships)
        Console.WriteLine($"  {m.Id}. {m.Name}");
    
    Console.Write("\nSelect membership ID: ");
    if (int.TryParse(Console.ReadLine(), out int membershipId))
    {
        var member = await crudService.AddMemberAsync(name ?? "", email, phone, membershipId);
        Console.WriteLine($"\n✓ Member added successfully: {member.Name} (ID: {member.Id})");
    }
    else
    {
        Console.WriteLine("Invalid membership ID.");
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

async Task ViewAllMembers()
{
    Console.Clear();
    Console.WriteLine("========== ALL MEMBERS ==========\n");
    
    var members = await memberRepository.GetAllAsync();
    if (members.Count() == 0)
    {
        Console.WriteLine("No members found.");
    }
    else
    {
        foreach (var member in members)
        {
            Console.WriteLine($"ID: {member.Id} | Name: {member.Name} | Email: {member.Email} | Phone: {member.Phone}");
        }
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

async Task SearchMember()
{
    Console.Clear();
    Console.WriteLine("========== SEARCH MEMBER ==========\n");
    
    Console.Write("Enter member name to search: ");
    string? searchTerm = Console.ReadLine();
    
    if (string.IsNullOrEmpty(searchTerm))
    {
        Console.WriteLine("Search term cannot be empty.");
    }
    else
    {
        var results = await crudService.SearchMembersAsync(searchTerm);
        if (results.Count() == 0)
        {
            Console.WriteLine("No members found matching your search.");
        }
        else
        {
            foreach (var member in results)
            {
                Console.WriteLine($"ID: {member.Id} | Name: {member.Name} | Email: {member.Email}");
            }
        }
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

async Task ViewMemberDetails()
{
    Console.Clear();
    Console.WriteLine("========== VIEW MEMBER DETAILS ==========\n");
    
    Console.Write("Enter member ID: ");
    if (int.TryParse(Console.ReadLine(), out int memberId))
    {
        var member = await memberRepository.GetByIdAsync(memberId);
        if (member == null)
        {
            Console.WriteLine("Member not found.");
        }
        else
        {
            Console.WriteLine($"\nName: {member.Name}");
            Console.WriteLine($"Email: {member.Email}");
            Console.WriteLine($"Phone: {member.Phone}");
            Console.WriteLine($"Membership: {member.Membership?.Name}");
            
            // Show active borrowings
            var activeBorrowings = await borrowingService.GetActiveBorrowingsAsync(memberId);
            Console.WriteLine($"\nActive Borrowings: {activeBorrowings.Count()}");
            foreach (var b in activeBorrowings)
            {
                Console.WriteLine($"  - Borrowing ID: {b.Id}, Due: {b.DueDate}");
            }
            
            // Show total fines
            var totalFines = await storedFunctionService.GetMemberTotalFinesAsync(memberId);
            Console.WriteLine($"\nTotal Fines: ₹{totalFines}");
        }
    }
    else
    {
        Console.WriteLine("Invalid member ID.");
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

// ==================== BOOK MANAGEMENT ====================
async Task BookManagement()
{
    bool bookMenuRunning = true;
    
    while (bookMenuRunning)
    {
        Console.Clear();
        Console.WriteLine("========== BOOK MANAGEMENT ==========\n");
        Console.WriteLine("1. Add Book");
        Console.WriteLine("2. View All Books");
        Console.WriteLine("3. Search Book");
        Console.WriteLine("4. Add Book Copy");
        Console.WriteLine("5. View Available Copies");
        Console.WriteLine("6. Back to Main Menu");
        Console.WriteLine("________________\n");
        Console.Write("Enter your choice (1-6): ");
        
        string? choice = Console.ReadLine();
        
        switch (choice)
        {
            case "1":
                await AddBook();
                break;
            case "2":
                await ViewAllBooks();
                break;
            case "3":
                await SearchBook();
                break;
            case "4":
                await AddBookCopy();
                break;
            case "5":
                await ViewAvailableCopies();
                break;
            case "6":
                bookMenuRunning = false;
                break;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                System.Threading.Thread.Sleep(2000);
                break;
        }
    }
}

async Task AddBook()
{
    Console.Clear();
    Console.WriteLine("========== ADD BOOK ==========\n");
    
    Console.Write("Enter book title: ");
    string? title = Console.ReadLine();
    
    Console.Write("Enter author name: ");
    string? author = Console.ReadLine();
    
    Console.Write("Enter ISBN: ");
    string? isbn = Console.ReadLine();
    
    Console.WriteLine("\nAvailable Categories:");
    var categories = await bookCategoryRepository.GetAllAsync();
    foreach (var cat in categories)
        Console.WriteLine($"  {cat.Id}. {cat.Name}");
    
    Console.Write("\nSelect category ID: ");
    if (int.TryParse(Console.ReadLine(), out int categoryId))
    {
        var book = await crudService.AddBookAsync(title ?? "", author ?? "", isbn ?? "", categoryId);
        Console.WriteLine($"\n✓ Book added successfully: {book.Title} (ID: {book.Id})");
    }
    else
    {
        Console.WriteLine("Invalid category ID.");
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

async Task ViewAllBooks()
{
    Console.Clear();
    Console.WriteLine("========== ALL BOOKS ==========\n");
    
    var books = await bookRepository.GetAllAsync();
    if (books.Count() == 0)
    {
        Console.WriteLine("No books found.");
    }
    else
    {
        foreach (var book in books)
        {
            Console.WriteLine($"ID: {book.Id} | Title: {book.Title} | Author: {book.Author} | ISBN: {book.Isbn}");
        }
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

async Task SearchBook()
{
    Console.Clear();
    Console.WriteLine("========== SEARCH BOOK ==========\n");
    
    Console.Write("Enter book title to search: ");
    string? searchTerm = Console.ReadLine();
    
    if (string.IsNullOrEmpty(searchTerm))
    {
        Console.WriteLine("Search term cannot be empty.");
    }
    else
    {
        var results = await crudService.SearchBooksAsync(searchTerm);
        if (results.Count() == 0)
        {
            Console.WriteLine("No books found matching your search.");
        }
        else
        {
            foreach (var book in results)
            {
                Console.WriteLine($"ID: {book.Id} | Title: {book.Title} | Author: {book.Author}");
            }
        }
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

async Task AddBookCopy()
{
    Console.Clear();
    Console.WriteLine("========== ADD BOOK COPY ==========\n");
    
    Console.Write("Enter book ID: ");
    if (int.TryParse(Console.ReadLine(), out int bookId))
    {
        var book = await bookRepository.GetByIdAsync(bookId);
        if (book == null)
        {
            Console.WriteLine("Book not found.");
        }
        else
        {
            Console.Write($"Enter serial number for '{book.Title}': ");
            string? serialNumber = Console.ReadLine();
            
            var copy = await crudService.AddBookCopyAsync(bookId, serialNumber ?? "");
            Console.WriteLine($"\n✓ Book copy added successfully: {copy.SerialNumber}");
        }
    }
    else
    {
        Console.WriteLine("Invalid book ID.");
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

async Task ViewAvailableCopies()
{
    Console.Clear();
    Console.WriteLine("========== VIEW AVAILABLE COPIES ==========\n");
    
    Console.Write("Enter book ID: ");
    if (int.TryParse(Console.ReadLine(), out int bookId))
    {
        var book = await bookRepository.GetByIdAsync(bookId);
        if (book == null)
        {
            Console.WriteLine("Book not found.");
        }
        else
        {
            var availableCopies = await crudService.GetAvailableCopiesAsync(bookId);
            Console.WriteLine($"\nAvailable copies for '{book.Title}': {availableCopies.Count()}");
            foreach (var copy in availableCopies)
            {
                Console.WriteLine($"  - Serial: {copy.SerialNumber}");
            }
        }
    }
    else
    {
        Console.WriteLine("Invalid book ID.");
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

// ==================== BORROW BOOK ====================
async Task BorrowBook()
{
    Console.Clear();
    Console.WriteLine("========== BORROW BOOK ==========\n");
    
    Console.Write("Enter member ID: ");
    if (!int.TryParse(Console.ReadLine(), out int memberId))
    {
        Console.WriteLine("Invalid member ID.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
        return;
    }
    
    var member = await memberRepository.GetByIdAsync(memberId);
    if (member == null)
    {
        Console.WriteLine("Member not found.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
        return;
    }
    
    Console.Write("Enter book ID: ");
    if (!int.TryParse(Console.ReadLine(), out int bookId))
    {
        Console.WriteLine("Invalid book ID.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
        return;
    }
    
    var book = await bookRepository.GetByIdAsync(bookId);
    if (book == null)
    {
        Console.WriteLine("Book not found.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
        return;
    }
    
    var borrowing = await borrowingService.BorrowBookAsync(memberId, bookId);
    Console.WriteLine($"\n✓ Book borrowed successfully!");
    Console.WriteLine($"  Borrowing ID: {borrowing.Id}");
    Console.WriteLine($"  Member: {member.Name}");
    Console.WriteLine($"  Book: {book.Title}");
    Console.WriteLine($"  Borrow Date: {borrowing.BorrowDate}");
    Console.WriteLine($"  Due Date: {borrowing.DueDate}");
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

// ==================== RETURN BOOK ====================
async Task ReturnBook()
{
    Console.Clear();
    Console.WriteLine("========== RETURN BOOK ==========\n");
    
    Console.Write("Enter borrowing ID: ");
    if (!int.TryParse(Console.ReadLine(), out int borrowingId))
    {
        Console.WriteLine("Invalid borrowing ID.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
        return;
    }
    
    var borrowing = await borrowingRepository.GetByIdAsync(borrowingId);
    if (borrowing == null || borrowing.Returns.Any())
    {
        Console.WriteLine("Borrowing not found or already returned.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
        return;
    }
    
    var returnRecord = await returnService.ReturnBookAsync(borrowingId);
    var returnDetails = await returnService.GetReturnAsync(returnRecord.Id);
    var fine = returnDetails.Fines.FirstOrDefault();
    
    Console.WriteLine($"\n✓ Book returned successfully!");
    Console.WriteLine($"  Return Date: {returnRecord.ReturnDate}");
    Console.WriteLine($"  Due Date: {borrowing.DueDate}");
    
    if (fine != null && fine.Fine1 > 0)
    {
        Console.WriteLine($"  Fine Amount: ₹{fine.Fine1}");
    }
    else
    {
        Console.WriteLine($"  Fine Amount: ₹0 (No late charges)");
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

// ==================== FINE MANAGEMENT ====================
async Task FineManagement()
{
    bool fineMenuRunning = true;
    
    while (fineMenuRunning)
    {
        Console.Clear();
        Console.WriteLine("========== FINE MANAGEMENT ==========\n");
        Console.WriteLine("1. View Member Fines");
        Console.WriteLine("2. View All Fines");
        Console.WriteLine("3. Back to Main Menu");
        Console.WriteLine("________________\n");
        Console.Write("Enter your choice (1-3): ");
        
        string? choice = Console.ReadLine();
        
        switch (choice)
        {
            case "1":
                await ViewMemberFines();
                break;
            case "2":
                await ViewAllFines();
                break;
            case "3":
                fineMenuRunning = false;
                break;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                System.Threading.Thread.Sleep(2000);
                break;
        }
    }
}

async Task ViewMemberFines()
{
    Console.Clear();
    Console.WriteLine("========== VIEW MEMBER FINES ==========\n");
    
    Console.Write("Enter member ID: ");
    if (int.TryParse(Console.ReadLine(), out int memberId))
    {
        var member = await memberRepository.GetByIdAsync(memberId);
        if (member == null)
        {
            Console.WriteLine("Member not found.");
        }
        else
        {
            var totalFines = await storedFunctionService.GetMemberTotalFinesAsync(memberId);
            Console.WriteLine($"\nMember: {member.Name}");
            Console.WriteLine($"Total Fines: ₹{totalFines}");
            
            var fines = await fineRepository.GetAllAsync();
            var memberFines = fines.Where(f => f.Return?.Borrowing?.MemberId == memberId).ToList();
            
            if (memberFines.Count == 0)
            {
                Console.WriteLine("No fines recorded for this member.");
            }
            else
            {
                Console.WriteLine("\nFine Details:");
                foreach (var fine in memberFines)
                {
                    Console.WriteLine($"  - Return ID: {fine.ReturnId} | Fine: ₹{fine.Fine1}");
                }
            }
        }
    }
    else
    {
        Console.WriteLine("Invalid member ID.");
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

async Task ViewAllFines()
{
    Console.Clear();
    Console.WriteLine("========== ALL FINES ==========\n");
    
    var fines = await fineRepository.GetAllAsync();
    if (fines.Count() == 0)
    {
        Console.WriteLine("No fines recorded.");
    }
    else
    {
        decimal totalFines = 0;
        foreach (var fine in fines)
        {
            var member = fine.Return?.Borrowing?.Member;
            Console.WriteLine($"Return ID: {fine.ReturnId} | Member: {member?.Name} | Fine: ₹{fine.Fine1}");
            totalFines += fine.Fine1 ?? 0;
        }
        Console.WriteLine($"\nTotal Fines Collected: ₹{totalFines}");
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

// ==================== REPORTS ====================
async Task Reports()
{
    bool reportMenuRunning = true;
    
    while (reportMenuRunning)
    {
        Console.Clear();
        Console.WriteLine("========== REPORTS ==========\n");
        Console.WriteLine("1. Library Statistics");
        Console.WriteLine("2. Member Activity Report");
        Console.WriteLine("3. Book Popularity Report");
        Console.WriteLine("4. Overdue Books Report");
        Console.WriteLine("5. Fine Collection Report");
        Console.WriteLine("6. Back to Main Menu");
        Console.WriteLine("________________\n");
        Console.Write("Enter your choice (1-6): ");
        
        string? choice = Console.ReadLine();
        
        switch (choice)
        {
            case "1":
                await LibraryStatistics();
                break;
            case "2":
                await MemberActivityReport();
                break;
            case "3":
                await BookPopularityReport();
                break;
            case "4":
                await OverdueBooksReport();
                break;
            case "5":
                await FineCollectionReport();
                break;
            case "6":
                reportMenuRunning = false;
                break;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                System.Threading.Thread.Sleep(2000);
                break;
        }
    }
}

async Task LibraryStatistics()
{
    Console.Clear();
    Console.WriteLine("========== LIBRARY STATISTICS ==========\n");
    
    var stats = await reportingService.GetLibraryStatsAsync();
    foreach (var stat in stats)
    {
        Console.WriteLine($"  {stat.Key}: {stat.Value}");
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

async Task MemberActivityReport()
{
    Console.Clear();
    Console.WriteLine("========== MEMBER ACTIVITY REPORT ==========\n");
    
    var memberReport = await reportingService.GetMemberActivityReportAsync();
    if (memberReport.Count == 0)
    {
        Console.WriteLine("No member activity data available.");
    }
    else
    {
        foreach (var member in memberReport)
        {
            Console.WriteLine($"  {member["Name"]}: Active Borrowings: {member["ActiveBorrowings"]}, Total Fines: ₹{member["TotalFines"]}");
        }
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

async Task BookPopularityReport()
{
    Console.Clear();
    Console.WriteLine("========== BOOK POPULARITY REPORT ==========\n");
    
    var bookReport = await reportingService.GetBookPopularityReportAsync();
    if (bookReport.Count == 0)
    {
        Console.WriteLine("No book popularity data available.");
    }
    else
    {
        foreach (var book in bookReport.Take(10))
        {
            Console.WriteLine($"  {book["Title"]}: {book["TotalBorrowings"]} borrowings");
        }
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

async Task OverdueBooksReport()
{
    Console.Clear();
    Console.WriteLine("========== OVERDUE BOOKS REPORT ==========\n");
    
    var overdueReport = await reportingService.GetOverdueBooksReportAsync();
    if (overdueReport.Count == 0)
    {
        Console.WriteLine("  No overdue books");
    }
    else
    {
        foreach (var book in overdueReport)
        {
            Console.WriteLine($"  {book["BookTitle"]}: {book["DelayDays"]} days overdue");
        }
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

async Task FineCollectionReport()
{
    Console.Clear();
    Console.WriteLine("========== FINE COLLECTION REPORT ==========\n");
    
    var fineReport = await reportingService.GetFineCollectionReportAsync();
    Console.WriteLine($"  Total Fines: ₹{fineReport["TotalAmount"]}");
    Console.WriteLine($"  Average Fine: ₹{fineReport["AverageFine"]}");
    Console.WriteLine($"  Total Records: {fineReport["TotalRecords"]}");
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}
