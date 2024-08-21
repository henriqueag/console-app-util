using System.Security.Cryptography;
using System.Text;

namespace ConsoleAppUtil.Cryptography;

public class CryptographyExecutable(ILogger<CryptographyExecutable> logger) : IExecutable
{
    private const string CryptoKey = "opeOgXrRQGSuPfP6/iKKO1gKUQXL7rOMkneVzF4o2EU=";

    public string ComponentName => Constants.ComponentName.Cryptography;

    public Task ExecuteAsync()
    {
        var connectionString = "Data Source=(localdb)\\mssqllocaldb;Initial Catalog=smart_view_dev;User Id=sa;Password=admin;Encrypt=false";
        logger.LogInformation("Connection String Original = {ConnectionString}", connectionString);

        connectionString = Encrypt(connectionString);
        logger.LogInformation("Connection String Criptografada = {ConnectionString}", connectionString);

        var isEncrypted = IsEncrypted(connectionString);
        logger.LogInformation("Connection String está Criptografada = {IsEncrypted}", isEncrypted);

        connectionString = Decrypt(Convert.FromBase64String(connectionString));
        logger.LogInformation("Connection String Descriptografada = {ConnectionString}", connectionString);

        isEncrypted = IsEncrypted(connectionString);
        logger.LogInformation("Connection String está Criptografada = {IsEncrypted}", isEncrypted);
        
        return Task.CompletedTask;
    }

    private static string Encrypt(string value)
    {
        using var aes = Aes.Create();
        aes.Key = Convert.FromBase64String(CryptoKey);

        using var memoryStream = new MemoryStream();
        memoryStream.Write(aes.IV, 0, aes.IV.Length);

        using (var crypto = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
        using (var writer = new StreamWriter(crypto))
        {
            writer.Write(value);
        }

        var base64 = Convert.ToBase64String(memoryStream.ToArray());

        return base64;
    }

    private static string Decrypt(byte[] value)
    {
        using var aes = Aes.Create();

        var key = Convert.FromBase64String(CryptoKey);
        var iv = new byte[aes.IV.Length];

        using var memoryStream = new MemoryStream(value);
        _ = memoryStream.Read(iv, 0, iv.Length);

        using var crypto = new CryptoStream(memoryStream, aes.CreateDecryptor(key, iv), CryptoStreamMode.Read);
        using var reader = new StreamReader(crypto);

        var result = reader.ReadToEnd();

        return result;
    }

    private static bool IsEncrypted(string value)
    {
        try
        {
            var bytes = Convert.FromBase64String(value);
            return bytes.Length > 0;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}