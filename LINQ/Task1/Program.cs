using CSharpPractice.Linq.Task1.Data;
using CSharpPractice.Linq.Task1.Models;
using CSharpPractice.Linq.Task1.Services;

namespace CSharpPractice.Linq.Task1;

/// <summary>
/// Демонстрирует аналитику интернет-магазина.
/// </summary>
internal static class Program
{
	/// <summary>
	/// Запускает программу.
	/// </summary>
	private static void Main()
	{
		List<Category> categories =
			TestDataFactory.CreateCategories();

		List<Supplier> suppliers =
			TestDataFactory.CreateSuppliers();

		List<Product> products =
			TestDataFactory.CreateProducts();

		List<Order> orders =
			TestDataFactory.CreateOrders();

		StoreAnalyticsReport report =
			StoreAnalyticsService.BuildReport(
				categories,
				suppliers,
				products,
				orders,
				minPrice: null,
				maxPrice: null,
				categoryId: null,
				searchText: null,
				pageNumber: 1,
				pageSize: 10);

		PrintReport(report);
		PrintPriceRanges(products);
		DemonstrateChecks(products, categories);
		DemonstrateDeferredExecution(products);
		DemonstrateProviders(products);

		StoreAnalyticsReport filteredReport =
			StoreAnalyticsService.BuildReport(
				categories,
				suppliers,
				products,
				orders,
				minPrice: 500m,
				maxPrice: 2500m,
				categoryId: 2,
				searchText: "ЧЕХОЛ",
				pageNumber: 2,
				pageSize: 1);

		Console.WriteLine();
		Console.WriteLine("Результат поиска, страница 2:");

		PrintCatalog(filteredReport.CatalogPage);
	}

	/// <summary>
	/// Выводит итоговый аналитический отчёт.
	/// </summary>
	/// <param name="report">Отчёт магазина.</param>
	private static void PrintReport(StoreAnalyticsReport report)
	{
		Console.WriteLine("=== Общие показатели ===");

		Console.WriteLine(
			$"Всего товаров: {report.TotalProducts}");

		Console.WriteLine(
			$"Активных товаров: {report.ActiveProducts}");

		Console.WriteLine(
			$"Нет в наличии: {report.OutOfStockProducts}");

		Console.WriteLine(
			$"Стоимость запасов: {report.TotalStockValue:F2}");

		string averagePrice =
			FormatPrice(report.AverageActiveProductPrice);

		Console.WriteLine(
			$"Средняя цена активного товара: {averagePrice}");

		Console.WriteLine();
		Console.WriteLine("=== Каталог товаров ===");

		PrintCatalog(report.CatalogPage);

		Console.WriteLine();
		Console.WriteLine("=== Отчёт по категориям ===");

		foreach (CategoryStockReport category in report.Categories)
		{
			Console.WriteLine(category.CategoryName);

			Console.WriteLine(
				$"Всего товаров: {category.ProductCount}");

			Console.WriteLine(
				$"Активных: {category.ActiveProductCount}");

			Console.WriteLine(
				$"В наличии: {category.InStockProductCount}");

			Console.WriteLine(
				$"Суммарный остаток: {category.TotalStockQuantity}");

			Console.WriteLine(
				$"Стоимость запасов: {category.TotalStockValue:F2}");

			Console.WriteLine(
				$"Средняя цена: {FormatPrice(category.AveragePrice)}");

			Console.WriteLine(
				$"Минимальная цена: {FormatPrice(category.MinPrice)}");

			Console.WriteLine(
				$"Максимальная цена: {FormatPrice(category.MaxPrice)}");

			Console.WriteLine();
		}

		Console.WriteLine("=== Топ-5 продаж ===");

		foreach (ProductSalesReport item in report.TopSellingProducts)
		{
			Console.WriteLine(item.ProductName);

			Console.WriteLine(
				$"Продано единиц: {item.TotalQuantity}");

			Console.WriteLine(
				$"Количество заказов: {item.OrdersCount}");

			Console.WriteLine($"Выручка: {item.Revenue:F2}");
			Console.WriteLine();
		}
	}

	/// <summary>
	/// Выводит страницу каталога товаров.
	/// </summary>
	/// <param name="catalog">Товары каталога.</param>
	private static void PrintCatalog(
		IEnumerable<ProductCatalogItem> catalog)
	{
		foreach (ProductCatalogItem item in catalog)
		{
			Console.WriteLine($"ID: {item.Id}, {item.Name}");
			Console.WriteLine($"Категория: {item.CategoryName}");
			Console.WriteLine($"Поставщик: {item.SupplierName}");
			Console.WriteLine($"Цена: {item.Price:F2}");
			Console.WriteLine($"Цена с НДС: {item.PriceWithTax:F2}");
			Console.WriteLine($"Статус: {item.StockStatus}");
			Console.WriteLine($"Активен: {item.IsActive}");
			Console.WriteLine();
		}
	}

