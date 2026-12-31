namespace Project.Domain.Exceptions;

/// <summary>
/// An error that is part of normal work, not a bug. We wrote the message ourselves,
/// so it is safe to show it to the user. Every other exception stays in the log.
/// </summary>
public abstract class ExpectedException(string message, Exception? innerException)
    : Exception(message, innerException);
