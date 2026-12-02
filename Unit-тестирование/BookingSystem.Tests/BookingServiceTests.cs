using CSharpPractice.UnitTesting.BookingSystem;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CSharpPractice.UnitTesting.BookingSystem.Tests;

/// <summary>
/// Проверяет работу сервиса бронирования.
/// </summary>
[TestClass]
public sealed class BookingServiceTests
{
	/// <summary>
	/// Тестовый репозиторий мероприятий.
	/// </summary>
	private FakeEventRepository _eventRepository = null!;

	/// <summary>
	/// Тестовый репозиторий бронирований.
	/// </summary>
	private FakeBookingRepository _bookingRepository = null!;

	/// <summary>
	/// Тестовый сервис оплаты.
	/// </summary>
	private FakePaymentService _paymentService = null!;

	/// <summary>
	/// Тестовый источник времени.
	/// </summary>
	private FakeClock _clock = null!;

	/// <summary>
	/// Тестовый генератор идентификаторов.
	/// </summary>
	private FakeBookingIdGenerator _idGenerator = null!;

	/// <summary>
	/// Тестируемый сервис бронирования.
	/// </summary>
	private BookingService _bookingService = null!;

	/// <summary>
	/// Корректный запрос на бронирование.
	/// </summary>
	private BookingRequest _request = null!;

	/// <summary>
	/// Подготавливает данные перед каждым тестом.
	/// </summary>
	[TestInitialize]
	public void Setup()
	{
		_eventRepository = new FakeEventRepository();
		_bookingRepository = new FakeBookingRepository();
		_paymentService = new FakePaymentService();
		_clock = new FakeClock();
		_idGenerator = new FakeBookingIdGenerator();

		_bookingService = new BookingService(
			_eventRepository,
			_bookingRepository,
			_paymentService,
			_clock,
			_idGenerator);

		_request = new BookingRequest(
			1, "customer@example.com", 2, 500m);
	}

	/// <summary>
	/// Проверяет успешное бронирование.
	/// </summary>
	[TestMethod]
	public void CreateBooking_ValidRequest_ReturnsConfirmedBooking()
	{
		// Arrange — подготовка.
		_eventRepository.EventExists = true;
		_eventRepository.AvailableSeats = 20;
		_paymentService.PaymentResult = true;

		// Act — выполнение.
		Booking booking = _bookingService.CreateBooking(_request);

		// Assert — проверка.
		Assert.AreEqual(_idGenerator.FixedId, booking.Id);
		Assert.AreEqual(_clock.FixedTime, booking.CreatedAt);
		Assert.AreEqual(_request.EventId, booking.EventId);
		Assert.AreEqual(
			_request.CustomerEmail, booking.CustomerEmail);
		Assert.AreEqual(2, booking.SeatsCount);
		Assert.AreEqual(1000m, booking.TotalAmount);
		Assert.AreEqual(BookingStatus.Confirmed, booking.Status);

		Assert.AreEqual(1, _eventRepository.ReserveCalls);
		Assert.AreEqual(0, _eventRepository.ReleaseCalls);
		Assert.AreEqual(18, _eventRepository.AvailableSeats);

		Assert.AreEqual(1, _paymentService.ChargeCalls);
		Assert.AreEqual(1000m, _paymentService.LastAmount);
		Assert.AreEqual(
			_request.CustomerEmail, _paymentService.LastCustomerEmail);

		Assert.AreEqual(1, _bookingRepository.SavedBookings.Count);
		Assert.AreEqual(
			booking, _bookingRepository.SavedBookings[0]);

		Assert.AreEqual(1, _clock.ReadCalls);
		Assert.AreEqual(1, _idGenerator.CreateCalls);
	}

	/// <summary>
	/// Проверяет освобождение мест при отказе оплаты.
	/// </summary>
	[TestMethod]
	public void CreateBooking_PaymentFails_ReleasesReservedSeats()
	{
		// Arrange — подготовка.
		_paymentService.PaymentResult = false;

		// Act — выполнение.
		Booking booking = _bookingService.CreateBooking(_request);

		// Assert — проверка.
		Assert.AreEqual(
			BookingStatus.PaymentFailed, booking.Status);

		Assert.AreEqual(1, _eventRepository.ReserveCalls);
		Assert.AreEqual(1, _eventRepository.ReleaseCalls);
		Assert.AreEqual(20, _eventRepository.AvailableSeats);
		Assert.AreEqual(1, _paymentService.ChargeCalls);

		CollectionAssert.AreEqual(
			new[] { "Reserve", "Release" },
			_eventRepository.SeatActions);

		Assert.AreEqual(1, _bookingRepository.SavedBookings.Count);
		Assert.AreEqual(
			booking, _bookingRepository.SavedBookings[0]);
	}

