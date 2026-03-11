namespace Contable.Domain.Exceptions;

public class DuplicateAccountCodeException : Exception
{
    public string AccountCode { get; }

    public DuplicateAccountCodeException(string accountCode) 
        : base($"An account with code '{accountCode}' already exists")
    {
        AccountCode = accountCode;
    }
}
