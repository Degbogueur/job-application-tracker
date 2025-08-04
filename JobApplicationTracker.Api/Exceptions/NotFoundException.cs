using System.Net;

namespace JobApplicationTracker.Api.Exceptions;

public class NotFoundException : BaseException
{
    public NotFoundException(string entityName, int id) 
        : base($"{entityName} with ID {id} not found", HttpStatusCode.NotFound)
    {
    }
}
