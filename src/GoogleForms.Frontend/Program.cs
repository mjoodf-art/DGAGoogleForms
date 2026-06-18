using GoogleForms.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSession(opts => { opts.IdleTimeout = TimeSpan.FromHours(2); opts.Cookie.HttpOnly = true; });

var app = builder.Build();

if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); }

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(name: "form-share", pattern: "forms/{token}", defaults: new { controller = "Form", action = "Take" });

app.Run();
