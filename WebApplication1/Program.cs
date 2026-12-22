using bussineslayer.Abstract;
using bussineslayer.contrete;
using dataacseslayer.abstrac;
using dataacseslayer.concreat;
using dataacseslayer.entityframwork;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Hubs;
using WebApplication1.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Veritabanı
// ---------------------------------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("appsettings.json içinde 'DefaultConnection' bulunamadı.");

builder.Services.AddDbContext<context>(options => options.UseSqlServer(connectionString));

// ---------------------------------------------------------------------------
// Katmanlar (DataAccess + Business) - Dependency Injection
// ---------------------------------------------------------------------------
builder.Services.AddScoped<IblogDel, EFblogRepository>();
builder.Services.AddScoped<IcommentDal, EFcommentRepository>();
builder.Services.AddScoped<IcontactDal, EFcontactRepository>();
builder.Services.AddScoped<IkatagoriDel, EFkataogriRepository>();
builder.Services.AddScoped<InewsLetterdal, EFnewsletterRepository>();
builder.Services.AddScoped<IwriterDal, EFwriterRepository>();
builder.Services.AddScoped<IAboutdal, EFaboutPepository>();
builder.Services.AddScoped<IMessageDal, EFMessageRepository>();

builder.Services.AddScoped<Iblogservis, BlogManeger>();
builder.Services.AddScoped<IcommentServis, CommentManeger>();
builder.Services.AddScoped<Icontactservis, contactManeger>();
builder.Services.AddScoped<Ikatagoriservis, katagoriManeger>();
builder.Services.AddScoped<InewsletterServis, NewsLetterManeger>();
builder.Services.AddScoped<IwriterServis, WriterManeger>();
builder.Services.AddScoped<IMessageServis, MessageManeger>();

builder.Services.AddHttpClient();

// ---------------------------------------------------------------------------
// MVC: varsayılan olarak tüm sayfalar giriş ister, herkese açık sayfalar [AllowAnonymous] ile işaretlenir
// ---------------------------------------------------------------------------
builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(policy));
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index";
        options.LogoutPath = "/Login/Logout";
        options.AccessDeniedPath = "/Login/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.Name = "CoreBlog.Auth";
        options.Cookie.HttpOnly = true;
        options.Events.OnRedirectToLogin = ctx =>
        {
            // /Admin altındaki sayfalara giriş yapmadan gelinirse admin giriş ekranına yönlendir
            if (ctx.Request.Path.StartsWithSegments("/Admin"))
            {
                ctx.Response.Redirect("/Login/Admin?ReturnUrl=" + Uri.EscapeDataString(ctx.Request.Path + ctx.Request.QueryString));
            }
            else
            {
                ctx.Response.Redirect(ctx.RedirectUri);
            }
            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorization();

// Gerçek zamanlı sohbet
builder.Services.AddSignalR();
builder.Services.AddSingleton<OnlineUserTracker>();

var app = builder.Build();

// ---------------------------------------------------------------------------
// Veritabanını oluştur / migration'ları uygula ve başlangıç verilerini ekle
// ---------------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<context>();
    db.Database.Migrate();
    DbSeeder.Seed(db, scope.ServiceProvider.GetRequiredService<IwriterServis>(), app.Configuration, app.Environment);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Errorpagecontroller1/Index", "?code={0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapHub<ChatHub>("/chatHub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=blogController1}/{action=Index}/{id?}");

app.Run();
