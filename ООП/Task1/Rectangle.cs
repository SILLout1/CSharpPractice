namespace CSharpPractice.Oop.Task1;

/// <summary>
/// Представляет прямоугольник.
/// </summary>
internal class Rectangle
{
	/// <summary>
	/// Координата X левого верхнего угла.
	/// </summary>
	public decimal X { get; }

	/// <summary>
	/// Координата Y левого верхнего угла.
	/// </summary>
	public decimal Y { get; }

	/// <summary>
	/// Ширина прямоугольника.
	/// </summary>
	public decimal Width { get; }

	/// <summary>
	/// Высота прямоугольника.
	/// </summary>
	public decimal Height { get; }

	/// <summary>
	/// Площадь прямоугольника.
	/// </summary>
	public decimal Area => Width * Height;

	/// <summary>
	/// Периметр прямоугольника.
	/// </summary>
	public decimal Perimeter => 2 * (Width + Height);

	/// <summary>
	/// Инициализирует экземпляр прямоугольника.
	/// </summary>
	/// <param name="x">Координата X.</param>
	/// <param name="y">Координата Y.</param>
	/// <param name="width">Ширина.</param>
	/// <param name="height">Высота.</param>
	public Rectangle(
		decimal x,
		decimal y,
		decimal width,
		decimal height)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(x);
		ArgumentOutOfRangeException.ThrowIfNegative(y);
		ArgumentOutOfRangeException.ThrowIfNegative(width);
		ArgumentOutOfRangeException.ThrowIfNegative(height);

		X = x;
		Y = y;
		Width = width;
		Height = height;
	}
}