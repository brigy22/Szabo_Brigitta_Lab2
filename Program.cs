using Microsoft.EntityFrameworkCore;
using Szabo_Brigitta_Lab2.Data;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Contextul aplica?iei (Books, Members etc.)
builder.Services.AddDbContext<Szabo_Brigitta_Lab2Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Szabo_Brigitta_Lab2Context")
    ?? throw new InvalidOperationException("Connection string 'Szabo_Brigitta_Lab2Context' not found.")));

// Contextul pentru Identity (AspNetUsers)
builder.Services.AddDbContext<LibraryIdentityContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Szabo_Brigitta_Lab2Context")
    ?? throw new InvalidOperationException("Connection string 'Szabo_Brigitta_Lab2Context' not found.")));

// Identity ruleaz? pe contextul de Identity
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<LibraryIdentityContext>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();
