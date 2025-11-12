using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using fyp.Data;
using fyp.Utility;
using Microsoft.AspNetCore.Identity.UI.Services;
using Stripe;
using fyp.Services;
using EmailService = fyp.Services.EmailSender;
using Rotativa.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.OAuth;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders ();
builder.Services.AddRazorPages();


// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.Configure<StripeSettings>(builder.Configuration.GetSection("Stripe"));

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = $"/Identity/Account/Login";
    options.LogoutPath = $"/Identity/Account/Logout";
    options.AccessDeniedPath = $"/Identity/Account/AccessDenied";
});

builder.Services.AddHttpClient<GoldPriceService>();


builder.Services.AddHttpClient("GoldAPI", (sp, client) =>
{
	client.BaseAddress = new Uri("https://www.goldapi.io/api/");
	var config = sp.GetRequiredService<IConfiguration>();
	var apiKey = config["ApiKeys:GoldAPI"];
	client.DefaultRequestHeaders.Add("x-access-token", apiKey);
});

builder.Services.AddScoped<GoldPriceService>();
builder.Services.AddHttpClient();

builder.Services.AddSingleton<EmailService>();
builder.Services.AddSingleton<fyp.Utility.EmailSender>();   
builder.Services.AddSingleton<IEmailSender, fyp.Utility.EmailSender>();
builder.Services.AddSingleton<IEmailSender, EmailService>();
builder.Services.AddTransient<IEmailSender, fyp.Services.EmailSender>();


builder.Services.Configure<IdentityOptions>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
});

builder.Services.AddAuthentication(options =>
{
    // Set the default scheme to cookie authentication
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie()  // Add cookie middleware
.AddGoogle(options =>
{
	options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
	options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];

	// Modifying the redirect endpoint to prompt user account selection
	options.Events = new OAuthEvents
    {
        OnRedirectToAuthorizationEndpoint = context =>
        {
            context.RedirectUri += "&prompt=select_account";
            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        }
    };
});


builder.Services.AddAuthentication().AddMicrosoftAccount(opt =>
{
	opt.ClientId = builder.Configuration["Authentication:Microsoft:ClientId"];
	opt.ClientSecret = builder.Configuration["Authentication:Microsoft:ClientSecret"];
}); 


builder.Services.Configure<DataProtectionTokenProviderOptions>(opts => opts.TokenLifespan = TimeSpan.FromHours(10));










/*
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("EmailConfirmed", policy =>
        policy.Requirements.Add(new EmailConfirmedRequirement()));
});

builder.Services.AddSingleton<IAuthorizationHandler, EmailConfirmedHandler>();
*/

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
RotativaConfiguration.Setup(app.Environment.WebRootPath, "Rotativa");





app.UseHttpsRedirection();
app.UseStaticFiles();
StripeConfiguration.ApiKey = builder.Configuration.GetSection("Stripe:SecretKey").Get<string>();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
//StripeConfiguration.ApiKey = builder.Configuration.GetSection("Stripe:SecretKey").Get<string>();

app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{area=Customer}/{controller=Home}/{action=Index}/{id?}");

app.Run();
