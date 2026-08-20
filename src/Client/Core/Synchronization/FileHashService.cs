using System.Security.Cryptography;

namespace SyncVault.Client.Core.Synchronization;

public class FileHashService
{
    // We attempt to read the file up to 3 times before giving up temporarily
    private const int MaxRetries = 3;

    public async Task<string?> CalculateHashAsync(string filePath, CancellationToken cancellationToken)
    {
        for (int attempt = 1; attempt <= MaxRetries; attempt++)
        {
            try
            {
                // 1. Create the SHA-256 tool
                using var sha256 = SHA256.Create();

                // 2. Open the file as a "Stream" (the straw that sips the data)
                // FileMode.Open: Open existing file
                // FileAccess.Read: We only want to read, not modify
                // FileShare.Read: Be polite and let other apps read it while we do
                using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

                // 3. Process the file in tiny chunks to save memory
                byte[] hashBytes = await sha256.ComputeHashAsync(fileStream, cancellationToken);

                // 4. Convert the raw computer bytes into a readable text string
                return Convert.ToHexString(hashBytes);
            }
            catch (IOException) // IOException is what C# throws when a file is locked
            {
                if (attempt == MaxRetries)
                {
                    Console.WriteLine($"File is locked and reached max retries: {filePath}");
                    return null; // Return null to indicate we couldn't read it
                }

                // Exponential backoff: Wait 1s, then 2s, etc., before the loop restarts
                int waitTime = (int)Math.Pow(2, attempt - 1) * 1000;
                Console.WriteLine($"File locked: {filePath}. Retrying in {waitTime}ms...");
                await Task.Delay(waitTime, cancellationToken);
            }
        }

        return null;
    }
}