	/// <summary>
	/// Выводит группировку по ценовым диапазонам.
	/// </summary>
	/// <param name="products">Товары магазина.</param>
	private static void PrintPriceRanges(
		IEnumerable<Product> products)
	{
		Console.WriteLine("=== Ценовые диапазоны ===");

		var priceGroups = products
			.GroupBy(static product => new
			{
				product.CategoryId,
				LowerBound =
					decimal.Floor(product.Price / 500m) * 500m
			})
			.OrderBy(static group => group.Key.CategoryId)
			.ThenBy(static group => group.Key.LowerBound);

		foreach (var group in priceGroups)
		{
			decimal lowerBound = group.Key.LowerBound;
			decimal upperBound = lowerBound + 500m;

			Console.WriteLine(
				$"Категория: {group.Key.CategoryId}");

			Console.WriteLine(
				$"Диапазон: [{lowerBound}; {upperBound})");

			Console.WriteLine(
				$"Количество товаров: {group.Count()}");

			Console.WriteLine();
		}
	}

	/// <summary>
	/// Демонстрирует методы проверки и поиска.
	/// </summary>
	/// <param name="products">Товары магазина.</param>
	/// <param name="categories">Категории товаров.</param>
	private static void DemonstrateChecks(
		IEnumerable<Product> products,
		IEnumerable<Category> categories)
	{
		Console.WriteLine("=== Проверки и поиск ===");

		bool hasOutOfStockProducts = products.Any(
			static product => product.StockQuantity == 0);

		bool allPricesValid = products.All(
			static product => product.Price >= 0);

		Product? expensiveProduct = products.FirstOrDefault(
			static product => product.Price > 100_000m);

		Category category = categories.Single(
			static category => category.Id == 1);

		Console.WriteLine(
			$"Есть товары без остатка: {hasOutOfStockProducts}");

		Console.WriteLine(
			$"Все цены корректны: {allPricesValid}");

		string expensiveProductName =
			expensiveProduct?.Name ?? "Не найден";

		Console.WriteLine(
			$"Товар дороже 100000: {expensiveProductName}");

		Console.WriteLine($"Категория с ID 1: {category.Name}");
	}

	/// <summary>
	/// Демонстрирует отложенное выполнение запросов.
	/// </summary>
	/// <param name="products">Товары магазина.</param>
	private static void DemonstrateDeferredExecution(
		IEnumerable<Product> products)
	{
		Console.WriteLine();
		Console.WriteLine("=== Отложенное выполнение ===");

		// Создаём отдельную коллекцию, не меняя исходную.
		var localProducts = products.ToList();

		var query = localProducts.Where(
			static product => product.Price > 100_000m);

		// Материализуем снимок результата до изменения списка.
		var snapshot = query.ToList();

		localProducts.Add(new Product(
			21,
			"Игровой компьютер",
			1,
			1,
			150_000m,
			2,
			true,
			new DateTime(2026, 1, 15)));

		Console.WriteLine(
			$"Количество в текущем запросе: {query.Count()}");

		Console.WriteLine(
			$"Количество в снимке: {snapshot.Count}");
	}

	/// <summary>
	/// Демонстрирует особенности LINQ-провайдеров.
	/// </summary>
	/// <param name="products">Товары магазина.</param>
	private static void DemonstrateProviders(
		IEnumerable<Product> products)
	{
		Console.WriteLine();
		Console.WriteLine("=== LINQ-провайдеры ===");

		// IEnumerable использует исполняемые делегаты.
		IEnumerable<Product> enumerableProducts = products;

		var enumerableQuery = enumerableProducts.Where(
			static product => product.Price >= 1000m);

		// IQueryable представляет запрос деревом выражений.
		// AsQueryable не создаёт SQL и не подключает БД.
		IQueryable<Product> queryableProducts =
			products.AsQueryable();

		var queryableQuery = queryableProducts.Where(
			product => product.Price >= 1000m);

		// AsEnumerable переводит последующие операции
		// на методы LINQ to Objects.
		// Сам вызов AsEnumerable не материализует данные.
		var localQuery = queryableQuery
			.AsEnumerable()
			.Where(static product => product.StockQuantity > 0);

		Console.WriteLine(
			$"IEnumerable: {enumerableQuery.Count()}");

		Console.WriteLine(
			$"IQueryable: {queryableQuery.Count()}");

		Console.WriteLine(
			$"После AsEnumerable: {localQuery.Count()}");

		Console.WriteLine(
			"Все запросы выполняются над данными в памяти.");
	}

	/// <summary>
	/// Форматирует цену для вывода в консоль.
	/// </summary>
	/// <param name="price">Цена товара.</param>
	/// <returns>Строковое представление цены.</returns>
	private static string FormatPrice(decimal? price)
	{
		return price?.ToString("F2") ?? "Нет данных";
	}
}