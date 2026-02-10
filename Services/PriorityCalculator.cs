using TicketSystem.Models.Entities;

namespace TicketSystem.Services;

public interface IPriorityCalculator
{
    Priority CalculatePriority(TicketCategory category, Severity severity);
}

public class PriorityCalculator : IPriorityCalculator
{
    public Priority CalculatePriority(TicketCategory category, Severity severity)
    {
        var basePriority = severity switch
        {
            Severity.Critical => Priority.Critical,
            Severity.High => Priority.High,
            Severity.Medium => Priority.Medium,
            Severity.Low => Priority.Low,
            _ => Priority.Medium
        };
        
        var categoryBoost = category switch
        {
            TicketCategory.Network => 1,
            TicketCategory.Access => 1,
            TicketCategory.Hardware => 0,
            TicketCategory.Software => 0,
            TicketCategory.Other => -1,
            _ => 0
        };

        var priorityValue = (int)basePriority + categoryBoost;
        return priorityValue switch
        {
            >= 4 => Priority.Critical,
            3 => Priority.High,
            2 => Priority.Medium,
            _ => Priority.Low
        };
    }
}
