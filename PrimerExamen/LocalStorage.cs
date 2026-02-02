using System.Text.Json;

namespace PrimerExamen;

public static class LocalStorage
{
	private static readonly string filePath =
		Path.Combine(FileSystem.AppDataDirectory, "tareas.json");

	public static async Task SaveAsync<T>(T data)
	{
		var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
		{
			WriteIndented = true
		});

		await File.WriteAllTextAsync(filePath, json);
	}

	public static async Task<T?> LoadAsync<T>()
	{
		if (!File.Exists(filePath))
			return default;

		var json = await File.ReadAllTextAsync(filePath);
		return JsonSerializer.Deserialize<T>(json);
	}
}
