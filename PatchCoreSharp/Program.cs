using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PatchCoreSharp.Configuration;
using PatchCoreSharp.Forms;

namespace PatchCoreSharp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using IHost host = Host.CreateDefaultBuilder()
            .ConfigureServices(services => services.AddPatchCoreSharp())
            .Build();

        Application.Run(host.Services.GetRequiredService<MainForm>());
    }
}
