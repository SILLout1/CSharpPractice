namespace CSharpPractice.UnitTesting.BookingSystem;

/// <summary>
/// Выполняет бронирование мест на мероприятия.
/// </summary>
public sealed class BookingService
{
	/// <summary>
	/// Репозиторий мероприятий.
	/// </summary>
	private readonly IEventRepository _eventRepository;

	/// <summary>
	/// Репозиторий бронирований.
	/// </summary>
	private readonly IBookingRepository _bookingRepository;

	/// <summary>
	/// Сервис оплаты.
	/// </summary>
	private readonly IPaymentService _paymentService;

	/// <summary>
	/// Источник текущего времени.
	/// </summary>
	private readonly IClock _clock;

	/// <summary>
	/// Генератор идентификаторов бронирований.
	/// </summary>
	private readonly IBookingIdGenerator _idGenerator;

	/// <summary>
	/// Создаёт сервис бронирования.
	/// </summary>
	/// <param name="eventRepository">Репозиторий мероприятий.</param>
	/// <param name="bookingRepository">Репозиторий бронирований.</param>
	/// <param name="paymentService">Сервис оплаты.</param>
	/// <param name="clock">Источник времени.</param>
	/// <param name="idGenerator">Генератор идентификаторов.</param>
	public BookingService(
		IEventRepository eventRepository,
		IBookingRepository bookingRepository,
		IPaymentService paymentService,
		IClock clock,
		IBookingIdGenerator idGenerator)
	{
		ArgumentNullException.ThrowIfNull(eventRepository);
		ArgumentNullException.ThrowIfNull(bookingRepository);
		ArgumentNullException.ThrowIfNull(paymentService);
		ArgumentNullException.ThrowIfNull(clock);
		ArgumentNullException.ThrowIfNull(idGenerator);

		_eventRepository = eventRepository;
		_bookingRepository = bookingRepository;
		_paymentService = paymentService;
		_clock = clock;
		_idGenerator = idGenerator;
	}

	/// <summary>
	/// Создаёт бронирование и выполняет оплату.
	/// </summary>
	/// <param name="request">Запрос на бронирование.</param>
	/// <returns>Результат бронирования.</returns>
	public Booking CreateBooking(BookingRequest request)
	{
		ValidateRequest(request);

		if (!_eventRepository.Exists(request.EventId))
		{
			throw new InvalidOperationException(
				"Мероприятие не существует.");
		}

		int availableSeats = _eventRepository.GetAvailableSeats(
			request.EventId);

		if (availableSeats < request.SeatsCount)
		{
			throw new InvalidOperationException(
				"Недостаточно свободных мест.");
		}

		decimal totalAmount =
			request.SeatsCount * request.PricePerSeat;

		Guid bookingId = _idGenerator.Create();
		DateTimeOffset createdAt = _clock.UtcNow;

		_eventRepository.ReserveSeats(
			request.EventId, request.SeatsCount);

		bool paymentSucceeded;

		try
		{
			paymentSucceeded = _paymentService.Charge(
				request.CustomerEmail, totalAmount);
		}
		catch
		{
			_eventRepository.ReleaseSeats(
				request.EventId, request.SeatsCount);

			throw;
		}

		if (!paymentSucceeded)
		{
			_eventRepository.ReleaseSeats(
				request.EventId, request.SeatsCount);
		}

		BookingStatus status = paymentSucceeded
			? BookingStatus.Confirmed
			: BookingStatus.PaymentFailed;

		var booking = new Booking(
			bookingId,
			request.EventId,
			request.CustomerEmail,
			request.SeatsCount,
			totalAmount,
			createdAt,
			status);

		_bookingRepository.Save(booking);

		return booking;
	}

	/// <summary>
	/// Проверяет корректность запроса на бронирование.
	/// </summary>
	/// <param name="request">Запрос на бронирование.</param>
	private static void ValidateRequest(BookingRequest request)
	{
		ArgumentNullException.ThrowIfNull(request);

		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
			request.EventId);

		if (string.IsNullOrWhiteSpace(request.CustomerEmail)
			|| !request.CustomerEmail.Contains('@'))
		{
			throw new ArgumentException(
                "Некорректная электронная почта.",
				nameof(request.CustomerEmail));
		}

		if (request.SeatsCount is < 1 or > 10)
		{
			throw new ArgumentOutOfRangeException(
				nameof(request.SeatsCount),
				"Количество мест должно быть от 1 до 10.");
		}

		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
			request.PricePerSeat);
	}
}