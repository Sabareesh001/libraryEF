using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using library.Exceptions;
using library.Models;
using library.Repositories;

namespace library.Services;

/// <summary>
/// Service for CRUD operations on members, books, and book copies
/// </summary>
public class CrudService
{
    private readonly MemberRepository _memberRepository;
    private readonly BookRepository _bookRepository;
    private readonly BookCopyRepository _bookCopyRepository;
    private readonly BookCategoryRepository _bookCategoryRepository;
    private readonly MembershipRepository _membershipRepository;

    public CrudService(
        MemberRepository memberRepository,
        BookRepository bookRepository,
        BookCopyRepository bookCopyRepository,
        BookCategoryRepository bookCategoryRepository,
        MembershipRepository membershipRepository)
    {
        _memberRepository = memberRepository;
        _bookRepository = bookRepository;
        _bookCopyRepository = bookCopyRepository;
        _bookCategoryRepository = bookCategoryRepository;
        _membershipRepository = membershipRepository;
    }

    #region Member Operations

    /// <summary>
    /// Adds a new member
    /// </summary>
    public async Task<Member> AddMemberAsync(string name, string? email, string? phone, int membershipId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidMemberException("Member name cannot be empty.");

        // Validate membership exists
        var membership = await _membershipRepository.GetByIdAsync(membershipId);
        if (membership == null)
            throw new LibraryException($"Membership with ID {membershipId} not found.");

        var member = new Member
        {
            Name = name.Trim(),
            Email = email?.Trim(),
            Phone = phone?.Trim(),
            MembershipId = membershipId,
            CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified),
            UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified)
        };

        return await _memberRepository.AddAsync(member);
    }

    /// <summary>
    /// Views/searches for members
    /// </summary>
    public async Task<IEnumerable<Member>> SearchMembersAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await _memberRepository.GetAllWithMembershipAsync();

        searchTerm = searchTerm.Trim().ToLower();
        var allMembers = await _memberRepository.GetAllWithMembershipAsync();

        return allMembers.Where(m =>
            m.Name.ToLower().Contains(searchTerm) ||
            (m.Email != null && m.Email.ToLower().Contains(searchTerm)) ||
            (m.Phone != null && m.Phone.Contains(searchTerm))
        );
    }

    /// <summary>
    /// Gets member by ID with details
    /// </summary>
    public async Task<Member> GetMemberAsync(int memberId)
    {
        var member = await _memberRepository.GetWithDetailsAsync(memberId);
        if (member == null)
            throw new InvalidMemberException($"Member with ID {memberId} not found.");
        return member;
    }

    /// <summary>
    /// Updates member information
    /// </summary>
    public async Task<Member> UpdateMemberAsync(int memberId, string? name, string? email, string? phone)
    {
        var member = await _memberRepository.GetByIdAsync(memberId);
        if (member == null)
            throw new InvalidMemberException($"Member with ID {memberId} not found.");

        if (!string.IsNullOrWhiteSpace(name))
            member.Name = name.Trim();
        
        if (!string.IsNullOrWhiteSpace(email))
            member.Email = email.Trim();
        
        if (!string.IsNullOrWhiteSpace(phone))
            member.Phone = phone.Trim();

        member.UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
        return await _memberRepository.UpdateAsync(member);
    }

    #endregion

    #region Book Operations

    /// <summary>
    /// Adds a new book
    /// </summary>
    public async Task<Book> AddBookAsync(string title, string author, string isbn, int categoryId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidBookException("Book title cannot be empty.");
        
        if (string.IsNullOrWhiteSpace(author))
            throw new InvalidBookException("Book author cannot be empty.");
        
        if (string.IsNullOrWhiteSpace(isbn))
            throw new InvalidBookException("ISBN cannot be empty.");

        // Check for duplicate ISBN
        var existingBook = await _bookRepository.GetByIsbnAsync(isbn);
        if (existingBook != null)
            throw new InvalidBookException($"Book with ISBN {isbn} already exists.");

        // Validate category exists
        var category = await _bookCategoryRepository.GetByIdAsync(categoryId);
        if (category == null)
            throw new LibraryException($"Category with ID {categoryId} not found.");

        var book = new Book
        {
            Title = title.Trim(),
            Author = author.Trim(),
            Isbn = isbn.Trim(),
            CategoryId = categoryId,
            CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified),
            UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified)
        };

        return await _bookRepository.AddAsync(book);
    }

    /// <summary>
    /// Views/searches for books
    /// </summary>
    public async Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await _bookRepository.GetAllWithCategoryAsync();

        searchTerm = searchTerm.Trim().ToLower();
        
        // Search by title
        var byTitle = await _bookRepository.FindAsync(b => 
            b.Title.ToLower().Contains(searchTerm)
        );

        // Search by author
        var byAuthor = await _bookRepository.FindAsync(b =>
            b.Author.ToLower().Contains(searchTerm)
        );

        // Search by ISBN
        var byIsbn = await _bookRepository.FindAsync(b =>
            b.Isbn.ToLower().Contains(searchTerm)
        );

        return byTitle.Union(byAuthor).Union(byIsbn)
            .DistinctBy(b => b.Id);
    }

    /// <summary>
    /// Gets book by ID with details
    /// </summary>
    public async Task<Book> GetBookAsync(int bookId)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book == null)
            throw new InvalidBookException($"Book with ID {bookId} not found.");
        return book;
    }

    #endregion

    #region Book Copy Operations

    /// <summary>
    /// Adds a new book copy
    /// </summary>
    public async Task<BookCopy> AddBookCopyAsync(int bookId, string serialNumber)
    {
        if (string.IsNullOrWhiteSpace(serialNumber))
            throw new InvalidBookException("Serial number cannot be empty.");

        // Validate book exists
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book == null)
            throw new InvalidBookException($"Book with ID {bookId} not found.");

        // Check for duplicate serial number
        var existingCopy = await _bookCopyRepository.GetBySerialNumberAsync(serialNumber);
        if (existingCopy != null)
            throw new InvalidBookException($"Book copy with serial number {serialNumber} already exists.");

        var copy = new BookCopy
        {
            Book = bookId,
            SerialNumber = serialNumber.Trim()
        };

        return await _bookCopyRepository.AddAsync(copy);
    }

    /// <summary>
    /// Gets available copies for a book
    /// </summary>
    public async Task<IEnumerable<BookCopy>> GetAvailableCopiesAsync(int bookId)
    {
        var copies = await _bookCopyRepository.GetByBookIdAsync(bookId);
        
        return ((IEnumerable<BookCopy>)copies).Where(c =>
            c.Borrowings.All(b => b.Returns.Count > 0) || c.Borrowings.Count == 0
        );
    }

    /// <summary>
    /// Gets all copies for a book
    /// </summary>
    public async Task<IEnumerable<BookCopy>> GetAllCopiesAsync(int bookId)
    {
        return await _bookCopyRepository.GetByBookIdAsync(bookId);
    }

    #endregion
}
