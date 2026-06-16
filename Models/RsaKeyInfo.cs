namespace RsaCrypto.Models;

/// <summary>
/// Хранит информацию о паре ключей RSA.
/// Открытый ключ передаётся партнёру для шифрования.
/// Закрытый ключ хранится в тайне и используется для дешифрования.
/// </summary>
public class RsaKeyInfo
{
    /// <summary>Размер ключа в битах (1024 / 2048 / 4096).</summary>
    public int KeySize { get; set; }

    /// <summary>XML-представление открытого ключа (только публичные параметры).</summary>
    public string? PublicKeyXml { get; set; }

    /// <summary>XML-представление полной пары ключей (включает закрытый ключ).</summary>
    public string? PrivateKeyXml { get; set; }

    /// <summary>Дата и время генерации ключей.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public bool HasKeys => PublicKeyXml != null && PrivateKeyXml != null;
}
