using LearningPlatformApp.Pages;

namespace LearningPlatformApp
{
    public partial class App : Application
    {
        private readonly IServiceProvider _provider;

        public App(IServiceProvider provider)
        {
            InitializeComponent();
            _provider = provider;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var loginPage = _provider.GetRequiredService<LoginPage>();

            return new Window(new NavigationPage(loginPage));
        }
    }
}