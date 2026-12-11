namespace MonKey.GCommon.Exceptions
{
    public class EntityPersistFailureException : Exception
    {
        public EntityPersistFailureException()
            : base("An error occurred while persisting the entity. Please try again in a few minutes.")
        {

        }

        public EntityPersistFailureException(string message)
            : base(message)
        {

        }

        public EntityPersistFailureException(string message, Exception innerException)
            : base(message, innerException)
        {
            
        }
    }
}
