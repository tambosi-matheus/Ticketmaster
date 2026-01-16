namespace Domain.Entities;

public record TransactionResume(
    decimal GrandTotalGross,
    decimal GrandTotalTicketmaster,
    decimal GrandTotalTax,
    decimal GrandTotalNet
);