using Domain.Ports;
using Domain.Entities;

namespace Application.UseCases;

public class GeneratePayoutReportUseCase
{
    private readonly ITransactionRepository _repository;
    private readonly IExcelService _excelService;
    private readonly IEmailService _emailService;

    public GeneratePayoutReportUseCase(
        ITransactionRepository repository, 
        IExcelService excelService,
        IEmailService emailService)
    {
        _repository = repository;
        _excelService = excelService;
        _emailService = emailService;
    }

    public async Task<byte[]> ExecuteAsync(string email, string month, bool shouldSendEmail)
    {
        var _transactions = _repository.GetByEmailAndMonth(email, month); 
        var _summary = _transactions
            .GroupBy(t => t.Description)
            .Select(g => new TransactionSummary(
                Description: g.Key,
                TotalGross: g.Sum(t => t.GrossAmount),
                TotalNet: g.Sum(t => t.NetAmount),
                Count: g.Count()
            )).ToList();

        var totalResume = new TransactionResume(
            GrandTotalGross: _transactions.Sum(t => t.GrossAmount),
            GrandTotalTicketmaster: _transactions.Sum(t => t.TicketmasterAmount),
            GrandTotalTax: _transactions.Sum(t => t.TaxAmount),
            GrandTotalNet: _transactions.Sum(t => t.NetAmount)
        );

        var fileBytes = _excelService.GeneratePayoutReport(
            new ExcelPayoutReportData(
                Email: email, 
                Month: month,
                Transactions: _transactions.ToList(),
                Summary: _summary,
                Resume: totalResume
        ));

        if (shouldSendEmail)
        {
            await _emailService.SendEmailAsync(email, fileBytes, $"Payout_{month}.xlsx");
        }

        return fileBytes;
    }
}