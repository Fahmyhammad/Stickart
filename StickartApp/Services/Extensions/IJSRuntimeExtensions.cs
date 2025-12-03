using Microsoft.JSInterop;

namespace StickartApp.Services.Extensions
{
    public static class IJSRuntimeExtensions
    {
        public static async Task ToastrSuccess(this IJSRuntime jsRuntime, string message)
        {
            try
            {
                await jsRuntime.InvokeVoidAsync("ShowNotification","success", message);
            }
            catch (JSException jsEx)
            {
                // Log the exception or handle it as needed
                Console.Error.WriteLine($"JavaScript invocation error: {jsEx.Message}");
                throw; // Rethrow or return a default value as appropriate
            }
        }
        public static async Task ToastrError(this IJSRuntime jsRuntime, string message)
        {
            try
            {
                await jsRuntime.InvokeVoidAsync("ShowNotification","error", message);
            }
            catch (JSException jsEx)
            {
                // Log the exception or handle it as needed
                Console.Error.WriteLine($"JavaScript invocation error: {jsEx.Message}");
                throw; // Rethrow or return a default value as appropriate
            }
        }
    }
}
