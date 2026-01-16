namespace Domain.Ports;

using Domain.Entities;

public interface IExcelService
{
    byte[] GeneratePayoutReport(ExcelPayoutReportData data);
}

