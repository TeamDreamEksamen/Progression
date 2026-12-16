
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using NLog;
using NLog.Web;
using Progression.MessageProducer;
using Progression.ProgressionRepositories;
using Progression.ProgressionServices;
using RabbitMQ.AMQP.Client;
using RabbitMQ.AMQP.Client.Impl;

//Registrerer Guid som standardformat hos driveren
BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

var builder = WebApplication.CreateBuilder(args);

//NLog
var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings()
    .GetCurrentClassLogger();
logger.Debug("start min service");

try
{
//RabbitMQ opsættelse
    ConnectionSettings settings = ConnectionSettingsBuilder.Create()
        .Uri(new Uri(builder.Configuration["RabbitMQ:BrokerUri"]))
        .ContainerId("tutorial-send")
        .Build();

//Opretter køen ProgressionQueue
    IEnvironment environment = AmqpEnvironment.Create(settings);
    IConnection connection = await environment.CreateConnectionAsync();

    IManagement management = connection.Management();
    IQueueSpecification queue = management.Queue("ProgressionQueue").Type(QueueType.QUORUM);
    await queue.DeclareAsync();

//Binding til progression
    await management.Exchange("progression-events")
        .Type(ExchangeType.TOPIC)
        .DeclareAsync();

    await management.Binding()
        .SourceExchange("progression-events")
        .DestinationQueue("ProgressionQueue")
        .Key("progression.*")
        .BindAsync();


    builder.Services.AddSingleton<IRabbitMQProducer, RabbitMQProducer>();
    builder.Services.AddSingleton(connection);
//MongoDB opsættelse
    var connectionString = builder.Configuration["MongoDb:ConnectionString"]
                           ?? throw new InvalidOperationException("MongoDb ConnectionString er ikke konfigureret");
    var databaseName = builder.Configuration["MongoDb:DatabaseName"]
                       ?? throw new InvalidOperationException("MongoDb DatabaseName er ikke konfigureret");

    builder.Services.AddSingleton<IMongoClient>(db => new MongoClient(connectionString));

    builder.Services.AddSingleton<IMongoDatabase>(db =>
        db.GetRequiredService<IMongoClient>().GetDatabase(databaseName));

    builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    builder.Services.AddOpenApi();

    builder.Services.AddSingleton<IProgressionRepository, ProgressionRepository>();
    builder.Services.AddSingleton<IProgressionService, ProgressionService>();
    
    //NLog services
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    var app = builder.Build();

// Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();

}
catch (Exception ex)
{
    logger.Error(ex, "Stopped program because of exception");
}
finally
{
    NLog.LogManager.Shutdown();
}