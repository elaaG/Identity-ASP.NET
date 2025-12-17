using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TP5Identity.Data;
using TP5Identity.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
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

app.MapRazorPages()
   .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    
    context.Database.EnsureCreated();
    
    if (!context.Produits.Any())
    {
        var products = new List<Produit>
        {
            new Produit { Id = Guid.NewGuid(), Nom = "Product 1", Prix = 9.99 },
            new Produit { Id = Guid.NewGuid(), Nom = "Product 2", Prix = 19.99 },
            new Produit { Id = Guid.NewGuid(), Nom = "Product 3", Prix = 29.99 }
        };
        context.Produits.AddRange(products);
        await context.SaveChangesAsync();
        Console.WriteLine("✓ Products added to database.");
    }
    
    if (!context.Paniers.Any())
    {
        var users = userManager.Users.ToList();
        var products = context.Produits.ToList();
        
        foreach (var user in users)
        {
            var random = new Random();
            var userProducts = products.OrderBy(x => random.Next()).Take(2).ToList();
            
            foreach (var product in userProducts)
            {
                var panier = new PanierParUser
                {
                    Id = Guid.NewGuid(),
                    UserID = user.Id,
                    ProduitId = product.Id
                };
                context.Paniers.Add(panier);
            }
        }
        await context.SaveChangesAsync();
        Console.WriteLine("✓ Products assigned to users.");
    }
}
app.Run();
