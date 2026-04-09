namespace Contable.Domain.Exceptions;

public class DuplicateAccountCodeException(string accountCode) 
    : Exception($"An account with code '{accountCode}' already exists")
{
    public string AccountCode { get; } = accountCode;
}
