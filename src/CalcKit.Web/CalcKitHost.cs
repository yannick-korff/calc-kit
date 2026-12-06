using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace CalcKit.Web;

/// <summary>
/// Starts a calculator in the browser. Program.cs of a calculator is only:
/// <code>await CalcKitHost.RunAsync(args, CalculatorApp.Options);</code>
/// </summary>
public static class CalcKitHost
{
    public static async Task RunAsync(string[] args, CalcKitOptions options)
    {
        WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);
        builder.RootComponents.Add<CalcKitApp>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");

        builder.Services.AddCalcKit(options);

        await builder.Build().RunAsync();
    }
}
