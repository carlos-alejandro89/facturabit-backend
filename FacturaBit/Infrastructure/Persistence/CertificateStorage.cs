using System.Text;
using System.Text.RegularExpressions;
using FacturaBit.Application.Abstractions;

namespace FacturaBit.Infrastructure.Persistence;

public sealed partial class CertificateStorage : ICertificateStorage
{
    private readonly string _rootPath;

    public CertificateStorage(IWebHostEnvironment environment)
    {
        _rootPath = Path.Combine(environment.ContentRootPath, "Certificados");
    }

    public string NormalizarRfc(string rfc)
    {
        string normalized = rfc.Trim().ToUpperInvariant();
        if (!RfcPattern().IsMatch(normalized))
        {
            throw new ArgumentException("El RFC proporcionado no tiene un formato válido.", nameof(rfc));
        }

        return normalized;
    }

    public string ObtenerRutaCertificado(string rfc)
    {
        string normalized = NormalizarRfc(rfc);
        return Path.Combine(_rootPath, normalized, $"{normalized}.cer");
    }

    public string ObtenerRutaLlave(string rfc)
    {
        string normalized = NormalizarRfc(rfc);
        return Path.Combine(_rootPath, normalized, $"{normalized}.key");
    }

    public string ObtenerRutaCertificado(string rfc, string archivoCer) =>
        ObtenerRutaArchivoCertificado(rfc, archivoCer, ".cer");

    public string ObtenerRutaLlave(string rfc, string archivoKey) =>
        ObtenerRutaArchivoCertificado(rfc, archivoKey, ".key");

    public bool ExisteCertificado(string rfc) => File.Exists(ObtenerRutaCertificado(rfc));
    public bool ExisteLlave(string rfc) => File.Exists(ObtenerRutaLlave(rfc));

    public async Task<string> LeerCertificadoBase64Async(
        string rfc,
        CancellationToken cancellationToken)
    {
        byte[] content = await File.ReadAllBytesAsync(ObtenerRutaCertificado(rfc), cancellationToken);
        return Convert.ToBase64String(content);
    }

    public async Task<string> LeerLlaveBase64Async(
        string rfc,
        CancellationToken cancellationToken)
    {
        byte[] content = await File.ReadAllBytesAsync(ObtenerRutaLlave(rfc), cancellationToken);
        return Convert.ToBase64String(content);
    }

    public async Task<string> LeerCertificadoBase64Async(
        string rfc,
        string archivoCer,
        CancellationToken cancellationToken)
    {
        byte[] content = await File.ReadAllBytesAsync(
            ObtenerRutaCertificado(rfc, archivoCer), cancellationToken);
        return Convert.ToBase64String(content);
    }

    public async Task<string> LeerLlaveBase64Async(
        string rfc,
        string archivoKey,
        CancellationToken cancellationToken)
    {
        byte[] content = await File.ReadAllBytesAsync(
            ObtenerRutaLlave(rfc, archivoKey), cancellationToken);
        return Convert.ToBase64String(content);
    }

    public async Task GuardarCertificadoAsync(string rfc, byte[] data, CancellationToken cancellationToken)
    {
        string path = ObtenerRutaCertificado(rfc);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllBytesAsync(path, data, cancellationToken);
    }

    public async Task GuardarCertificadoYLlaveAsync(
        string rfc,
        byte[] certificateData,
        byte[] keyData,
        CancellationToken cancellationToken)
    {
        string certificatePath = ObtenerRutaCertificado(rfc);
        string keyPath = ObtenerRutaLlave(rfc);
        Directory.CreateDirectory(Path.GetDirectoryName(certificatePath)!);

        await File.WriteAllBytesAsync(certificatePath, certificateData, cancellationToken);
        await File.WriteAllBytesAsync(keyPath, keyData, cancellationToken);
    }

    public async Task GuardarCertificadoYLlaveAsync(
        string rfc,
        string archivoCer,
        string archivoKey,
        byte[] certificateData,
        byte[] keyData,
        CancellationToken cancellationToken)
    {
        string certificatePath = ObtenerRutaCertificado(rfc, archivoCer);
        string keyPath = ObtenerRutaLlave(rfc, archivoKey);
        Directory.CreateDirectory(Path.GetDirectoryName(certificatePath)!);

        await File.WriteAllBytesAsync(certificatePath, certificateData, cancellationToken);
        try
        {
            await File.WriteAllBytesAsync(keyPath, keyData, cancellationToken);
        }
        catch
        {
            File.Delete(certificatePath);
            throw;
        }
    }

    public Task MoverCertificadoALaPapeleraAsync(
        string rfc,
        string archivoCer,
        string archivoKey,
        int certificadoId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string normalized = NormalizarRfc(rfc);
        string emitterDirectory = Path.Combine(_rootPath, normalized);
        string trashDirectory = Path.Combine(emitterDirectory, "Trash");
        string suffix = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}_{certificadoId}";

        string certificatePath = SafeCertificatePath(emitterDirectory, archivoCer);
        string keyPath = SafeCertificatePath(emitterDirectory, archivoKey);
        bool hasCertificate = File.Exists(certificatePath);
        bool hasKey = File.Exists(keyPath);
        if (!hasCertificate && !hasKey) return Task.CompletedTask;

