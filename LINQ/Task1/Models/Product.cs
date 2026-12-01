namespace CSharpPractice.Linq.Task1.Models;

/// <summary>
/// Представляет товар интернет-магазина.
/// </summary>
/// <param name="Id">Идентификатор товара.</param>
/// <param name="Name">Название товара.</param>
/// <param name="CategoryId">Идентификатор категории.</param>
/// <param name="SupplierId">Идентификатор поставщика.</param>
/// <param name="Price">Цена товара.</param>
/// <param name="StockQuantity">Остаток на складе.</param>
/// <param name="IsActive">Признак активности товара.</param>
/// <param name="CreatedAt">Дата создания товара.</param>
public sealed record Product(
	int Id,
	string Name,
	int CategoryId,
	int? SupplierId,
	decimal Price,
	int StockQuantity,
	bool IsActive,
	DateTime CreatedAt);