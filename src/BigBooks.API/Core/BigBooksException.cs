namespace BigBooks.API.Core
{
    public class BigBooksException : Exception
    {
        public BigBooksException()
        {
        }

        public BigBooksException(string message)
            : base(message)
        {
        }

        public BigBooksException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
