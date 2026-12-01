namespace CSharpPractice.Linq.Task1.Models;

/// <summary>
/// Представляет товар в каталоге.
/// </summary>
/// <param name="Id">Идентификатор товара.</param>
/// <param name="Name">Название товара.</param>
/// <param name="CategoryName">Название категории.</param>
/// <param name="SupplierName">Название поставщика.</param>
/// <param name="Price">Цена товара.</param>
/// <param name="PriceWithTax">Цена с НДС.</param>
/// <param name="StockStatus">Статус наличия.</param>
/// <param name="IsActive">Признак активности.</param>
public sealed record ProductCatalogItem(
	int Id,
	string Name,
	string CategoryName,
	string SupplierName,
	decimal Price,
	decimal PriceWithTax,
	string StockStatus,
	bool IsActive);

/// <summary>
/// Содержит отчёт по остаткам категории.
/// </summary>
/// <param name="CategoryName">Название категории.</param>
/// <param name="ProductCount">Количество товаров.</param>
/// <param name="ActiveProductCount">Активные товары.</param>
/// <param name="InStockProductCount">Товары в наличии.</param>
/// <param name="TotalStockQuantity">Суммарный остаток.</param>
/// <param name="TotalStockValue">Стоимость запасов.</param>
/// <param name="AveragePrice">Средняя цена.</param>
/// <param name="MinPrice">Минимальная цена.</param>
/// <param name="MaxPrice">Максимальная цена.</param>
public sealed record CategoryStockReport(
	string CategoryName,
	int ProductCount,
	int ActiveProductCount,
	int InStockProductCount,
	int TotalStockQuantity,
	decimal TotalStockValue,
	decimal? AveragePrice,
	decimal? MinPrice,
	decimal? MaxPrice);

/// <summary>
/// Содержит отчёт по продажам товара.
/// </summary>
/// <param name="ProductId">Идентификатор товара.</param>
/// <param name="ProductName">Название товара.</param>
/// <param name="TotalQuantity">Проданное количество.</param>
/// <param name="OrdersCount">Количество заказов.</param>
/// <param name="Revenue">Выручка.</param>
public sealed record ProductSalesReport(
	int ProductId,
	string ProductName,
	int TotalQuantity,
	int OrdersCount,
	decimal Revenue);

/// <summary>
/// Содержит итоговый аналитический отчёт магазина.
/// </summary>
/// <param name="TotalProducts">Количество товаров.</param>
/// <param name="ActiveProducts">Активные товары.</param>
/// <param name="OutOfStockProducts">Отсутствующие товары.</param>
/// <param name="TotalStockValue">Стоимость запасов.</param>
/// <param name="AverageActiveProductPrice">
/// Средняя цена активного товара.
/// </param>
/// <param name="CatalogPage">Страница каталога.</param>
/// <param name="Categories">Отчёты по категориям.</param>
/// <param name="TopSellingProducts">Рейтинг продаж.</param>
public sealed record StoreAnalyticsReport(
	int TotalProducts,
	int ActiveProducts,
	int OutOfStockProducts,
	decimal TotalStockValue,
	decimal? AverageActiveProductPrice,
	IReadOnlyList<ProductCatalogItem> CatalogPage,
	IReadOnlyList<CategoryStockReport> Categories,
	IReadOnlyList<ProductSalesReport> TopSellingProducts);