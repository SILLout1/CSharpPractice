namespace CSharpPractice.Oop.Task1;

/// <summary>
/// Демонстрирует использование прямоугольника.
/// </summary>
internal static class Program
{
	/// <summary>
	/// Запускает программу.
	/// </summary>
	private static void Main()
	{
		var rectangle = new Rectangle(2, 3, 5, 4);

		Console.WriteLine($"Координата X: {rectangle.X}");
		Console.WriteLine($"Координата Y: {rectangle.Y}");
		Console.WriteLine($"Ширина: {rectangle.Width}");
		Console.WriteLine($"Высота: {rectangle.Height}");
		Console.WriteLine($"Площадь: {rectangle.Area}");
		Console.WriteLine($"Периметр: {rectangle.Perimeter}");

		try
		{
			var invalidRectangle = new Rectangle(2, 3, -5, 4);
		}
		catch (ArgumentOutOfRangeException exception)
		{
			Console.WriteLine(
				$"Недопустимое значение: {exception.ParamName}");
		}
	}
}