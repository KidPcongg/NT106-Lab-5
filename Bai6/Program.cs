using EmailClient.Forms;
using EmailClient.Helpers;

namespace EmailClient;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Dọn các tệp tạm (HTML hiển thị thư, tệp đính kèm khi chuyển tiếp) còn sót từ lần chạy trước.
        TempFiles.CleanupAll();

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
