namespace UserService.Exceptions;

public class ApiException(int status, string message) : Exception(message)
{
    public int Status => status;
}