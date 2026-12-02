namespace CSharpPractice.UnitTesting.BookingSystem;

/// <summary>
/// Предоставляет доступ к данным мероприятий.
/// </summary>
public interface IEventRepository
{
	/// <summary>
	/// Проверяет существование мероприятия.
	/// </summary>
	/// <param name="eventId">Идентификатор мероприятия.</param>
	/// <returns>Признак существования.</returns>
	bool Exists(int eventId);

	/// <summary>
	/// Возвращает количество свободных мест.
	/// </summary>
	/// <param name="eventId">Идентификатор мероприятия.</param>
	/// <returns>Количество свободных мест.</returns>
	int GetAvailableSeats(int eventId);

	/// <summary>
	/// Резервирует места.
	/// </summary>
	/// <param name="eventId">Идентификатор мероприятия.</param>
	/// <param name="seatsCount">Количество мест.</param>
	void ReserveSeats(int eventId, int seatsCount);

	/// <summary>
	/// Освобождает зарезервированные места.
	/// </summary>
	/// <param name="eventId">Идентификатор мероприятия.</param>
	/// <param name="seatsCount">Количество мест.</param>
	void ReleaseSeats(int eventId, int seatsCount);
}

/// <summary>
/// Предоставляет возможность сохранения бронирований.
/// </summary>
public interface IBookingRepository
{
	/// <summary>
	/// Сохраняет бронирование.
	/// </summary>
	/// <param name="booking">Бронирование.</param>
	void Save(Booking booking);
}

/// <summary>
/// Предоставляет возможность проведения оплаты.
/// </summary>
public interface IPaymentService
{
	/// <summary>
	/// Выполняет оплату бронирования.
	/// </summary>
	/// <param name="customerEmail">Почта клиента.</param>
	/// <param name="amount">Сумма оплаты.</param>
	/// <returns>Признак успешной оплаты.</returns>
	bool Charge(string customerEmail, decimal amount);
}

/// <summary>
/// Предоставляет текущее время.
/// </summary>
public interface IClock
{
	/// <summary>
	/// Текущее время в UTC.
	/// </summary>
	DateTimeOffset UtcNow { get; }
}

/// <summary>
/// Создаёт идентификаторы бронирований.
/// </summary>
public interface IBookingIdGenerator
{
	/// <summary>
	/// Создаёт идентификатор бронирования.
	/// </summary>
	/// <returns>Идентификатор бронирования.</returns>
	Guid Create();
}