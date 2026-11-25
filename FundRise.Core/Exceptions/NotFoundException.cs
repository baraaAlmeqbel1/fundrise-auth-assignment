
namespace FundRise.Core.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message)
            : base(message)
        {
        }
        public class ConflictException(string message) : Exception(message);
        public class InvalidFileException(string message) : Exception(message);
        public class PaymentFailedException(string message)
          : Exception(message);

    }
}
