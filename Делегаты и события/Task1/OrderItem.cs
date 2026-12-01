namespace CSharpPractice.Delegates.Task1;

/// <summary>
/// Представляет товарную позицию заказа.
/// </summary>
/// 

/// <remarks>
/// Создаёт товарную позицию.
/// </remarks>
/// <param name="name">Наименование товара.</param>
/// <param name="price">Цена товара.</param>
/// <param name="quantity">Количество товара.</param>
public sealed class OrderItem(string name, decimal price, int quantity)
{
    /// <summary>
    /// Наименование товара.
    /// </summary>
    public string Name { get; } = name;

    /// <summary>
    /// Цена единицы товара.
    /// </summary>
    public decimal Price { get; } = price;

    /// <summary>
    /// Количество единиц товара.
    /// </summary>
    public int Quantity { get; } = quantity;
}