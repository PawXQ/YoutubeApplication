using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using YoutubeApi.Interface;
using YoutubeApi.Service;
using YoutubeApplication.Pages.VideoDetailPage;
using YoutubeApplication.Presenter;
using YoutubeApplication.Utility;
using static YoutubeApplication.Contract.PlayListItemContract;

namespace YoutubeApplication.Models
{
    internal class SearchVideoDTO
    {
        static IPlayListItemPresenter _playListItemPresenter = new PlayListItemPresenter();

        public VideoBasicInfo videoInfo { get; set; }

        public ICommand AddVideoItemPlayListCommand { get; set; }
        public ICommand RemoveVideoItemPlayListCommand { get; set; }
        public ICommand VideoDetailCommand { get; set; }

        public SearchVideoDTO(VideoBasicInfo videoInfo)
        {
            this.videoInfo = videoInfo;

            AddVideoItemPlayListCommand = new RelayCommand<PlayListDTO>(playList =>
            {
                _playListItemPresenter.AddVideoToPlayList(playList.PlaylistId, videoInfo.videoId);
            }, (x) => true);

            RemoveVideoItemPlayListCommand = new RelayCommand<PlayListDTO>(playList =>
            {
                _playListItemPresenter.RemoveVideoFromPlayList(playList.PlaylistId, videoInfo.videoId);
            }, (x) => true);

            VideoDetailCommand = new RelayCommand(() =>
            {
                App.NavigationService.Navigate(typeof(VideoDetail), videoInfo);
            }, () => true);
        }
    }
}
