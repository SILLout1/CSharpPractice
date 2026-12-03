using CSharpPractice.DataAccess.Task1.Models;
using Microsoft.EntityFrameworkCore;

namespace CSharpPractice.DataAccess.Task1;

/// <summary>
/// Демонстрирует работу с БД через Entity Framework.
/// </summary>
internal static class EfService
{
	/// <summary>
	/// Выполняет CRUD-операции над фильмом.
	/// </summary>
	/// <param name="connectionString">Строка подключения.</param>
	public static async Task RunAsync(string connectionString)
	{
		var options = new DbContextOptionsBuilder<CinemaContext>()
			.UseNpgsql(connectionString)
			.Options;

		await using var context = new CinemaContext(options);

		// Create — добавление фильма.
		var movie1 = new Movie
		{
			Title = "Тестовый фильм EF",
			TicketPrice = 500m,
			IsActive = true
		};

		context.Movies.Add(movie1);

		await context.SaveChangesAsync();

		Console.WriteLine($"Добавлен фильм с ID {movie1.Id}.");

		// Read — получение фильма.
		Movie savedMovie = await context.Movies
			.SingleAsync(item => item.Id == movie1.Id);

		Console.WriteLine($"{savedMovie.Title}: {savedMovie.TicketPrice}");

		// Update — изменение стоимости билета.
		movie1.TicketPrice = 750m;

		await context.SaveChangesAsync();

		Console.WriteLine($"Новая цена: {movie1.TicketPrice}.");

		// Delete — удаление тестового фильма.
		context.Movies.Remove(movie1);

		await context.SaveChangesAsync();

		Console.WriteLine("Фильм удалён.");
	}
}