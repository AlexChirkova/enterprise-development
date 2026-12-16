using System.ComponentModel.DataAnnotations;
using AutoService.Contracts.Dto;

namespace AutoService.Tests.Dto;

/// <summary>
/// Тесты проверки дат в данных заказа
/// </summary>
public class OrderEditDtoTests
{
    /// <summary>
    /// Проверяет, что даты сравниваются с учётом часового пояса:
    /// 12:00 по UTC+4 — это 08:00 по UTC, то есть раньше приёма в 10:00 по UTC
    /// </summary>
    [Fact]
    public void IssueBeforeReceiveInOtherTimeZoneIsRejected()
    {
        var dto = new OrderEditDto
        {
            CarId = 1,
            MechanicId = 1,
            WorkTypeIds = [1],
            ReceivedAt = new DateTimeOffset(2026, 10, 10, 10, 0, 0, TimeSpan.Zero),
            IssuedAt = new DateTimeOffset(2026, 10, 10, 12, 0, 0, TimeSpan.FromHours(4))
        };

        var errors = dto.Validate(new ValidationContext(dto)).ToList();

        var error = Assert.Single(errors);
        Assert.Contains(nameof(OrderEditDto.IssuedAt), error.MemberNames);
    }

    /// <summary>
    /// Проверяет, что корректный заказ проходит проверку
    /// </summary>
    [Fact]
    public void ValidOrderHasNoErrors()
    {
        var dto = new OrderEditDto
        {
            CarId = 1,
            MechanicId = 1,
            WorkTypeIds = [1, 2],
            ReceivedAt = new DateTimeOffset(2026, 10, 10, 10, 0, 0, TimeSpan.Zero),
            IssuedAt = new DateTimeOffset(2026, 10, 10, 16, 0, 0, TimeSpan.FromHours(4))
        };

        Assert.Empty(dto.Validate(new ValidationContext(dto)));
    }
}
