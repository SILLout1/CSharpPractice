namespace CSharpPractice.Linq.Task1.Models;

/// <summary>
/// Представляет заказ интернет-магазина.
/// </summary>
/// <param name="Id">Идентификатор заказа.</param>
/// <param name="CustomerId">Идентификатор покупателя.</param>
/// <param name="CreatedAt">Дата создания заказа.</param>
/// <param name="Items">Товарные позиции заказа.</param>
public sealed record Order(
	int Id,
	int CustomerId,
	DateTime CreatedAt,
	IReadOnlyList<OrderItem> Items);