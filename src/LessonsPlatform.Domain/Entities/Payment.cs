using LessonsPlatform.Domain.Common;
using LessonsPlatform.Domain.Enums;

namespace LessonsPlatform.Domain.Entities;

public class Payment : BaseEntity
{
    public Guid OrderId { get; set; }
    public string Provider { get; private set; } = "mock";
    public string ProviderRef { get; private set; } = string.Empty;
    public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;
    public string? RawPayload { get; set; }

    public Order Order { get; set; } = null!;

    public void Succeed(string providerRef, string? rawPayload)
    {
        if (Status != PaymentStatus.Pending)
            throw new DomainException("Only a pending payment can succeed.");

        ProviderRef = providerRef;
        RawPayload = rawPayload;
        Status = PaymentStatus.Succeeded;
    }

    public void Fail(string? rawPayload)
    {
        if (Status != PaymentStatus.Pending)
            throw new DomainException("Only a pending payment can fail.");

        RawPayload = rawPayload;
        Status = PaymentStatus.Failed;
    }
}