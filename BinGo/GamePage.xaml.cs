namespace BinGo;

public partial class GamePage : ContentPage
{
    public GamePage()
    {
        InitializeComponent();
    }

    // 其他已有方法...

    private async void OnGoToMapClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("mappage");
    }
}