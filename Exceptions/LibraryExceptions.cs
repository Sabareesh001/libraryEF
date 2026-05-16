using System;

namespace library.Exceptions;

/// <summary>
/// Base exception for library domain errors
/// </summary>
public class LibraryException : Exception
{
    public LibraryException(string message) : base(message) { }
    public LibraryException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when a member is not found or invalid
/// </summary>
public class InvalidMemberException : LibraryException
{
    public InvalidMemberException(string message) : base(message) { }
}

/// <summary>
/// Exception thrown when a book is not found or invalid
/// </summary>
public class InvalidBookException : LibraryException
{
    public InvalidBookException(string message) : base(message) { }
}

/// <summary>
/// Exception thrown when no available book copies are found
/// </summary>
public class NoAvailableCopyException : LibraryException
{
    public NoAvailableCopyException(string message) : base(message) { }
}

/// <summary>
/// Exception thrown when borrowing limit is exceeded
/// </summary>
public class BorrowingLimitExceededException : LibraryException
{
    public BorrowingLimitExceededException(string message) : base(message) { }
}

/// <summary>
/// Exception thrown when fine limit is exceeded
/// </summary>
public class FineLimitExceededException : LibraryException
{
    public FineLimitExceededException(string message) : base(message) { }
}

/// <summary>
/// Exception thrown when duplicate active borrowing exists
/// </summary>
public class DuplicateActiveBorrowingException : LibraryException
{
    public DuplicateActiveBorrowingException(string message) : base(message) { }
}

/// <summary>
/// Exception thrown when a transaction fails
/// </summary>
public class TransactionException : LibraryException
{
    public TransactionException(string message) : base(message) { }
    public TransactionException(string message, Exception innerException) : base(message, innerException) { }
}
