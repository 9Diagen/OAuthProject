using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using OAuthServiceApi.Options;
using OAuthServiceApi.Services;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;

services.AddScoped<IResourceApiService, ResourceApiService>();

services.AddControllersWithViews();

var oAuthOptions = builder.Configuration
                                .GetSection("OAuth")
                                .Get<OAuthOptions>() ?? throw new($"{nameof(OAuthOptions)} was not set");

services
    .AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
    })
    .AddCookie()
    .AddOpenIdConnect(options =>
    {
        options.Authority = oAuthOptions.Authority;

        options.ClientId = oAuthOptions.ClientId;

        options.ClientSecret = oAuthOptions.ClientSecret;

        options.ResponseType = "code";

        options.Scope.Add("openid");
        options.Scope.Add("profile");
        options.Scope.Add("resource_api");

        options.RequireHttpsMetadata = false;

        options.SaveTokens = true;
    });

var app = builder.Build();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
