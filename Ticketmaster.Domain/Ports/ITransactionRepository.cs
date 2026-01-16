namespace Domain.Ports;

using Domain.Entities;

public interface ITransactionRepository
{
    IEnumerable<TransactionRecord> GetByEmailAndMonth(string email, string month);
}