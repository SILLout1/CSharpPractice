using CSharpPractice.Linq.Task1.Models;

namespace CSharpPractice.Linq.Task1.Data;

/// <summary>
/// Формирует тестовые данные интернет-магазина.
/// </summary>
internal static class TestDataFactory
{
	/// <summary>
	/// Создаёт категории товаров.
	/// </summary>
	/// <returns>Список категорий.</returns>
	public static List<Category> CreateCategories()
	{
		return
		[
			new(1, "Электроника"),
			new(2, "Аксессуары"),
			new(3, "Канцелярия"),
			new(4, "Бытовая техника")
		];
	}

	/// <summary>
	/// Создаёт поставщиков товаров.
	/// </summary>
	/// <returns>Список поставщиков.</returns>
	public static List<Supplier> CreateSuppliers()
	{
		return
		[
			new(1, "TechStore", 4.8m),
			new(2, "Digital", 4.5m),
			new(3, "Accessories", 4.7m),
			new(4, "OfficeMarket", 4.3m),
			new(5, "HomeStore", 4.9m)
		];
	}

	/// <summary>
	/// Создаёт товары интернет-магазина.
	/// </summary>
	/// <returns>Список товаров.</returns>
	public static List<Product> CreateProducts()
	{
		var createdAt = new DateTime(2026, 1, 15);

		return
		[
			new(1, "Ноутбук", 1, 1,
				120000m, 3, true, createdAt),
			new(2, "Монитор", 1, 1,
				15000m, 8, true, createdAt),
			new(3, "Мышь", 1, 2,
				1000m, 12, true, createdAt),
			new(4, "Клавиатура", 1, 2,
				1000m, 5, true, createdAt),
			new(5, "Наушники", 1, 2,
				3000m, 0, true, createdAt),
			new(6, "Веб-камера", 1, 1,
				4000m, 7, false, createdAt),
			new(7, "Кабель", 1, null,
				500m, 20, true, createdAt),
			new(8, "Чехол", 2, 3,
				500m, 4, true, createdAt),
			new(9, "Зарядное устройство", 2, 3,
				1500m, 10, true, createdAt),
			new(10, "Чехол", 2, 3,
				500m, 6, true, createdAt),
			new(11, "Сумка", 2, 3,
				2000m, 3, true, createdAt),
			new(12, "Подставка", 2, 3,
				1500m, 0, true, createdAt),
			new(13, "Коврик", 2, 3,
				500m, 8, true, createdAt),
			new(14, "USB-разветвитель", 2, 2,
				2500m, 2, true, createdAt),
			new(15, "Блокнот", 3, 4,
				100m, 30, true, createdAt),
			new(16, "Ручка", 3, 4,
				100m, 50, true, createdAt),
			new(17, "Бумага", 3, 4,
				400m, 9, true, createdAt),
			new(18, "Папка", 3, 4,
				200m, 4, true, createdAt),
			new(19, "Степлер", 3, 4,
				500m, 6, true, createdAt),
			new(20, "Органайзер", 99, 4,
				800m, 2, true, createdAt)
		];
	}

	/// <summary>
	/// Создаёт заказы интернет-магазина.
	/// </summary>
	/// <returns>Список заказов.</returns>
	public static List<Order> CreateOrders()
	{
		var createdAt = new DateTime(2026, 2, 1);

		return
		[
			new(1, 1, createdAt,
			[
				new(1, 1, 120000m),
				new(3, 2, 1000m),
				new(3, 1, 900m)
			]),
			new(2, 2, createdAt.AddDays(1),
			[
				new(2, 1, 15000m),
				new(4, 2, 1000m),
				new(7, 3, 500m)
			]),
			new(3, 1, createdAt.AddDays(2),
			[
				new(1, 1, 119000m),
				new(9, 2, 1500m),
				new(15, 5, 100m)
			]),
			new(4, 3, createdAt.AddDays(3),
			[
				new(2, 2, 15000m),
				new(11, 1, 2000m),
				new(16, 3, 100m)
			]),
			new(5, 4, createdAt.AddDays(4),
			[
				new(3, 1, 1000m),
				new(8, 2, 500m),
				new(17, 2, 400m)
			]),
			new(6, 2, createdAt.AddDays(5),
			[
				new(4, 1, 1000m),
				new(10, 1, 500m),
				new(18, 2, 200m)
			]),
			new(7, 5, createdAt.AddDays(6),
			[
				new(14, 2, 2500m),
				new(13, 1, 500m),
				new(19, 1, 500m)
			]),
			new(8, 3, createdAt.AddDays(7),
			[
				new(2, 1, 14500m),
				new(7, 1, 500m),
				new(15, 4, 100m)
			])
		];
	}
}