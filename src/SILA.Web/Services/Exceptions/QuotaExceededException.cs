using SILA.Web.Models.Enums;

namespace SILA.Web.Services.Exceptions;

public sealed class QuotaExceededException : InvalidOperationException
{
    public SubscriptionPlan CurrentPlan { get; }
    public int MaxAllowed { get; }

    public QuotaExceededException(string message, SubscriptionPlan currentPlan, int maxAllowed)
        : base(message)
    {
        CurrentPlan = currentPlan;
        MaxAllowed = maxAllowed;
    }
}
