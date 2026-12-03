using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeApplication.Models;
using YoutubeApplication.Presenter;
using YoutubeApplication.Utility;
using static YoutubeApplication.Contract.VideoDetailContract;

namespace YoutubeApplication.Pages.VideoDetailPage
{
    [AddINotifyPropertyChangedInterface]
    internal class VideoDetailContext : IVideoDetailView, INavigationAware
    {
        IVideoDetailPresenter _videoDetailPresenter;

        public VideoDetailDTO VideoDetailDTO { get; private set; }

        public ObservableCollection<CommentThreadItem> CommentThreadItems { get; private set; } = new ObservableCollection<CommentThreadItem>(); // for CommentThreadItem
        public VideoDetailContext()
        {
            this._videoDetailPresenter = new VideoDetailPresenter(this);
        }

        public void RenderVideoDetail(VideoDetailDTO videoDetailDTO)
        {
            this.VideoDetailDTO = videoDetailDTO;
            this.CommentThreadItems = new ObservableCollection<CommentThreadItem>(videoDetailDTO.commentThreadItem);
        }


        public async Task OnNavigated(object data)
        {
            if (data is VideoBasicInfo videoInfo)
            {
                await _videoDetailPresenter.VideoDeatilSearch(
                      videoInfo
                  );
            }
        }
    }
}
