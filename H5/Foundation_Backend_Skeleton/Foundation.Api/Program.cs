using Foundation.Logic.Szolgaltatasok;
using Foundation.Logic.Vezerlok;

var builder = WebApplication.CreateBuilder(args);

// REST API kontrollerek regisztrálása
builder.Services.AddControllers();

// CORS beállítás a böngészős HTML5 Canvas frontend számára
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Vezérlő objektumok (Foundation.Logic.Vezerlok) DI regisztrációja
builder.Services.AddScoped<TerkepGenerator>();
builder.Services.AddScoped<HarcKezelo>();
builder.Services.AddScoped<AIVezerlo>();
builder.Services.AddScoped<GyozelemEllenorzo>();
builder.Services.AddScoped<Korkezelo>();

// Szolgáltatások (Foundation.Logic.Szolgaltatasok) DI regisztrációja
// Megjegyzés: A Foundation.Data MySQL repository implementációk (IFelhasznaloRepository, IMentesRepository, IBalanceRepository, INaploRepository, IJelszoKezelo) itt kerülnek beregisztrálásra.
builder.Services.AddScoped<HitelesitoSzolgaltatas>();
builder.Services.AddScoped<JatekSzolgaltatas>();
builder.Services.AddScoped<AdminSzolgaltatas>();

var app = builder.Build();

app.UseCors("FrontendPolicy");
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
