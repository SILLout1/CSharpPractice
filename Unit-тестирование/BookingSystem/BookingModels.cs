namespace CSharpPractice.UnitTesting.BookingSystem;

/// <summary>
/// Представляет статус бронирования.
/// </summary>
public enum BookingStatus
{
	/// <summary>
	/// Бронирование подтверждено.
	/// </summary>
	Confirmed,

	/// <summary>
	/// Оплата бронирования отклонена.
	/// </summary>
	PaymentFailed
}

/// <summary>
/// Представляет запрос на бронирование.
/// </summary>
/// <param name="EventId">Идентификатор мероприятия.</param>
/// <param name="CustomerEmail">Почта клиента.</param>
/// <param name="SeatsCount">Количество мест.</param>
/// <param name="PricePerSeat">Стоимость одного места.</param>
public sealed record BookingRequest(
	int EventId,
	string CustomerEmail,
	int SeatsCount,
	decimal PricePerSeat);

/// <summary>
/// Представляет результат бронирования.
/// </summary>
/// <param name="Id">Идентификатор бронирования.</param>
/// <param name="EventId">Идентификатор мероприятия.</param>
/// <param name="CustomerEmail">Почта клиента.</param>
/// <param name="SeatsCount">Количество мест.</param>
/// <param name="TotalAmount">Итоговая стоимость.</param>
/// <param name="CreatedAt">Время создания.</param>
/// <param name="Status">Статус бронирования.</param>
public sealed record Booking(
	Guid Id,
	int EventId,
	string CustomerEmail,
	int SeatsCount,
	decimal TotalAmount,
	DateTimeOffset CreatedAt,
	BookingStatus Status);