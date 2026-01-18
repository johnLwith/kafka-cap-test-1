var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCap(x =>
{
    x.UseMySql("Server=localhost;Port=3306;Database=capdb;User=capuser;Password=cappass;");
    x.UseKafka("localhost:9092");
    x.DefaultGroupName = "cap_example_group";
});

//builder.Services.AddCap(x =>
//{
//    x.UseMySql("Server=localhost;Port=3306;Database=capdb;User=capuser;Password=cappass;");
//    x.UseKafka("localhost:9092");
//    x.DefaultGroupName = "cap_example_group2";
//});

// Register CAP subscribers
builder.Services.AddScoped<CapExample.EmailService>();
builder.Services.AddScoped<CapExample.InventoryService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
