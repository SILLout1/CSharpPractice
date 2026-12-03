using Npgsql;

namespace CSharpPractice.DataAccess.Task1;

/// <summary>
/// работа через ado.net
/// </summary>
internal static class AdoNetService
{
	/// <summary>
	/// Выполняет CRUD-операции над фильмом.
	/// </summary>
	/// <param name="connectionString">Строка подключения.</param>
	public static async Task RunAsync(string connectionString)
	{
		await using var connection =
			new NpgsqlConnection(connectionString);

		await connection.OpenAsync();

		// Create — добавление фильма.
		const string insertSql = """
			INSERT INTO movies (title, ticket_price)
			VALUES (@title, @price)
			RETURNING id;
			""";

		await using var insertCommand =
			new NpgsqlCommand(insertSql, connection);

		insertCommand.Parameters.AddWithValue(
			"title", "Тестовый фильм ADO.NET");

		insertCommand.Parameters.AddWithValue("price", 500m);

		int movieId = (int)(await insertCommand.ExecuteScalarAsync()
			?? throw new InvalidOperationException(
				"Не удалось получить идентификатор фильма."));

		Console.WriteLine($"Добавлен фильм с ID {movieId}.");

		// Read — получение фильма.
		const string selectSql = """
			SELECT title, ticket_price
			FROM movies
			WHERE id = @id;
			""";

		await using var selectCommand =
			new NpgsqlCommand(selectSql, connection);

		selectCommand.Parameters.AddWithValue("id", movieId);

		await using (var reader = await selectCommand.ExecuteReaderAsync())
		{
			if (await reader.ReadAsync())
			{
				Console.WriteLine(
					$"{reader.GetString(0)}: {reader.GetDecimal(1)}");
			}
		}

		// Update — изменение стоимости билета.
		const string updateSql = """
			UPDATE movies
			SET ticket_price = @price
			WHERE id = @id;
			""";

		await using var updateCommand =
			new NpgsqlCommand(updateSql, connection);

		updateCommand.Parameters.AddWithValue("price", 750m);
		updateCommand.Parameters.AddWithValue("id", movieId);

		int updatedRows = await updateCommand.ExecuteNonQueryAsync();

		Console.WriteLine($"Изменено записей: {updatedRows}.");

		// Delete — удаление тестового фильма.
		const string deleteSql = """
			DELETE FROM movies
			WHERE id = @id;
			""";

		await using var deleteCommand =
			new NpgsqlCommand(deleteSql, connection);

		deleteCommand.Parameters.AddWithValue("id", movieId);

		int deletedRows = await deleteCommand.ExecuteNonQueryAsync();

		Console.WriteLine($"Удалено записей: {deletedRows}.");
	}
}