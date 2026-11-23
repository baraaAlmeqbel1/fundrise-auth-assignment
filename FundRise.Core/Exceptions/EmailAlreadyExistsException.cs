
namespace FundRise.Core.Exceptions
{
    public class EmailAlreadyExistsException : Exception
    {
        public EmailAlreadyExistsException()
            : base("This email is already registered.")
        {
        }
    }
}
