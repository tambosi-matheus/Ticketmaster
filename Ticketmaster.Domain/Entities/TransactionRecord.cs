namespace Domain.Entities;

public record TransactionRecord(
    string Description,
    DateTime Date,
    decimal GrossAmount,
    decimal TicketmasterAmount,
    decimal TaxAmount,
    decimal NetAmount
);