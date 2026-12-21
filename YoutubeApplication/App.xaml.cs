using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using YoutubeApplication.Models;
using YoutubeApplication.Utility;

namespace YoutubeApplication
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        internal static INavigationService NavigationService { get; set; }
        internal static UserInfo UserInfo { get; set; } = new UserInfo();
        public static string CurrentChannelId => UserInfo?.ChannelId;
    }
}
