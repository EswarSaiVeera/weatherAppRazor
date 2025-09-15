var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews(); //to enable controllers with views
var app = builder.Build();

app.UseStaticFiles(); //to use files in wwwroot folder 
app.UseRouting(); //for routing
app.MapControllers(); //tp map the controllers

app.Run();
