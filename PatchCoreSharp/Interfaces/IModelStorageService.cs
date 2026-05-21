using PatchCoreSharp.Models;

namespace PatchCoreSharp.Interfaces;

public interface IModelStorageService
{
    Task SaveAsync(PatchCoreModel model, string path, CancellationToken cancellationToken = default);
    Task<PatchCoreModel> LoadAsync(string path, CancellationToken cancellationToken = default);
}
