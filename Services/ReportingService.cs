using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using library.Models;
using library.Repositories;

namespace library.Services;

/// <summary>
/// Service for generating library reports
/// </summary>
public class ReportingService
{
    private readonly MemberRepository _memberRepository;
    private readonly BookRepository _bookRepository;
    private readonly BorrowingRepository _borrowingRepository;
    private readonly ReturnRepository _returnRepository;
    private readonly FineRepository _fineRepository;
    private readonly BookCopyRepository _bookCopyRepository;

    public ReportingService(
        MemberRepository memberRepository,
        BookRepository bookRepository,
        BorrowingRepository borrowingRepository,
        ReturnRepository returnRepository,
        FineRepository fineRepository,
        BookCopyRepository bookCopyRepository)
    {
        _memberRepository = memberRepository;
        _bookRepository = bookRepository;
        _borrowingRepository = borrowingRepository;
        _returnRepository = returnRepository;
        _fineRepository = fineRepository;
        _bookCopyRepository = bookCopyRepository;
    }

    /// <summary>
    /// Generates library statistics report
    /// </summary>
    public async Task<Dictionary<string, object>> GetLibraryStatsAsync()
    {
        var stats = new Dictionary<string, object>
        {
            { "TotalMembers", await _memberRepository.CountAsync() },
            { "TotalBooks", await _bookRepository.CountAsync() },
            { "TotalBookCopies", await _bookCopyRepository.CountAsync() },
            { "ActiveBorrowings", (await _borrowingRepository.GetActiveBorrowingsAsync()).Count() },
            { "OverdueBorrowings", (await _borrowingRepository.GetOverdueBorrowingsAsync()).Count() },
            { "TotalFines", await _fineRepository.GetTotalFinesAsync() },
            { "TotalReturns", await _returnRepository.CountAsync() }
        };

        return stats;
    }

    /// <summary>
    /// Gets member activity report
    /// </summary>
    public async Task<List<Dictionary<string, object>>> GetMemberActivityReportAsync()
    {
        var members = await _memberRepository.GetAllWithMembershipAsync();
        var report = new List<Dictionary<string, object>>();

        foreach (var member in members)
        {
            var memberDetails = await _memberRepository.GetWithDetailsAsync(member.Id);
            if (memberDetails == null) continue;
            
            var activeBorrowings = memberDetails.Borrowings
                .Count(b => b.Returns.Count == 0);
            
            var totalFines = 0m;
            foreach (var borrowing in memberDetails.Borrowings)
            {
                var borrowingFines = await _fineRepository.FindAsync(f =>
                    f.Return.BorrowingId == borrowing.Id
                );
                totalFines += borrowingFines.Sum(f => f.Fine1 ?? 0);
            }

            report.Add(new Dictionary<string, object>
            {
                { "MemberId", member.Id },
                { "Name", member.Name },
                { "Email", member.Email ?? "N/A" },
                { "Phone", member.Phone ?? "N/A" },
                { "Membership", member.Membership?.Name ?? "N/A" },
                { "TotalBorrowings", memberDetails.Borrowings.Count },
                { "ActiveBorrowings", activeBorrowings },
                { "TotalFines", totalFines }
            });
        }

        return report;
    }

    /// <summary>
    /// Gets book popularity report
    /// </summary>
    public async Task<List<Dictionary<string, object>>> GetBookPopularityReportAsync()
    {
        var books = await _bookRepository.GetAllWithCopiesAsync();
        var report = new List<Dictionary<string, object>>();

        foreach (var book in books)
        {
            var totalBorrowings = 0;
            foreach (var copy in book.BookCopies)
            {
                totalBorrowings += copy.Borrowings.Count;
            }

            report.Add(new Dictionary<string, object>
            {
                { "BookId", book.Id },
                { "Title", book.Title },
                { "Author", book.Author },
                { "ISBN", book.Isbn },
                { "TotalCopies", book.BookCopies.Count },
                { "TotalBorrowings", totalBorrowings }
            });
        }

        return report.OrderByDescending(r => (int)r["TotalBorrowings"]).ToList();
    }

    /// <summary>
    /// Gets overdue books report
    /// </summary>
    public async Task<List<Dictionary<string, object>>> GetOverdueBooksReportAsync()
    {
        var overdue = await _borrowingRepository.GetOverdueBorrowingsAsync();
        var report = new List<Dictionary<string, object>>();

        foreach (var borrowing in overdue)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var delayDays = (today.ToDateTime(TimeOnly.MinValue) - borrowing.DueDate!.Value.ToDateTime(TimeOnly.MinValue)).Days;

            report.Add(new Dictionary<string, object>
            {
                { "BorrowingId", borrowing.Id },
                { "MemberName", borrowing.Member.Name },
                { "BookTitle", borrowing.BookCopy.BookNavigation.Title },
                { "BorrowDate", borrowing.BorrowDate },
                { "DueDate", borrowing.DueDate },
                { "DelayDays", delayDays }
            });
        }

        return report;
    }

    /// <summary>
    /// Gets fine collection report
    /// </summary>
    public async Task<Dictionary<string, object>> GetFineCollectionReportAsync()
    {
        var allFines = await _fineRepository.GetAllAsync();
        var finesList = ((IEnumerable<Fine>)allFines).ToList();

        var report = new Dictionary<string, object>
        {
            { "TotalFines", finesList.Count },
            { "TotalAmount", finesList.Sum(f => f.Fine1 ?? 0) },
            { "AverageFine", finesList.Count > 0 ? finesList.Average(f => f.Fine1 ?? 0) : 0 },
            { "MaxFine", finesList.Any() ? finesList.Max(f => f.Fine1 ?? 0) : 0 }
        };

        return report;
    }

    /// <summary>
    /// Gets returns by month report
    /// </summary>
    public async Task<List<Dictionary<string, object>>> GetReturnsByMonthReportAsync(int year)
    {
        var report = new List<Dictionary<string, object>>();

        for (int month = 1; month <= 12; month++)
        {
            var count = await _returnRepository.GetReturnsCountByMonthAsync(year, month);
            report.Add(new Dictionary<string, object>
            {
                { "Month", month },
                { "MonthName", new DateTime(year, month, 1).ToString("MMMM") },
                { "Returns", count }
            });
        }

        return report;
    }
}
