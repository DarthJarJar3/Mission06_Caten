using Mission06_Caten.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = Directory.GetCurrentDirectory()
});

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<MovieContext>(options =>
    options.UseSqlite("Data Source=MovieCollection.sqlite"));

var app = builder.Build();

// Seed (populate) the database
// Seed the database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MovieContext>();

    // Ensure database is created
    context.Database.EnsureCreated();

    // Only seed if no categories exist
    if (!context.Categories.Any())
    {
        context.Categories.AddRange(
            new Category { CategoryName = "Action/Adventure" },
            new Category { CategoryName = "Comedy" },
            new Category { CategoryName = "Drama" },
            new Category { CategoryName = "Family" },
            new Category { CategoryName = "Horror/Suspense" },
            new Category { CategoryName = "Miscellaneous" },
            new Category { CategoryName = "Television" },
            new Category { CategoryName = "VHS" }
        );
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
;
app.UseRouting();

app.UseAuthorization();

app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();