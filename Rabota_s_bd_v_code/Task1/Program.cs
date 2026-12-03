using Microsoft.Extensions.Configuration;

namespace CSharpPractice.DataAccess.Task1;

/// <summary>
/// Демонстрирует способы работы с базой данных.
/// </summary>
internal static class Program
{
	/// <summary>
	/// Запускает программу.
	/// </summary>
	private static async Task Main()
	{
		IConfiguration configuration = new ConfigurationBuilder()
			.SetBasePath(AppContext.BaseDirectory)
			.AddJsonFile("appsettings.json")
			.AddJsonFile("appsettings.Local.json", optional: true)
			.Build();

		string connectionString =
			configuration.GetConnectionString("Cinema")
			?? throw new InvalidOperationException(
				"Строка подключения не найдена.");

		Console.WriteLine("---ADO.NET---");

		await AdoNetService.RunAsync(connectionString);

		Console.WriteLine();
		Console.WriteLine("---Entity Framework---");

		await EfService.RunAsync(connectionString);
	}
}