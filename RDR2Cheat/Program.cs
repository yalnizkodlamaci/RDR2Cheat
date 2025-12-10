using Infrustructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

int cash = 0;
int mesajHakký = 0;
bool isPurchase = false;

app.MapGet("/PurchaseStatus", () => 
{
    return Results.Ok(isPurchase);
});

app.MapPost("/Mesaj", async (HttpRequest request) =>
{
    Class1 data = new Class1();
    string sendMessage = await new StreamReader(request.Body).ReadToEndAsync();
    data.DataEkle(sendMessage);
    return Results.Ok("Ýþlem Baþarýlý.");
});


app.MapPatch("/ParaEkle" , async (HttpRequest request) =>
{
    cash += 10;
    return Results.Text(cash.ToString());
});

app.MapPatch("/SatýnAl", async (HttpRequest request) =>
{
    cash -= 100;
    isPurchase = true;
    mesajHakký += 5;
    return Results.Text($"{cash},{mesajHakký}");
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
