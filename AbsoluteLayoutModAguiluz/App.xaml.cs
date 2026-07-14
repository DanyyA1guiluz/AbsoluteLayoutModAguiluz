using Microsoft.Extensions.DependencyInjection;

namespace AbsoluteLayoutModAguiluz
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new AbsoluteLayoutMod();
        }

       
    }
}