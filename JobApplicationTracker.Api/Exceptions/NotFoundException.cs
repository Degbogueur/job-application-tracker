using System.Net;

namespace JobApplicationTracker.Api.Exceptions;

public class NotFoundException : BaseException
{
    /// <summary>
    /// Represents an exception that is thrown when a specified entity cannot be found.
    /// </summary>
    /// <param name="entityName">The name of the entity that was not found.</param>
    /// <param name="id">The unique identifier of the entity that was not found.</param>
    public NotFoundException(string entityName, int id) 
        : base($"{entityName} with ID {id} not found", HttpStatusCode.NotFound)
    {
    }

    /// <summary>
    /// Represents an exception that is thrown when a specified file cannot be found.
    /// </summary>
    /// <param name="filePath">The path of the file that could not be found. This value is included in the exception message.</param>
    public NotFoundException(string filePath)
        : base($"File not found: {filePath}", HttpStatusCode.NotFound)
    {        
    }
}
