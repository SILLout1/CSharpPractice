namespace CSharpPractice.Collections.Task1;

/// <summary>
/// Демонстрирует использование умного стека.
/// </summary>
internal static class Program
{
	/// <summary>
	/// Запускает программу.
	/// </summary>
	private static void Main()
	{
		var stack = new SmartStack<int>();

		Console.WriteLine($"Начальная ёмкость: {stack.Capacity}");

		stack.Push(10);
		stack.Push(20);
		stack.Push(30);
		stack.Push(40);
		stack.Push(50);

		Console.WriteLine($"Количество: {stack.Count}");
		Console.WriteLine($"Ёмкость: {stack.Capacity}");
		Console.WriteLine($"Вершина: {stack.Peek()}");
		Console.WriteLine($"Удалённый элемент: {stack.Pop()}");
		Console.WriteLine($"Ёмкость после удаления: {stack.Capacity}");

		stack.PushRange([60, 70, 80]);

		Console.WriteLine($"Содержит 30: {stack.Contains(30)}");
		Console.WriteLine($"Содержит 100: {stack.Contains(100)}");
		Console.WriteLine($"Элемент по глубине 0: {stack[0]}");
		Console.WriteLine($"Элемент по глубине 1: {stack[1]}");

		Console.WriteLine("Элементы от вершины к основанию:");

		foreach (int item in stack)		
			Console.WriteLine(item);
		
		var customStack = new SmartStack<int>(10);

		Console.WriteLine($"Заданная ёмкость: {customStack.Capacity}");

		var filledStack = new SmartStack<int>([1, 2, 3]);

		Console.WriteLine($"Вершина заполненного стека: {filledStack.Peek()}");

		Console.WriteLine($"Ёмкость заполненного стека: {filledStack.Capacity}");

		try
		{
			customStack.Pop();
		}
		catch (InvalidOperationException exception)
		{
			Console.WriteLine(exception.Message);
		}
	}
}