namespace Domain.Entities;

public record ExcelPayoutReportData(
    string Email,
    string Month,
    List<TransactionRecord> Transactions,
    List<TransactionSummary> Summary,
    TransactionResume Resume
);