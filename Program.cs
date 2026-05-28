using RestaurantERP.Forms;
using RestaurantERP.Helpers;

namespace RestaurantERP;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetHighDpiMode(HighDpiMode.SystemAware);

        try
        {
            AppServices.Initialize();
            Application.Run(new LoginForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Application failed to start:\n{ex.Message}", "Restaurant ERP",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
