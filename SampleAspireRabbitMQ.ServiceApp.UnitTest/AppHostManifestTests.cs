using System.Reflection;
using System.Text.Json.Nodes;

namespace SampleAspireRabbitMQ.ServiceApp.UnitTest;

/// <summary>
/// Runs the AppHost in manifest mode: it describes its resources in a JSON file and exits without starting any container.
/// </summary>
public sealed class AppHostManifestTests : IDisposable
{
	private readonly string _path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");

	public void Dispose() => File.Delete(_path);

	[Fact]
	public async Task Projects_ReceiveTheirConnectionStrings()
	{
		var entryPoint = Assembly.Load("SampleAspireRabbitMQ.AppHost").EntryPoint!;
		string[] args = ["--publisher", "manifest", "--output-path", _path, "--contentRoot", FindAppHostDirectory()];

		entryPoint.Invoke(null, [args]);

		var resources = JsonNode.Parse(await File.ReadAllTextAsync(_path))!["resources"]!;
		Assert.Equal("{RabbitMQConnection.connectionString}", (string?)resources["sample-aspire-rabbitmq-clientapp"]!["env"]!["ConnectionStrings__RabbitMQConnection"]);
		Assert.Equal("{RabbitMQConnection.connectionString}", (string?)resources["sample-aspire-rabbitmq-serviceapp"]!["env"]!["ConnectionStrings__RabbitMQConnection"]);
	}

	private static string FindAppHostDirectory()
	{
		var directory = new DirectoryInfo(AppContext.BaseDirectory);
		while (!Directory.Exists(Path.Combine(directory.FullName, "SampleAspireRabbitMQ.AppHost", "Properties")))
		{
			directory = directory.Parent ?? throw new DirectoryNotFoundException("SampleAspireRabbitMQ.AppHost");
		}

		return Path.Combine(directory.FullName, "SampleAspireRabbitMQ.AppHost");
	}
}
