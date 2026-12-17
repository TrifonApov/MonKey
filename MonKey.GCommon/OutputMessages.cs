namespace MonKey.GCommon
{
    public static class OutputMessages
    {
        public static class Account
        {
            public const string CreateAccountFailureMessage = "An error occurred while creating the account. Please try again in a few minutes.";
            public const string UpdateAccountFailureMessage = "An error occurred while updating the account. Please try again in a few minutes.";
            public const string AccountNameTakenMessage = "You already have an account with this name.";
            public const string SelectCurrencyMessage = "Select a currency.";
            public const string CurrencyNotAvailableMessage = "Select an available currency.";
            public const string AdjustBalanceFailureMessage = "An error occurred while adjusting the balance. Please try again in a few minutes.";
            public const string BalanceAlreadyMatchesMessage = "The balance is already {0}. Nothing to adjust.";

            // Stored as the description of Adjustment transactions
            public const string OpeningBalanceDescription = "Opening balance";
            public const string BalanceAdjustmentDescription = "Balance adjustment";
        }

        public static class Category
        {
            public const string CreateCategoryFailureMessage = "An error occurred while creating the category. Please try again in a few minutes.";
            public const string UpdateCategoryFailureMessage = "Could not update the category.";
            public const string DeleteCategoryFailureMessage = "Could not delete the category.";
            public const string CategoryNotFoundMessage = "The category with the specified ID was not found.";
        }

        public static class Transaction
        {
            public const string CreateTransactionFailureMessage = "An error occurred while creating the transaction. Please try again in a few minutes.";
            public const string UpdateTransactionFailureMessage = "An error occurred while updating the transaction. Please try again in a few minutes.";
            public const string DeleteTransactionFailureMessage = "An error occurred while deleting the transaction. Please try again in a few minutes.";
            public const string TransactionNotFoundMessage = "The transaction with the specified ID was not found.";
        }

        public static class Transfer
        {
            public const string CreateTransferFailureMessage = "An error occurred while creating the transfer. Please try again in a few minutes.";
            public const string UpdateTransferFailureMessage = "An error occurred while updating the transfer. Please try again in a few minutes.";
            public const string DeleteTransferFailureMessage = "An error occurred while deleting the transfer. Please try again in a few minutes.";
            public const string TransferNotFoundMessage = "The transfer with the specified ID was not found.";
        }

        public static class User
        {
            public const string UserNotFoundMessage = "The user with the specified ID was not found.";
            public const string AuthenticationUserHasNoIdentifierMessage = "The authenticated user has no identifier.";
        }
    }
}
