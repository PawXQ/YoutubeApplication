using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using YoutubeApplication.Components.PaginationComponent;
using YoutubeApplication.Models;

namespace YoutubeApplication.Pages.VideoDetailPage
{
    /// <summary>
    /// Interaction logic for VideoDetail.xaml
    /// </summary>
    public partial class VideoDetail : Page
    {
        public VideoDetail()
        {
            InitializeComponent();
            DataContext = new VideoDetailContext();
        }
    }
}
