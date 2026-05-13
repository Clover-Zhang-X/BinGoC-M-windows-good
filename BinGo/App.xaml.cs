namespace BinGo;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // 恢复为使用 AppShell，这样就可以显示所有标签页
        return new Window(new AppShell());
    }
}