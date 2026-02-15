using System.Data;
using FitForge.Infrastructure;
using FitForge.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

static async Task EnsureUserProfileHealthColumnsAsync(AppDbContext db)
{
    var conn = db.Database.GetDbConnection();
    if (conn.State != ConnectionState.Open)
        await conn.OpenAsync();
    var columns = new List<string>();
    await using (var cmd = conn.CreateCommand())
    {
        cmd.CommandText = "PRAGMA table_info(\"UserProfiles\");";
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            columns.Add(r.GetString(1));
    }
    foreach (var col in new[] { "Allergies", "HealthConditions", "DietaryRestrictions" })
    {
        if (columns.Contains(col)) continue;
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = $"ALTER TABLE \"UserProfiles\" ADD COLUMN \"{col}\" TEXT;";
        await cmd.ExecuteNonQueryAsync();
    }
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    await EnsureUserProfileHealthColumnsAsync(db);
    await DbSeeder.SeedAsync(db);

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    const string adminRole = "Admin";
    if (!await roleManager.RoleExistsAsync(adminRole))
        await roleManager.CreateAsync(new IdentityRole(adminRole));
    var adminEmail = builder.Configuration["Admin:Email"];
    var adminPassword = builder.Configuration["Admin:Password"];
    if (!string.IsNullOrEmpty(adminEmail) && !string.IsNullOrEmpty(adminPassword))
    {
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true, DisplayName = "Admin", CreatedAt = DateTime.UtcNow };
            await userManager.CreateAsync(adminUser, adminPassword);
        }
        if (!await userManager.IsInRoleAsync(adminUser, adminRole))
            await userManager.AddToRoleAsync(adminUser, adminRole);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();

app.Run();
