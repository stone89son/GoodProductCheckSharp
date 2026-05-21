using System.Text.Json;
using PatchCoreSharp.Interfaces;
using PatchCoreSharp.Models;

namespace PatchCoreSharp.Services;

public sealed class JsonModelStorageService : IModelStorageService
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task SaveAsync(PatchCoreModel model, string path, CancellationToken cancellationToken = default)
    {
        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using FileStream stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, model, Options, cancellationToken);
    }

    public async Task<PatchCoreModel> LoadAsync(string path, CancellationToken cancellationToken = default)
    {
        await using FileStream stream = File.OpenRead(path);
        PatchCoreModel? model = await JsonSerializer.DeserializeAsync<PatchCoreModel>(stream, Options, cancellationToken);
        return model ?? throw new InvalidOperationException("Model file is empty or invalid.");
    }
}
