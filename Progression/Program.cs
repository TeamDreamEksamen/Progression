
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using Progression.ProgressionRepositories;
using Progression.ProgressionServices;

//Registrerer Guid som standardformat hos driveren
BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

var builder = WebApplication.CreateBuilder(args);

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
