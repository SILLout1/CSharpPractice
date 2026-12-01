namespace CSharpPractice.Linq.Task1.Models;

/// <summary>
/// Представляет товарную позицию заказа.
/// </summary>
/// <param name="ProductId">Идентификатор товара.</param>
/// <param name="Quantity">Количество товара.</param>
/// <param name="UnitPrice">Цена единицы товара.</param>
public sealed record OrderItem(
	int ProductId,
	int Quantity,
	decimal UnitPrice);