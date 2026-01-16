using Microsoft.AspNetCore.Mvc;
using Domain.Ports;
using Domain.Entities;
using Application.UseCases;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SellerReportController : ControllerBase
{
    private readonly IExcelService _excelService;
    private readonly IEmailService _emailService;
    private readonly ITransactionRepository _transactionRepository;

    public SellerReportController(
        ITransactionRepository transactionRepository,
        IExcelService excelService,
        IEmailService emailService)
    {
        _transactionRepository = transactionRepository;
        _excelService = excelService;
        _emailService = emailService;
    }

    [HttpPost("create-report")]
    public IActionResult CreateReport([FromBody] CreateReportRequest request)
    {
        GeneratePayoutReportUseCase useCase = new(
            repository: _transactionRepository,
            excelService: _excelService,
            emailService: _emailService
        );

        var fileBytes = useCase.ExecuteAsync(
            email: request.Email,
            month: request.Month,
            shouldSendEmail: request.SendEmail
        ).Result;

        return File(
            fileBytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"SellerReport_{request.Month}.xlsx"
        );
    }
}