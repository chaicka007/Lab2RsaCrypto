using System.Security.Cryptography;
using System.Text;
using RsaCrypto.Models;

namespace RsaCrypto.Services;

/// <summary>
/// Сервис RSA-шифрования.
///
/// КАК РАБОТАЕТ RSA:
/// RSA — асимметричный алгоритм: для шифрования и дешифрования используются разные ключи.
/// Открытый ключ (Public Key) — можно раздавать всем. Им ШИФРУЮТ данные.
/// Закрытый ключ (Private Key) — хранится в секрете. Им ДЕШИФРУЮТ данные.
///
/// ОГРАНИЧЕНИЕ РАЗМЕРА:
/// RSA с паддингом OAEP-SHA256 может зашифровать не более (KeySize/8 - 66) байт за раз.
///   RSA-1024: до 62 байт
///   RSA-2048: до 190 байт
///   RSA-4096: до 446 байт
/// Файлы большего размера зашифровать напрямую невозможно.
/// </summary>
public static class RsaService
{
    // Формат зашифрованного файла: просто байты, возвращённые rsa.Encrypt()
    // Размер равен KeySize/8 (например, 256 байт для RSA-2048).

    // ----------------------------------------------------------------
    //  Генерация ключей
    // ----------------------------------------------------------------

    /// <summary>
    /// Генерирует новую пару ключей RSA заданного размера.
    /// Рекомендуемые размеры: 2048 (баланс), 4096 (максимальная безопасность).
    /// </summary>
    public static RsaKeyInfo GenerateKeys(int keySize = 2048)
    {
        using var rsa = RSA.Create(keySize);

        return new RsaKeyInfo
        {
            KeySize       = keySize,
            // ExportParameters(false) — только открытые параметры (Modulus + Exponent)
            // ExportParameters(true)  — полная пара (включает D, P, Q и другие секретные параметры)
            PublicKeyXml  = rsa.ToXmlString(false),
            PrivateKeyXml = rsa.ToXmlString(true),
            CreatedAt     = DateTime.Now
        };
    }

    // ----------------------------------------------------------------
    //  Работа с ключами: экспорт / импорт
    // ----------------------------------------------------------------

    /// <summary>Сохраняет открытый ключ в XML-файл.</summary>
    public static void ExportPublicKey(RsaKeyInfo keyInfo, string filePath)
    {
        if (keyInfo.PublicKeyXml == null) throw new InvalidOperationException("Открытый ключ отсутствует.");
        File.WriteAllText(filePath, keyInfo.PublicKeyXml, Encoding.UTF8);
    }

    /// <summary>Сохраняет закрытый ключ (полную пару) в XML-файл.</summary>
    public static void ExportPrivateKey(RsaKeyInfo keyInfo, string filePath)
    {
        if (keyInfo.PrivateKeyXml == null) throw new InvalidOperationException("Закрытый ключ отсутствует.");
        File.WriteAllText(filePath, keyInfo.PrivateKeyXml, Encoding.UTF8);
    }

    /// <summary>
    /// Загружает открытый ключ из XML-файла.
    /// Используется для шифрования файлов, полученных от партнёра.
    /// </summary>
    public static string ImportPublicKey(string filePath)
    {
        var xml = File.ReadAllText(filePath, Encoding.UTF8).Trim();
        // Проверяем, что это действительно открытый (а не закрытый) ключ
        using var rsa = RSA.Create();
        rsa.FromXmlString(xml); // выбросит исключение при некорректном XML
        return xml;
    }

    /// <summary>
    /// Загружает закрытый ключ из XML-файла.
    /// </summary>
    public static RsaKeyInfo ImportPrivateKey(string filePath)
    {
        var xml = File.ReadAllText(filePath, Encoding.UTF8).Trim();
        using var rsa = RSA.Create();
        rsa.FromXmlString(xml);

        return new RsaKeyInfo
        {
            KeySize       = rsa.KeySize,
            PrivateKeyXml = xml,
            // Извлекаем открытый ключ из полной пары
            PublicKeyXml  = rsa.ToXmlString(false)
        };
    }

    // ----------------------------------------------------------------
    //  Шифрование файла (только RSA)
    // ----------------------------------------------------------------

    /// <summary>
    /// Шифрует файл напрямую открытым ключом RSA (OAEP-SHA256).
    /// Максимальный размер файла: KeySize/8 - 66 байт.
    /// </summary>
    public static void EncryptFile(string inputPath, string outputPath, string publicKeyXml)
    {
        using var rsa = RSA.Create();
        rsa.FromXmlString(publicKeyXml);

        byte[] plaintext = File.ReadAllBytes(inputPath);

        // OAEP-SHA256: накладные расходы = 2 * длина_хэша + 2 = 2*32 + 2 = 66 байт
        int maxBytes = rsa.KeySize / 8 - 66;
        if (plaintext.Length > maxBytes)
            throw new InvalidOperationException(
                $"Файл слишком большой для прямого RSA-шифрования.\n" +
                $"Максимум для RSA-{rsa.KeySize}: {maxBytes} байт.\n" +
                $"Размер файла: {plaintext.Length} байт.");

        byte[] ciphertext = rsa.Encrypt(plaintext, RSAEncryptionPadding.OaepSHA256);
        File.WriteAllBytes(outputPath, ciphertext);
    }

    // ----------------------------------------------------------------
    //  Дешифрование файла
    // ----------------------------------------------------------------

    /// <summary>
    /// Дешифрует файл закрытым ключом RSA (OAEP-SHA256).
    /// </summary>
    public static void DecryptFile(string inputPath, string outputPath, string privateKeyXml)
    {
        using var rsa = RSA.Create();
        rsa.FromXmlString(privateKeyXml);

        byte[] ciphertext = File.ReadAllBytes(inputPath);
        byte[] plaintext  = rsa.Decrypt(ciphertext, RSAEncryptionPadding.OaepSHA256);

        File.WriteAllBytes(outputPath, plaintext);
    }

    // ----------------------------------------------------------------
    //  Вспомогательный метод: размер ключа из XML
    // ----------------------------------------------------------------
    public static int GetKeySizeFromXml(string xml)
    {
        using var rsa = RSA.Create();
        rsa.FromXmlString(xml);
        return rsa.KeySize;
    }
}
