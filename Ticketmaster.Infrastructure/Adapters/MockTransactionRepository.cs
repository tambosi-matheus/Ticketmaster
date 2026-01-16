using Domain.Entities;
using Domain.Ports;

namespace Infrastructure.Adapters;

public class MockTransactionRepository : ITransactionRepository
{
    private static readonly Random _random = new();

    private readonly string[] _descriptions = new[] {
        "Ticket Sale - Fred Again... USB Concert @ Tambosi's Rooftop",
        "Ticket Sale - NBA Finals Celtics vs Mavs Game 1",
        "Ticket Sale - Desfile de samba Mocidade Azul Carnaval 2026",
        "Ticket Sale - Everithig Everywhere All at Once 3D",
        "Ticket Sale - Brasil vs Chile final Kings Nations Alliaz Park",
    };

    public IEnumerable<TransactionRecord> GetByEmailAndMonth(string email, string month)
    {
        int year = DateTime.Now.Year;
        if (!DateTime.TryParse($"{month} 1, {year}", out DateTime parsedDate))
        {
            parsedDate = DateTime.Now;
        }

        int targetMonth = parsedDate.Month;
        int daysInMonth = DateTime.DaysInMonth(year, targetMonth);

        int count = _random.Next(10, 50);
        var transactions = new List<TransactionRecord>();

        for (int i = 0; i < count; i++)
        {
            int day = _random.Next(1, daysInMonth + 1);
            DateTime randomDate = new DateTime(year, targetMonth, day);

            decimal gross = Math.Round((decimal)(_random.NextDouble() * 500) + 50, 2);
            decimal fee = Math.Round(gross * 0.15m, 2); 
            decimal tax = Math.Round(gross * 0.02m, 2); 
            decimal net = gross - fee;

            transactions.Add(new TransactionRecord(
                Description: _descriptions[_random.Next(_descriptions.Length)],
                Date: randomDate,
                GrossAmount: gross,
                TaxAmount: tax,
                TicketmasterAmount: fee,
                NetAmount: net
            ));
        }

        return transactions.OrderByDescending(x => x.Date);
    }
}