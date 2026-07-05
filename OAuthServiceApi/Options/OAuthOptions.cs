namespace OAuthServiceApi.Options
{
    public sealed record OAuthOptions
    {

        public required string Authority { get; set; }
        public required string ClientId { get; set; }
        public required string ClientSecret { get; set; }

    }
}