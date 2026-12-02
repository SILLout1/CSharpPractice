using CSharpPractice.UnitTesting.BookingSystem;

namespace CSharpPractice.UnitTesting.BookingSystem.Tests;

/// <summary>
/// Имитирует репозиторий мероприятий.
/// </summary>
internal sealed class FakeEventRepository : IEventRepository
{
	/// <summary>
	/// Признак существования мероприятия.
	/// </summary>
	public bool EventExists { get; set; } = true;

	/// <summary>
	/// Количество свободных мест.
	/// </summary>
	public int AvailableSeats { get; set; } = 20;

	/// <summary>
	/// Количество проверок существования.
	/// </summary>
	public int ExistsCalls { get; private set; }

	/// <summary>
	/// Количество запросов свободных мест.
	/// </summary>
	public int GetAvailableSeatsCalls { get; private set; }

	/// <summary>
	/// Количество вызовов резервирования.
	/// </summary>
	public int ReserveCalls { get; private set; }

	/// <summary>
	/// Количество вызовов освобождения мест.
	/// </summary>
	public int ReleaseCalls { get; private set; }

	/// <summary>
	/// Последовательность операций с местами.
	/// </summary>
	public List<string> SeatActions { get; } = [];

	/// <inheritdoc/>
	public bool Exists(int eventId)
	{
		ExistsCalls++;

		return EventExists;
	}

	/// <inheritdoc/>
	public int GetAvailableSeats(int eventId)
	{
		GetAvailableSeatsCalls++;

		return AvailableSeats;
	}

	/// <inheritdoc/>
	public void ReserveSeats(int eventId, int seatsCount)
	{
		ReserveCalls++;
		AvailableSeats -= seatsCount;
		SeatActions.Add("Reserve");
	}

	/// <inheritdoc/>
	public void ReleaseSeats(int eventId, int seatsCount)
	{
		ReleaseCalls++;
		AvailableSeats += seatsCount;
		SeatActions.Add("Release");
	}
}

/// <summary>
/// Имитирует репозиторий бронирований.
/// </summary>
internal sealed class FakeBookingRepository : IBookingRepository
{
	/// <summary>
	/// Сохранённые бронирования.
	/// </summary>
	public List<Booking> SavedBookings { get; } = [];

	/// <inheritdoc/>
	public void Save(Booking booking)
	{
		SavedBookings.Add(booking);
	}
}

/// <summary>
/// Имитирует платёжный сервис.
/// </summary>
internal sealed class FakePaymentService : IPaymentService
{
	/// <summary>
	/// Результат выполнения оплаты.
	/// </summary>
	public bool PaymentResult { get; set; } = true;

	/// <summary>
	/// Исключение, возникающее при оплате.
	/// </summary>
	public Exception? ChargeException { get; set; }

	/// <summary>
	/// Количество вызовов оплаты.
	/// </summary>
	public int ChargeCalls { get; private set; }

	/// <summary>
	/// Последняя сумма оплаты.
	/// </summary>
	public decimal LastAmount { get; private set; }

	/// <summary>
	/// Последняя почта клиента.
	/// </summary>
	public string? LastCustomerEmail { get; private set; }

	/// <inheritdoc/>
	public bool Charge(string customerEmail, decimal amount)
	{
		ChargeCalls++;
		LastAmount = amount;
		LastCustomerEmail = customerEmail;

		if (ChargeException is Exception exception)
		{
			throw exception;
		}

		return PaymentResult;
	}
}

/// <summary>
/// Имитирует источник текущего времени.
/// </summary>
internal sealed class FakeClock : IClock
{
	/// <summary>
	/// Фиксированное время.
	/// </summary>
	public DateTimeOffset FixedTime { get; } =
		new(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);

	/// <summary>
	/// Количество запросов времени.
	/// </summary>
	public int ReadCalls { get; private set; }

	/// <inheritdoc/>
	public DateTimeOffset UtcNow
	{
		get
		{
			ReadCalls++;

			return FixedTime;
		}
	}
}

/// <summary>
/// Имитирует генератор идентификаторов.
/// </summary>
internal sealed class FakeBookingIdGenerator : IBookingIdGenerator
{
	/// <summary>
	/// Фиксированный идентификатор.
	/// </summary>
	public Guid FixedId { get; } =
		new("11111111-1111-1111-1111-111111111111");

	/// <summary>
	/// Количество вызовов генератора.
	/// </summary>
	public int CreateCalls { get; private set; }

	/// <inheritdoc/>
	public Guid Create()
	{
		CreateCalls++;

		return FixedId;
	}
}