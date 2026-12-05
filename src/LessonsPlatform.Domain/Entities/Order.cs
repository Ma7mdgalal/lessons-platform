using LessonsPlatform.Domain.Common;
using LessonsPlatform.Domain.Enums;

namespace LessonsPlatform.Domain.Entities;

public class Order : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid CourseId { get; set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "EGP";
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;

    public Payment? Payment { get; set; }

    public static Order Create(Guid userId, Guid courseId, decimal price, string currency = "EGP")
    {
        if (price < 0)
            throw new DomainException("Price cannot be negative.");

        return new Order { UserId = userId, CourseId = courseId, Amount = price, Currency = currency };
    }

    public void MarkPaid()
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException("Only a pending order can be paid.");

        Status = OrderStatus.Paid;
    }

    public void MarkFailed()
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException("Only a pending order can fail.");

        Status = OrderStatus.Failed;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Paid)
            throw new DomainException("A paid order cannot be cancelled.");

        Status = OrderStatus.Cancelled;
    }
}