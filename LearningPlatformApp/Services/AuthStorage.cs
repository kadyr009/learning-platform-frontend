using Microsoft.Maui.Storage;

namespace LearningPlatformApp.Services;

public static class AuthStorage
{
    private const string TokenKey = "auth_token";

    public static async Task SaveToken(string token)
    {
        await SecureStorage.SetAsync(TokenKey, token);
    }

    public static async Task<string?> GetToken()
    {
        return await SecureStorage.GetAsync(TokenKey);
    }

    public static void RemoveToken()
    {
        SecureStorage.Remove(TokenKey);
    }
}
