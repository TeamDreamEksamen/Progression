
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
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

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
        .Uri(new Uri(builder.Configuration["RabbitMQ:BrokerUri"]
                     ?? throw new InvalidOperationException(
                         "RabbitMQ:BrokerUri mangler i konfigurationen")))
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
    
    // ---------- JWT Authentication ----------

    var jwtKey = builder.Configuration["JwtSettings:Key"]
                 ?? throw new InvalidOperationException(
                     "JwtSettings:Key mangler i konfigurationen.");

    if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
    {
        throw new InvalidOperationException(
            "JWT-nøglen skal være mindst 32 bytes.");
    }

    var jwtIssuer = builder.Configuration["JwtSettings:Issuer"]
                    ?? throw new InvalidOperationException(
                        "JwtSettings:Issuer mangler.");

    var jwtAudience = builder.Configuration["JwtSettings:Audience"]
                      ?? throw new InvalidOperationException(
                          "JwtSettings:Audience mangler.");

    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                ValidateAudience = true,
                ValidAudience = jwtAudience,

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)),

                RoleClaimType = "role",
                NameClaimType = "name"
            };
        });

    builder.Services.AddAuthorization();

    var app = builder.Build();

// Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();
    
    app.UseAuthentication();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();

}
catch (Exception ex)
{
    logger.Error(ex, "Stopped program because of exception");
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}
