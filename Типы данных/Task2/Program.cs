using System.Text;

namespace CSharpPractice.DataTypes.Task2;

/// <summary>
/// Выводит ромб из символов x.
/// </summary>
internal static class Program
{
	/// <summary>
	/// Запускает программу.
	/// </summary>
	private static void Main()
	{
		PrintDiamond(5);
	}

	/// <summary>
	/// Выводит пустой внутри ромб заданного размера.
	/// </summary>
	/// <param name="size">Длина диагонали ромба.</param>
	private static void PrintDiamond(int size)
	{
		int middle = size / 2;

		for (var row = 0; row < size; row++)
		{
			var line = new StringBuilder();

			for (var column = 0; column < size; column++)
			{
				int distance = Math.Abs(row - middle)
					+ Math.Abs(column - middle);

				if (distance == middle)
				{
					line.Append('x');
				}
				else
				{
					line.Append(' ');
				}
			}

			Console.WriteLine(line.ToString().TrimEnd());
		}
	}
}