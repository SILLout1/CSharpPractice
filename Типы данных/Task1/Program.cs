using System.Globalization;
using System.Text;

namespace CSharpPractice.DataTypes.Task1;

/// <summary>
/// Выполняет расчёт сложных процентов.
/// </summary>
internal static class Program
{
	/// <summary>
	/// Запускает программу.
	/// </summary>
	private static void Main()
	{
		string result = CalculateCompoundInterest(1000, 3, 10);

		Console.WriteLine(result);
	}

	/// <summary>
	/// Формирует строку с расчётом сложных процентов.
	/// </summary>
	/// <param name="initialDeposit">Начальный вклад.</param>
	/// <param name="years">Количество лет.</param>
	/// <param name="interestRate">Годовая ставка.</param>
	/// <returns>Суммы накоплений по годам.</returns>
	private static string CalculateCompoundInterest(
		decimal initialDeposit,
		int years,
		decimal interestRate)
	{
		var result = new StringBuilder();
		decimal amount = initialDeposit;

		for (var year = 1; year <= years; year++)
		{
			amount *= 1 + interestRate / 100;

			string formattedAmount = amount.ToString(
				"F2", CultureInfo.InvariantCulture);

			if (year > 1)			
				result.Append('\n');
			

			result.Append($"Год {year}: {formattedAmount} руб.");
		}

		return result.ToString();
	}
}