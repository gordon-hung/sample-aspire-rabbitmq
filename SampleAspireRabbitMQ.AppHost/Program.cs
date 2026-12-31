
var builder = DistributedApplication.CreateBuilder(args);

var username = builder.AddParameter("username", secret: true);
var password = builder.AddParameter("password", secret: true);
var token = builder.AddParameter("token", secret: true);

var rabbitMQConnection = builder.AddRabbitMQ("RabbitMQConnection", username, password).WithManagementPlugin(port: 15672);

builder.AddDotnetProject("sample-aspire-rabbitmq-clientapp", "../SampleAspireRabbitMQ.ClientApp/SampleAspireRabbitMQ.ClientApp.csproj")
	.WithReference(rabbitMQConnection)
	.WaitFor(rabbitMQConnection)
	.WithEnvironment("RABBITMQ_USERNAME", username)
	.WithEnvironment("RABBITMQ_PASSWORD", password)
	.WithEnvironment("RABBITMQ_TOKEN", token);

builder.AddDotnetProject("sample-aspire-rabbitmq-serviceapp", "../SampleAspireRabbitMQ.ServiceApp/SampleAspireRabbitMQ.ServiceApp.csproj")
	.WithReference(rabbitMQConnection)
	.WaitFor(rabbitMQConnection)
	.WithEnvironment("RABBITMQ_USERNAME", username)
	.WithEnvironment("RABBITMQ_PASSWORD", password)
	.WithEnvironment("RABBITMQ_TOKEN", token);

await builder.Build().RunAsync().ConfigureAwait(false);
