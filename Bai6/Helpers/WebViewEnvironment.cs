using Microsoft.Web.WebView2.Core;

namespace EmailClient.Helpers;

/// <summary>
/// Một môi trường WebView2 dùng chung cho mọi cửa sổ đọc thư,
/// dữ liệu cache đặt trong %LocalAppData%\EmailClient\WebView2 thay vì cạnh tệp .exe.
/// </summary>
public static class WebViewEnvironment
{
    private static Task<CoreWebView2Environment>? _environment;

    public static Task<CoreWebView2Environment> GetAsync()
    {
        if (_environment is null || _environment.IsFaulted)
        {
            string userDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "EmailClient",
                "WebView2");
            _environment = CoreWebView2Environment.CreateAsync(browserExecutableFolder: null, userDataFolder: userDataFolder);
        }
        return _environment;
    }
}
