using AC2TC.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();

// Register NLP Test Case Generation Service
builder.Services.AddScoped<INlpTestCaseService, NlpTestCaseService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=TestCase}/{action=Create}/{id?}");

// Add a simple health check endpoint
app.MapGet("/health", () => "OK");
app.MapGet("/", () => Results.Redirect("/TestCase/Create"));

app.Run();
