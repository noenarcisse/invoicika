namespace WebAPI.Services
{
    public class CustomerAlreadyExistsException : Exception
    {
        public CustomerAlreadyExistsException(string message)
            : base(message) { }

        public CustomerAlreadyExistsException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
