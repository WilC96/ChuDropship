namespace Shared.StateContainers.StockEnquiry;

public interface IGraphQlBearerTokenService
{
    void SetToken(string token);
    string GetToken();
}
public sealed class GraphQlBearerTokenService : IGraphQlBearerTokenService
{
    private string Token { get; set; } = default!;

    public void SetToken(string token)
    {
        Token = token;
    }

    public string GetToken()
    {
        return Token;
    }
}
