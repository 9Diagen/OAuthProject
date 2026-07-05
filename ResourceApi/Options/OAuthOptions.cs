namespace ResourceApi.Options;

public sealed record OAuthOptions
{

    public required string Authority { get; set; }
    public required string Audience { get; set; }

}