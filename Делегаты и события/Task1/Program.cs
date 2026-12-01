namespace CSharpPractice.Delegates.Task1;

/// <summary>
/// Демонстрирует обработку заказов.
/// </summary>
internal static class Program
{
	/// <summary>
	/// Запускает программу.
	/// </summary>
	private static void Main()
	{
		OrderItem[] items =
		[
			new OrderItem("Клавиатура", 100, 2),
			new OrderItem("Мышь", 250, 1),
			new OrderItem("Подарок", 0, 1)
		];

		var processor = new OrderProcessor();
		var journal = new List<string>();
		var discount = 0.1m;

		Predicate<OrderItem> shouldProcess =
			static item => item.Price > 0;

		Func<decimal, decimal> transformPrice =
			price => decimal.Round(price * (1 - discount), 2);

		ItemTotalCalculator calculateItemTotal =
			static (item, transformedUnitPrice) =>
				transformedUnitPrice * item.Quantity;

		Action<string> log = Console.WriteLine;
		log += journal.Add;

		EventHandler<OrderProcessedEventArgs> failingHandler =
			static (_, _) =>
			{
				throw new InvalidOperationException(
					"Не удалось отправить уведомление.");
			};

		EventHandler<OrderProcessedEventArgs> notificationHandler =
			static (_, eventArgs) =>
			{
				Console.WriteLine(
					$"Заказ №{eventArgs.OrderId} завершён.");

				Console.WriteLine(
					$"Обработано позиций: " +
					$"{eventArgs.ProcessedItemsCount}.");
			};

		processor.OrderProcessed += failingHandler;
		processor.OrderProcessed += notificationHandler;

		decimal firstTotal = processor.Process(
			1,
			items,
			shouldProcess,
			transformPrice,
			calculateItemTotal,
			log);

		Console.WriteLine($"Стоимость заказа: {firstTotal:F2}");

		processor.OrderProcessed -= failingHandler;

		discount = 0.2m;

		Console.WriteLine();

		decimal secondTotal = processor.Process(
			2,
			items,
			shouldProcess,
			transformPrice,
			calculateItemTotal,
			log);

		Console.WriteLine($"Стоимость заказа: {secondTotal:F2}");

		processor.OrderProcessed -= notificationHandler;

		Console.WriteLine(
			$"Количество записей журнала: {journal.Count}");
	}
}