	/// <summary>
	/// Проверяет обработку исключения платёжного сервиса.
	/// </summary>
	[TestMethod]
	public void CreateBooking_PaymentThrows_ReleasesReservedSeats()
	{
		// Arrange — подготовка.
		var expectedException = new InvalidOperationException(
			"Ошибка платёжного сервиса.");

		_paymentService.ChargeException = expectedException;

		// Act — выполнение.
		InvalidOperationException actualException =
			Assert.ThrowsException<InvalidOperationException>(
				() => _bookingService.CreateBooking(_request));

		// Assert — проверка.
		Assert.AreSame(expectedException, actualException);
		Assert.AreEqual(1, _eventRepository.ReserveCalls);
		Assert.AreEqual(1, _eventRepository.ReleaseCalls);
		Assert.AreEqual(20, _eventRepository.AvailableSeats);
		Assert.AreEqual(1, _paymentService.ChargeCalls);
		Assert.AreEqual(0, _bookingRepository.SavedBookings.Count);

		CollectionAssert.AreEqual(
			new[] { "Reserve", "Release" },
			_eventRepository.SeatActions);
	}

	/// <summary>
	/// Проверяет недопустимое количество мест.
	/// </summary>
	/// <param name="seatsCount">Количество мест.</param>
	[DataTestMethod]
	[DataRow(0)]
	[DataRow(-1)]
	[DataRow(11)]
	[DataRow(100)]
	public void CreateBooking_InvalidSeatsCount_ThrowsException(
		int seatsCount)
	{
		// Arrange — подготовка.
		BookingRequest request = _request with
		{
			SeatsCount = seatsCount
		};

		// Act — выполнение.
		Assert.ThrowsException<ArgumentOutOfRangeException>(
			() => _bookingService.CreateBooking(request));

		// Assert — проверка.
		Assert.AreEqual(0, _eventRepository.ExistsCalls);
		Assert.AreEqual(0, _eventRepository.GetAvailableSeatsCalls);

		AssertNoBookingActions();
	}

	/// <summary>
	/// Проверяет бронирование отсутствующего мероприятия.
	/// </summary>
	[TestMethod]
	public void CreateBooking_EventDoesNotExist_ThrowsException()
	{
		// Arrange — подготовка.
		_eventRepository.EventExists = false;

		// Act — выполнение.
		Assert.ThrowsException<InvalidOperationException>(
			() => _bookingService.CreateBooking(_request));

		// Assert — проверка.
		Assert.AreEqual(1, _eventRepository.ExistsCalls);
		Assert.AreEqual(0, _eventRepository.GetAvailableSeatsCalls);

		AssertNoBookingActions();
	}

	/// <summary>
	/// Проверяет бронирование при нехватке мест.
	/// </summary>
	[TestMethod]
	public void CreateBooking_NotEnoughSeats_ThrowsException()
	{
		// Arrange — подготовка.
		_eventRepository.AvailableSeats = 1;

		// Act — выполнение.
		Assert.ThrowsException<InvalidOperationException>(
			() => _bookingService.CreateBooking(_request));

		// Assert — проверка.
		Assert.AreEqual(1, _eventRepository.ExistsCalls);
		Assert.AreEqual(1, _eventRepository.GetAvailableSeatsCalls);

		AssertNoBookingActions();
	}

	/// <summary>
	/// Проверяет расчёт итоговой стоимости бронирования.
	/// </summary>
	/// <param name="seatsCount">Количество мест.</param>
	/// <param name="pricePerSeat">Стоимость одного места.</param>
	/// <param name="expectedTotal">Ожидаемая стоимость.</param>
	[DataTestMethod]
	[DataRow(1, 100, 100)]
	[DataRow(2, 500, 1000)]
	[DataRow(3, 1250, 3750)]
	public void CreateBooking_VariousPrices_ReturnsCorrectTotal(
		int seatsCount,
		int pricePerSeat,
		int expectedTotal)
	{
		// Arrange — подготовка.
		BookingRequest request = _request with
		{
			SeatsCount = seatsCount,
			PricePerSeat = pricePerSeat
		};

		// Act — выполнение.
		Booking booking = _bookingService.CreateBooking(request);

		// Assert — проверка.
		Assert.AreEqual(
			(decimal)expectedTotal, booking.TotalAmount);
	}

	/// <summary>
	/// Проверяет отсутствие действий по бронированию.
	/// </summary>
	private void AssertNoBookingActions()
	{
		Assert.AreEqual(0, _eventRepository.ReserveCalls);
		Assert.AreEqual(0, _eventRepository.ReleaseCalls);
		Assert.AreEqual(0, _paymentService.ChargeCalls);
		Assert.AreEqual(0, _bookingRepository.SavedBookings.Count);
		Assert.AreEqual(0, _clock.ReadCalls);
		Assert.AreEqual(0, _idGenerator.CreateCalls);
	}
}