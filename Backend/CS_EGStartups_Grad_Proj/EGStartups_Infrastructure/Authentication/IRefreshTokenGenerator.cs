namespace EGStartups_Infrastructure.Authentication
{
    public interface IRefreshTokenGenerator
    {
        GeneratedRefreshToken Generate();
        string Hash(string token);

    }
}
