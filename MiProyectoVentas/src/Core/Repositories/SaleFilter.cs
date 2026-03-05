using Core.Entities;

namespace Core.Repositories;

/// <summary>
/// Criteria for filtering sales transactions.
/// Uses C# 14 'field' keyword for encapsulated validation logic.
/// </summary>
public record SaleFilter(
    string? Folio = null,
    SaleStatus? Status = null)
{
    public DateTime? StartDate 
    { 
        get => field; 
        init => field = value; 
    }

    public DateTime? EndDate 
    { 
        get => field; 
        init => field = (value < StartDate) 
            ? throw new ArgumentException("EndDate cannot be earlier than StartDate.") 
            : value; 
    }
}
