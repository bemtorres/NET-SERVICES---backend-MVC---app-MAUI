namespace TiendaOnlineApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            RequestedThemeChanged += (sender, args) =>
            {
                if (args.RequestedTheme != AppTheme.Light)
                {
                    Application.Current!.UserAppTheme = AppTheme.Light;
                }
            };
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            Application.Current!.UserAppTheme = AppTheme.Light;
            return new Window(new AppShell());
        }
    }
}
