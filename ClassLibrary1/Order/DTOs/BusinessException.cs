namespace HomeFinish.Application.Order.DTOs
{
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message) { }
    }
}
