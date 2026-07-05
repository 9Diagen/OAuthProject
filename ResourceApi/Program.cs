using Microsoft.AspNetCore.Authentication.JwtBearer;
using ResourceApi.Options;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;

services.AddControllers();

var oAuthOptions = builder.Configuration
                                .GetSection("OAuth")
                                .Get<OAuthOptions>() ?? throw new($"{nameof(OAuthOptions)} was not set");

services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;

        options.Authority = oAuthOptions.Authority;

        options.Audience = oAuthOptions.Audience;
    });

var app = builder.Build();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action}/{id?}");

app.Run();
