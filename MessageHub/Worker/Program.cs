using ChatFusion.MessageHub.Worker.Handlers;
using ChatFusion.MessageHub.Worker.Options;
using ChatFusion.MessageHub.Data;
using ChatFusion.MessageHub.Data.Handlers;
using ChatFusion.Shared.Options;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("MessageHub") ?? throw new InvalidOperationException("Не задана строка подключения ConnectionStrings:MessageHub");
builder.Services.AddOptions<KafkaOptions>().Bind(builder.Configuration.GetSection(KafkaOptions.SectionName)).Validate(o => !string.IsNullOrWhiteSpace(o.BootstrapServers) && !string.IsNullOrWhiteSpace(o.IncomingTopic), "Не заданы адрес Kafka или топик").ValidateOnStart();
builder.Services.AddOptions<ConsumerOptions>().Bind(builder.Configuration.GetSection(ConsumerOptions.SectionName)).Validate(o => !string.IsNullOrWhiteSpace(o.GroupId), "Не задана группа потребителей Kafka").ValidateOnStart();
builder.Services.AddDbContext<HubDbContext>(options => HubDatabaseConfiguration.Configure(options, connectionString));
builder.Services.AddScoped<IncomingMessageHandler>();
builder.Services.AddHostedService<IncomingMessageConsumer>();

using var host = builder.Build();
await host.RunAsync();
