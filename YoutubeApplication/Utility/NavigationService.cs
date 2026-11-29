using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace YoutubeApplication.Utility
{
    internal class NavigationService : INavigationService
    {
        Frame frame;
        public async void Navigate(Type pageType, object data = null)
        {
            Page page = (Page)Activator.CreateInstance(pageType);

            if (data != null && page.DataContext is INavigationAware aware)
            {
                await aware.OnNavigated(data);
            }

            frame.Navigate(page);
        }

        public void Navigate(string pageName)
        {
            //if (pageName == "Home")
            //{
            //    frame.Navigate(new Home());
            //}
            //else
            //{
            //    frame.Navigate(new About());
            //}
        }

        public void SetFrame(Frame frame)
        {
            this.frame = frame;
        }
    }
}
