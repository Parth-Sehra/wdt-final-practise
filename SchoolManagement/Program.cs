using Microsoft.EntityFrameworkCore;
using SchoolManagement.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Retrieve the database connection string from configuration.
var connectionString = builder.Configuration
    .GetConnectionString("SchoolContext");

// Register SchoolContext with the SQL Server provider.
// Controllers can receive the context through dependency injection.
builder.Services.AddDbContext<SchoolContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Create a temporary service scope for database seeding.
// No HTTP request scope exists during application startup.
using (var scope = app.Services.CreateScope())
{
    // Retrieve SchoolContext from the dependency injection container.
    var context = scope.ServiceProvider
        .GetRequiredService<SchoolContext>();

    // Populate the database only if it is empty.
    SeedData.Initialize(context);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
