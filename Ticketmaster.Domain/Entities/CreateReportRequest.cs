namespace Domain.Entities;

public record CreateReportRequest(
    string Email, 
    string Month, 
    bool SendEmail
);