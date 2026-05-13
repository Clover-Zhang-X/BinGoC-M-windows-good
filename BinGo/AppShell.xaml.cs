namespace BinGo;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("mappage", typeof(MapPage));
        Routing.RegisterRoute("camera", typeof(CameraPage));
        Routing.RegisterRoute("success", typeof(SuccessPage));
    }
}