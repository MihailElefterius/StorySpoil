namespace StorySpoil.Models;

public class AuthDto
{
    public AuthDto(string accessToken)
    {
        AccessToken = accessToken;
    }

    public string AccessToken { get; set; }
}