        Directory.CreateDirectory(trashDirectory);
        string? movedCertificate = null;
        try
        {
            if (hasCertificate)
            {
                movedCertificate = Path.Combine(trashDirectory, $"{Path.GetFileNameWithoutExtension(archivoCer)}_{suffix}.cer");
                File.Move(certificatePath, movedCertificate);
            }
            if (hasKey)
            {
                string movedKey = Path.Combine(trashDirectory, $"{Path.GetFileNameWithoutExtension(archivoKey)}_{suffix}.key");
                File.Move(keyPath, movedKey);
            }
        }
        catch
        {
            if (movedCertificate is not null && File.Exists(movedCertificate) && !File.Exists(certificatePath))
                File.Move(movedCertificate, certificatePath);
            throw;
        }

        return Task.CompletedTask;
    }

    public string ObtenerRutaRelativaCfdi(string rfc, string? serie, string folio, string uuid)
    {
        string normalized = NormalizarRfc(rfc);
        string safeFolio = SafeFilePart(folio);
        string uuidPrefix = ObtenerPrefijoUuid(uuid);
        string fileName = string.IsNullOrWhiteSpace(serie)
            ? $"CFDI_{safeFolio}_{uuidPrefix}.xml"
            : $"CFDI_{SafeFilePart(serie)}_{safeFolio}_{uuidPrefix}.xml";
        return Path.Combine("Certificados", normalized, fileName);
    }

    public async Task GuardarCfdiAsync(
        string rfc,
        string? serie,
        string folio,
        string uuid,
        string xml,
        CancellationToken cancellationToken)
    {
        string relativePath = ObtenerRutaRelativaCfdi(rfc, serie, folio, uuid);
        string path = Path.Combine(Path.GetDirectoryName(_rootPath)!, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllTextAsync(path, xml, new UTF8Encoding(false), cancellationToken);
    }

    public async Task<string?> LeerCfdiAsync(string relativePath, CancellationToken cancellationToken)
    {
        string contentRoot = Path.GetFullPath(Path.GetDirectoryName(_rootPath)!);
        string fullPath = Path.GetFullPath(Path.Combine(contentRoot, relativePath));
        if (!fullPath.StartsWith(_rootPath + Path.DirectorySeparatorChar, StringComparison.Ordinal) ||
            !string.Equals(Path.GetExtension(fullPath), ".xml", StringComparison.OrdinalIgnoreCase) ||
            !File.Exists(fullPath)) return null;
        return await File.ReadAllTextAsync(fullPath, cancellationToken);
    }

    public async Task<string> GuardarAcuseCancelacionAsync(
        string rfc,
        string? serie,
        string folio,
        string uuid,
        string acuse,
        byte[] pdf,
        CancellationToken cancellationToken)
    {
        string normalizedRfc = NormalizarRfc(rfc);
        string safeFolio = SafeFilePart(folio);
        string uuidPrefix = ObtenerPrefijoUuid(uuid);
        string fileName = string.IsNullOrWhiteSpace(serie)
            ? $"CANC_{safeFolio}_{uuidPrefix}.xml"
            : $"CANC_{SafeFilePart(serie)}_{safeFolio}_{uuidPrefix}.xml";
        string relativePath = Path.Combine(
            "Certificados",
            normalizedRfc,
            fileName);
        string path = Path.Combine(Path.GetDirectoryName(_rootPath)!, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllTextAsync(path, acuse, new UTF8Encoding(false), cancellationToken);
        await File.WriteAllBytesAsync(Path.ChangeExtension(path, ".pdf"), pdf, cancellationToken);
        return relativePath;
    }

    public async Task<byte[]?> LeerPdfAsync(string relativeXmlPath, CancellationToken cancellationToken)
    {
        string contentRoot = Path.GetFullPath(Path.GetDirectoryName(_rootPath)!);
        string fullPath = Path.ChangeExtension(
            Path.GetFullPath(Path.Combine(contentRoot, relativeXmlPath)),
            ".pdf");
        if (!fullPath.StartsWith(_rootPath + Path.DirectorySeparatorChar, StringComparison.Ordinal) ||
            !File.Exists(fullPath)) return null;
        return await File.ReadAllBytesAsync(fullPath, cancellationToken);
    }

    private static string ObtenerPrefijoUuid(string uuid)
    {
        string normalizedUuid = uuid.Trim();
        if (normalizedUuid.Length < 8)
        {
            throw new ArgumentException("El UUID del CFDI no tiene un formato válido.", nameof(uuid));
        }

        return SafeFilePart(normalizedUuid[..8]);
    }

    private static string SafeFilePart(string value)
    {
        char[] invalid = Path.GetInvalidFileNameChars();
        return new string(value.Where(character => !invalid.Contains(character)).ToArray());
    }

    private static string SafeCertificatePath(string directory, string fileName)
    {
        string safeName = Path.GetFileName(fileName);
        if (!string.Equals(safeName, fileName, StringComparison.Ordinal))
            throw new ArgumentException("El nombre del archivo del certificado no es válido.", nameof(fileName));
        return Path.Combine(directory, safeName);
    }

    private string ObtenerRutaArchivoCertificado(string rfc, string fileName, string extension)
    {
        string normalized = NormalizarRfc(rfc);
        if (!string.Equals(Path.GetExtension(fileName), extension, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException($"El archivo debe tener extensión {extension}.", nameof(fileName));
        return SafeCertificatePath(Path.Combine(_rootPath, normalized), fileName);
    }

    [GeneratedRegex(@"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$", RegexOptions.CultureInvariant)]
    private static partial Regex RfcPattern();
}
