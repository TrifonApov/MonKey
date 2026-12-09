namespace MonKey.GCommon
{
    public static class OutputMessages
    {
        public static class Account
        {
            public const string CreateAccountFailureMessage = "An error occurred while creating the account. Please try again in a few minutes.";
            public const string UpdateAccountFailureMessage = "An error occurred while updating the account. Please try again in a few minutes.";
        }

        public static class Category
        {
            public const string CreateCategoryFailureMessage = "An error occurred while creating the category. Please try again in a few minutes.";
            public const string UpdateCategoryFailureMessage = "Could not update the category.";
            public const string DeleteCategoryFailureMessage = "Could not delete the category.";
            public const string CategoryNotFoundMessage = "The category with the specified ID was not found.";
        }
    }
}
