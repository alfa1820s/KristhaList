using Microsoft.Extensions.DependencyInjection;

namespace TodoList
{
    public partial class App : Application
    {
        [Obsolete]
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new MainPage());
        }

    }
}