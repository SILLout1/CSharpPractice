using CSharpPractice.Linq.Task1.Models;

namespace CSharpPractice.Linq.Task1.Services;

/// <summary>
/// Формирует аналитические отчёты интернет-магазина.
/// </summary>
public static class StoreAnalyticsService
{
	/// <summary>
	/// Формирует итоговый аналитический отчёт.
	/// </summary>
	/// <param name="categories">Категории товаров.</param>
	/// <param name="suppliers">Поставщики товаров.</param>
	/// <param name="products">Товары магазина.</param>
	/// <param name="orders">Заказы магазина.</param>
	/// <param name="minPrice">Минимальная цена.</param>
	/// <param name="maxPrice">Максимальная цена.</param>
	/// <param name="categoryId">Идентификатор категории.</param>
	/// <param name="searchText">Строка поиска.</param>
	/// <param name="pageNumber">Номер страницы.</param>
	/// <param name="pageSize">Размер страницы.</param>
	/// <returns>Итоговый отчёт магазина.</returns>
	public static StoreAnalyticsReport BuildReport(
		IEnumerable<Category> categories,
		IEnumerable<Supplier> suppliers,
		IEnumerable<Product> products,
		IEnumerable<Order> orders,
		decimal? minPrice,
		decimal? maxPrice,
		int? categoryId,
		string? searchText,
		int pageNumber,
		int pageSize)
	{
		ArgumentNullException.ThrowIfNull(categories);
		ArgumentNullException.ThrowIfNull(suppliers);
		ArgumentNullException.ThrowIfNull(products);
		ArgumentNullException.ThrowIfNull(orders);

		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
			pageNumber);
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
			pageSize);

		if (minPrice.HasValue && maxPrice.HasValue
			&& minPrice.Value > maxPrice.Value)
		{
			throw new ArgumentException(
				"Минимальная цена превышает максимальную.");
		}

		// Сохраняем исходные данные для повторных запросов.
		// Это позволяет избежать повторного обхода источников.
		var categorySnapshot = categories.ToArray();
		var supplierSnapshot = suppliers.ToArray();
		var productSnapshot = products.ToArray();
		var orderSnapshot = orders.ToArray();

		ValidateData(productSnapshot, orderSnapshot);

		List<ProductCatalogItem> catalogPage = BuildCatalogPage(
			categorySnapshot,
			supplierSnapshot,
			productSnapshot,
			minPrice,
			maxPrice,
			categoryId,
			searchText,
			pageNumber,
			pageSize);

		List<CategoryStockReport> categoryReports =
			BuildCategoryReports(
				categorySnapshot, productSnapshot);

		List<ProductSalesReport> topSellingProducts =
			BuildSalesReport(productSnapshot, orderSnapshot);

		int activeProducts = productSnapshot.Count(
			static product => product.IsActive);

		int outOfStockProducts = productSnapshot.Count(
			static product => product.StockQuantity == 0);

		decimal totalStockValue = productSnapshot.Sum(
			static product =>
				product.Price * product.StockQuantity);

		decimal? averageActiveProductPrice = productSnapshot
			.Where(static product => product.IsActive)
			.Average(static product => (decimal?)product.Price);

		return new StoreAnalyticsReport(
			productSnapshot.Length,
			activeProducts,
			outOfStockProducts,
			totalStockValue,
			averageActiveProductPrice,
			catalogPage,
			categoryReports,
			topSellingProducts);
	}

	/// <summary>
	/// Проверяет корректность товаров и строк заказов.
	/// </summary>
	/// <param name="products">Товары магазина.</param>
	/// <param name="orders">Заказы магазина.</param>
	private static void ValidateData(
		IEnumerable<Product> products,
		IEnumerable<Order> orders)
	{
		// Для подготовленных тестовых данных All вернёт true.
		bool allPricesValid = products.All(
			static product => product.Price >= 0);

		if (!allPricesValid)
		{
			throw new ArgumentException(
				"Цена товара не может быть отрицательной.",
				nameof(products));
		}

		bool allStocksValid = products.All(
			static product => product.StockQuantity >= 0);

		if (!allStocksValid)
		{
			throw new ArgumentException(
				"Остаток товара не может быть отрицательным.",
				nameof(products));
		}

		bool allOrderItemsValid = orders
			.SelectMany(static order => order.Items)
			.All(static item =>
				item.Quantity > 0 && item.UnitPrice >= 0);

		if (!allOrderItemsValid)
		{
			throw new ArgumentException(
				"Некорректная цена или количество в заказе.",
				nameof(orders));
		}
	}

	/// <summary>
	/// Формирует страницу каталога товаров.
	/// </summary>
	/// <param name="categories">Категории товаров.</param>
	/// <param name="suppliers">Поставщики товаров.</param>
	/// <param name="products">Товары магазина.</param>
	/// <param name="minPrice">Минимальная цена.</param>
	/// <param name="maxPrice">Максимальная цена.</param>
	/// <param name="categoryId">Идентификатор категории.</param>
	/// <param name="searchText">Строка поиска.</param>
	/// <param name="pageNumber">Номер страницы.</param>
	/// <param name="pageSize">Размер страницы.</param>
	/// <returns>Страница каталога.</returns>
	private static List<ProductCatalogItem> BuildCatalogPage(
		IEnumerable<Category> categories,
		IEnumerable<Supplier> suppliers,
		IEnumerable<Product> products,
		decimal? minPrice,
		decimal? maxPrice,
		int? categoryId,
		string? searchText,
		int pageNumber,
		int pageSize)
	{
		IEnumerable<Product> filteredProducts = products;

		filteredProducts = filteredProducts
			.Where(static product => product.IsActive);

		if (minPrice.HasValue)
		{
			filteredProducts = filteredProducts.Where(
				product => product.Price >= minPrice.Value);
		}

		if (maxPrice.HasValue)
		{
			filteredProducts = filteredProducts.Where(
				product => product.Price <= maxPrice.Value);
		}

		if (categoryId.HasValue)
		{
			filteredProducts = filteredProducts.Where(
				product => product.CategoryId == categoryId.Value);
		}

		if (!string.IsNullOrWhiteSpace(searchText))
		{
			filteredProducts = filteredProducts.Where(
				product => product.Name.Contains(
					searchText,
					StringComparison.OrdinalIgnoreCase));
		}

		filteredProducts = filteredProducts.Where(
			static product => product.StockQuantity > 0);

		var catalog =
			from product in filteredProducts
			join category in categories
				on product.CategoryId equals category.Id
				into categoryGroup
			from category in categoryGroup.DefaultIfEmpty()
			join supplier in suppliers
				on product.SupplierId equals (int?)supplier.Id
				into supplierGroup
			from supplier in supplierGroup.DefaultIfEmpty()
			select new ProductCatalogItem(
				product.Id,
				product.Name,
				category?.Name ?? "Неизвестная категория",
				supplier?.Name ?? "Не указан",
				product.Price,
				decimal.Round(
					product.Price * 1.2m,
					2,
					MidpointRounding.AwayFromZero),
				GetStockStatus(product.StockQuantity),
				product.IsActive);

		var sortedCatalog = catalog
			.OrderBy(static item => item.Price)
			.ThenBy(static item => item.Name)
			.ThenBy(static item => item.Id);

		long offset = (long)(pageNumber - 1) * pageSize;

		if (offset > int.MaxValue)
		{
			return [];
		}

		return sortedCatalog
			.Skip((int)offset)
			.Take(pageSize)
			.ToList();
	}

	/// <summary>
	/// Определяет статус наличия товара.
	/// </summary>
	/// <param name="stockQuantity">Остаток товара.</param>
	/// <returns>Статус наличия.</returns>
	private static string GetStockStatus(int stockQuantity)
	{
		return stockQuantity switch
		{
			0 => "Нет в наличии",
			<= 5 => "Мало осталось",
			_ => "В наличии"
		};
	}

	/// <summary>
	/// Формирует отчёты по остаткам всех категорий.
	/// </summary>
	/// <param name="categories">Категории товаров.</param>
	/// <param name="products">Товары магазина.</param>
	/// <returns>Отчёты по категориям.</returns>
	private static List<CategoryStockReport>
		BuildCategoryReports(
			IEnumerable<Category> categories,
			IEnumerable<Product> products)
	{
		var categoryReports =
			from category in categories
			join product in products
				on category.Id equals product.CategoryId
				into categoryProducts
			orderby category.Name
			select new CategoryStockReport(
				category.Name,
				categoryProducts.Count(),
				categoryProducts.Count(
					static product => product.IsActive),
				categoryProducts.Count(
					static product => product.StockQuantity > 0),
				categoryProducts.Sum(
					static product => product.StockQuantity),
				categoryProducts.Sum(
					static product =>
						product.Price * product.StockQuantity),
				categoryProducts.Average(
					static product => (decimal?)product.Price),
				categoryProducts.Min(
					static product => (decimal?)product.Price),
				categoryProducts.Max(
					static product => (decimal?)product.Price));

		return categoryReports.ToList();
	}

	/// <summary>
	/// Формирует рейтинг пяти наиболее доходных товаров.
	/// </summary>
	/// <param name="products">Товары магазина.</param>
	/// <param name="orders">Заказы магазина.</param>
	/// <returns>Рейтинг продаж.</returns>
	private static List<ProductSalesReport> BuildSalesReport(
		IEnumerable<Product> products,
		IEnumerable<Order> orders)
	{
		var orderLines = orders.SelectMany(
			static order => order.Items,
			static (order, item) => new
			{
				OrderId = order.Id,
				OrderDate = order.CreatedAt,
				item.ProductId,
				item.Quantity,
				item.UnitPrice,
				LineTotal = item.Quantity * item.UnitPrice
			});

		var sales = orderLines.Join(
			products,
			static line => line.ProductId,
			static product => product.Id,
			static (line, product) => new
			{
				line.OrderId,
				ProductId = product.Id,
				ProductName = product.Name,
				line.Quantity,
				line.LineTotal
			});

		return [.. sales
			.GroupBy(static item => new
			{
				item.ProductId,
				item.ProductName
			})
			.Select(static group => new ProductSalesReport(
				group.Key.ProductId,
				group.Key.ProductName,
				group.Sum(static item => item.Quantity),
				group.Select(static item => item.OrderId)
					.Distinct()
					.Count(),
				group.Sum(static item => item.LineTotal)))
			.OrderByDescending(static item => item.Revenue)
			.ThenByDescending(static item => item.TotalQuantity)
			.ThenBy(static item => item.ProductName)
			.ThenBy(static item => item.ProductId)
			.Take(5)];
	}
}