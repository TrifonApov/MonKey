namespace MonKey.GCommon
{
    public static class OutputMessages
    {
        public static class Account
        {
            public const string AccountErrorTempDataKey = "AccountError";
            public const string CreateAccountFailureMessage = "An error occurred while creating the account. Please try again in a few minutes.";
            public const string UpdateAccountFailureMessage = "An error occurred while updating the account. Please try again in a few minutes.";
            public const string AccountNameTakenMessage = "You already have an account with this name.";
            public const string SelectCurrencyMessage = "Select a currency.";
            public const string CurrencyNotAvailableMessage = "Select an available currency.";
            public const string AdjustBalanceFailureMessage = "An error occurred while adjusting the balance. Please try again in a few minutes.";
            public const string BalanceAlreadyMatchesMessage = "The balance is already {0}. Nothing to adjust.";
            public const string AccountNameTakenByArchivedMessage = "You have an archived account with this name. Restore it or choose another name.";
            public const string AccountHasTransfersMessage = "This account has {0} transfer(s) with other accounts, so it can't be deleted permanently. Archive it instead, or delete those transfers first.";
            public const string ArchiveAccountFailureMessage = "An error occurred while archiving the account. Please try again in a few minutes.";
            public const string RestoreAccountFailureMessage = "An error occurred while restoring the account. Please try again in a few minutes.";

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
            public const string CategoryNameTakenMessage = "You already have an {0} category with this name.";
            public const string CategoryInUseMessage = "This category is used by {0} transaction(s), so it can't be deleted. Move those transactions to another category or delete them first.";
            public const string CategoryTypeLockedMessage = "This category is used by {0} transaction(s), so its type can't be changed.";
            public const string SelectCategoryTypeMessage = "Select a category type.";
            public const string IconNotAvailableMessage = "Select an available icon.";
        }

        public static class Currency
        {
            public const string CurrencyStatusTempDataKey = "CurrencyStatus";
            public const string CurrencyErrorTempDataKey = "CurrencyError";
            public const string CurrencyAddedMessage = "{0} is added. Users can choose it for new accounts.";
            public const string CurrencyRenamedMessage = "The currency is now named {0}.";
            public const string CurrencyDeletedMessage = "{0} is deleted.";
            public const string CurrencyNotFoundMessage = "The currency with the specified ID was not found.";
            public const string CurrencyCodeTakenMessage = "There is already a currency with this code.";
            public const string CurrencyNameTakenMessage = "There is already a currency with this name.";
            public const string CurrencyNameLengthMessage = "The name must be between {0} and {1} characters.";
            public const string CurrencyInUseMessage = "This currency is used by at least one account, so it can't be deleted.";
            public const string CreateCurrencyFailureMessage = "Could not add the currency. Please try again.";
            public const string RenameCurrencyFailureMessage = "Could not rename the currency. Please try again.";
            public const string DeleteCurrencyFailureMessage = "Could not delete the currency. An account may have just started using it.";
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
            public const string UserStatusTempDataKey = "UserStatus";
            public const string UserErrorTempDataKey = "UserError";
            public const string UserLockedMessage = "{0} is locked and will be signed out within a few minutes.";
            public const string UserUnlockedMessage = "{0} is unlocked and can sign in again.";
            public const string AdminCannotBeLockedMessage = "Admin accounts can't be locked.";
            public const string UpdateUserFailureMessage = "Could not update the user. Please try again.";
            public const string AuthenticationUserHasNoIdentifierMessage = "The authenticated user has no identifier.";
        }
    }
}
