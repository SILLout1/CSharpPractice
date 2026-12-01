namespace CSharpPractice.Linq.Task1.Models;

/// <summary>
/// Представляет поставщика товаров.
/// </summary>
/// <param name="Id">Идентификатор поставщика.</param>
/// <param name="Name">Название поставщика.</param>
/// <param name="Rating">Рейтинг поставщика.</param>
public sealed record Supplier(
	int Id,
	string Name,
	decimal Rating);