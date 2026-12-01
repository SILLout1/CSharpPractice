namespace CSharpPractice.Delegates.Task1;

/// <summary>
/// Обрабатывает заказы интернет-магазина.
/// </summary>
public sealed class OrderProcessor
{
	/// <summary>
	/// Возникает после завершения обработки заказа.
	/// </summary>
	public event EventHandler<OrderProcessedEventArgs>?
		OrderProcessed;

	/// <summary>
	/// Обрабатывает заказ и рассчитывает его стоимость.
	/// </summary>
	/// <param name="orderId">Идентификатор заказа.</param>
	/// <param name="items">Товарные позиции.</param>
	/// <param name="shouldProcess">Условие обработки.</param>
	/// <param name="transformPrice">Преобразование цены.</param>
	/// <param name="calculateItemTotal">Расчёт стоимости.</param>
	/// <param name="log">Обработчик журналирования.</param>
	/// <returns>Итоговая стоимость заказа.</returns>
	public decimal Process(
		int orderId,
		IEnumerable<OrderItem> items,
		Predicate<OrderItem> shouldProcess,
		Func<decimal, decimal> transformPrice,
		ItemTotalCalculator calculateItemTotal,
		Action<string>? log = null)
	{
		ArgumentNullException.ThrowIfNull(items);
		ArgumentNullException.ThrowIfNull(shouldProcess);
		ArgumentNullException.ThrowIfNull(transformPrice);
		ArgumentNullException.ThrowIfNull(calculateItemTotal);

		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
			orderId);

		var total = 0m;
		var processedItemsCount = 0;

		log?.Invoke($"Начало обработки заказа №{orderId}.");

		foreach (OrderItem item in items)
		{
			ArgumentNullException.ThrowIfNull(item);
			ArgumentOutOfRangeException.ThrowIfNegative(
				item.Price);
			ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
				item.Quantity);

			if (!shouldProcess(item))
			{
				log?.Invoke($"Товар {item.Name} исключён.");

				continue;
			}

			decimal transformedUnitPrice =
				transformPrice(item.Price);

			log?.Invoke(
				$"Исходная цена {item.Name}: {item.Price:F2}.");

			log?.Invoke(
				$"Новая цена: {transformedUnitPrice:F2}.");

			decimal itemTotal = calculateItemTotal(
				item, transformedUnitPrice);

			log?.Invoke(
				$"Стоимость позиции: {itemTotal:F2}.");

			total += itemTotal;
			processedItemsCount++;
		}

		log?.Invoke(
			$"Заказ №{orderId} обработан. Итог: {total:F2}.");

		var eventArgs = new OrderProcessedEventArgs(
			orderId,
			total,
			processedItemsCount,
			DateTimeOffset.Now);

		OnOrderProcessed(eventArgs);

		return total;
	}

	/// <summary>
	/// Уведомляет подписчиков об обработке заказа.
	/// </summary>
	/// <param name="eventArgs">Данные заказа.</param>
	private void OnOrderProcessed(
		OrderProcessedEventArgs eventArgs)
	{
		EventHandler<OrderProcessedEventArgs>? handlers =
			OrderProcessed;

		if (handlers is null)
		{
			return;
		}

		foreach (EventHandler<OrderProcessedEventArgs> handler
			in handlers.GetInvocationList())
		{
			try
			{
				handler(this, eventArgs);
			}
			catch (Exception exception)
				when (exception is not OutOfMemoryException)
			{
				Console.Error.WriteLine(
					$"Ошибка подписчика: {exception.Message}");
			}
		}
	}
}