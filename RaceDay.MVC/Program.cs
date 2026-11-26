using RaceDay.MVC.Services;

var builder = WebApplication.CreateBuilder(args);

// ===== MVC ===== //
builder.Services.AddControllersWithViews();

// ===== Session ===== //
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ===== API Client ===== //
builder.Services.AddHttpClient<ApiClient>(client =>
{
    
    // If 5162 doesn't work, try 7139 but make sure it says https://
    client.BaseAddress = new Uri("http://host.docker.internal:5162/");
})
.ConfigurePrimaryHttpMessageHandler(() =>
{
    var handler = new HttpClientHandler
    {
        UseCookies = true,
        CookieContainer = new System.Net.CookieContainer(),
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    };
    return handler;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles(); 
app.UseRouting();     

app.UseSession();
app.UseAuthorization(); 
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();