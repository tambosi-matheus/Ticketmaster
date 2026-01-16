using ClosedXML.Excel;
using Domain.Entities;
using Domain.Ports;

namespace Infrastructure.Adapters;

public class ClosedXmlAdapter : IExcelService   
{
    public byte[] GeneratePayoutReport(ExcelPayoutReportData data)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Payout_Report_" + DateTime.Now.ToString("yyyyMMddHHmmss"));

        worksheet.ShowGridLines = false;
        worksheet.Style.Font.FontName = "Aptos Narrow";
        worksheet.Style.Font.FontSize = 12;

        // Header
        var logo = worksheet.AddPicture(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo.png"))
            .MoveTo(worksheet.Cell(3, 2), 5, 5)
            .Scale(0.3);
        var titleCell = worksheet.Cell("B6");
        titleCell.Value = "Matheus Tambosi - Seller Payout Report - Desafio Ticketmaster";
        titleCell.Style.Font.Bold = true;
        worksheet.Cell("B8").Value = "Report created at: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");

        // Total Balance Table
        int row = 10;
        var headers = new[] { "Item", "Gross", "Net", "Count" };

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = worksheet.Cell(row, i + 2);
            cell.Value = headers[i];
        }
        
        var summary = data.Summary;
        int startRow = row;
        for (int i = 0; i < summary.Count; i++)
        {
            row++;
            var item = summary[i];
            worksheet.Cell(row, 2).Value = item.Description;
            worksheet.Cell(row, 3).Value = item.TotalGross;
            worksheet.Cell(row, 4).Value = item.TotalNet;
            worksheet.Cell(row, 5).Value = item.Count;
        }

        row++;
        worksheet.Cell(row, 2).Value = "Total";
        worksheet.Cell(row, 3).Value = data.Resume.GrandTotalGross;
        worksheet.Cell(row, 4).Value = data.Resume.GrandTotalNet;
        worksheet.Cell(row, 5).Value = data.Transactions.Count;

        SetTableStyle(worksheet.Range(startRow, 2, row, 1 + headers.Length));
        SetHeaderStyle(worksheet.Range(startRow, 2, startRow, 1 + headers.Length));
        SetTotalStyle(worksheet.Range(row, 2, row, 1 + headers.Length));

        row += 4;

        // Per Transaction Table
        headers = new[] { "Description", "Date", "Gross", "Ticketmaster", "Tax", "Net"};
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = worksheet.Cell(row, i + 2);
            cell.Value = headers[i];
        }

        var transactions = data.Transactions;
        startRow = row;

        for (int i = 0; i < transactions.Count; i++)
        {
            row++;
            var item = transactions[i];
            worksheet.Cell(row, 2).Value = item.Description;
            worksheet.Cell(row, 3).Value = item.Date;
            worksheet.Cell(row, 4).Value = item.GrossAmount;
            worksheet.Cell(row, 5).Value = item.TicketmasterAmount;
            worksheet.Cell(row, 6).Value = item.TaxAmount;
            worksheet.Cell(row, 7).Value = item.NetAmount;
        }
        
        SetTableStyle(worksheet.Range(startRow, 2, row, 1 + headers.Length));
        SetHeaderStyle(worksheet.Range(startRow, 2, startRow, 1 + headers.Length));

        worksheet.Columns().AdjustToContents();
        worksheet.Column(1).Width = 15;

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public void SetTableStyle(IXLRange range)
    {
        range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        range.Style.Border.OutsideBorderColor = XLColor.Black;
        range.Style.Border.InsideBorderColor = XLColor.Black;
        range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
    }

    private void SetHeaderStyle(IXLRange range)
    {
        range.Style.Fill.BackgroundColor = XLColor.FromHtml("#026cdf");
        range.Style.Font.FontColor = XLColor.White;
        range.Style.Font.Bold = true;
        range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
    }

    private void SetTotalStyle(IXLRange range)
    {
        range.Style.Fill.BackgroundColor = XLColor.FromHtml("#D3D3D3");
        range.Style.Font.FontColor = XLColor.Black;
    }
}