namespace BinGo;

[QueryProperty(nameof(PointName), "point")]
[QueryProperty(nameof(AddedPoints), "points")]
public partial class SuccessPage : ContentPage
{
    private string _pointName = string.Empty;
    private string _addedPoints = "0";

    public string PointName
    {
        set
        {
            _pointName = Uri.UnescapeDataString(value ?? string.Empty);
            lblPoint.Text = $"Location: {_pointName}";
        }
    }
    public string AddedPoints
    {
        set
        {
            _addedPoints = value ?? "0";
            lblPoints.Text = $"Points +{_addedPoints}";
            int currentTotal = 1200 + int.Parse(_addedPoints);
            lblTotal.Text = $"Total Points: {currentTotal}";
        }
    }

    public SuccessPage()
    {
        InitializeComponent();
    }

    private async void OnContinueGame(object sender, EventArgs e)
    {
        try
        {
            // 跳转到 GamePage 标签页（需在 AppShell.xaml 中设 Route="game"）
            await Shell.Current.GoToAsync("//game");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Navigation failed: {ex.Message}", "OK");
        }
    }

    private async void OnBackToMap(object sender, EventArgs e)
    {
        try
        {
            // 回退两层到 MapPage
            await Shell.Current.GoToAsync("../..");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Navigation failed: {ex.Message}", "OK");
        }
    }
}