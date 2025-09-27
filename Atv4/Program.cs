var builder = WebApplication.CreateBuilder(args);

// Adiciona suporte a Controllers + Views
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Veiculos}/{action=Cadastrar}/{id?}");

app.Run();