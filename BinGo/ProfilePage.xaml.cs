namespace BinGo;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    private async void OnAboutClicked(object sender, EventArgs e)
    {
        await DisplayAlert("About Kanto Grew",
            "Team Members:\n" +
            "• ZhangXiuhong - Project Manager\n" +
            "• ZhaoJingyi - Business Analyst\n" +
            "• LiNanxi - UI Designer\n" +
            "• ZhangXiuhong、ZhouXinhua - Programmer、Documentation Developer\n\n" +
            "This application was jointly designed and developed by KantoGrew.",
            "OK");
    }
}