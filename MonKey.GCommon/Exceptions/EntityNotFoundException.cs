namespace MonKey.GCommon.Exceptions
{
    public class EntityNotFoundException : Exception
    {
        public EntityNotFoundException()
            : base("The requested entity was not found.")
        {
        }
        public EntityNotFoundException(string message)
            : base(message)
        {
        }
        public EntityNotFoundException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
