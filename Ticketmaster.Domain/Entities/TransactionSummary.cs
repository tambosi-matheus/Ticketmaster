namespace Domain.Entities;

public record TransactionSummary(
    string Description,
    decimal TotalGross,
    decimal TotalNet,
    int Count
);