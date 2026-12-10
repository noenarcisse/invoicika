namespace WebAPI.Services
{
    public class VATAlreadyExistsException : Exception
    {
        public VATAlreadyExistsException(string message)
            : base(message) { }

        public VATAlreadyExistsException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
