using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using YoutubeApi.Enum;
using YoutubeApplication.Models;
using YoutubeApplication.Presenter;
using YoutubeApplication.Utility;
using static YoutubeApplication.Contract.PlayListItemContract;
using static YoutubeApplication.Contract.VideoDetailContract;

namespace YoutubeApplication.Pages.VideoDetailPage
{
    [AddINotifyPropertyChangedInterface]
    internal class VideoDetailContext : IVideoDetailView, INavigationAware
    {
        IVideoDetailPresenter _videoDetailPresenter;
        IPlayListItemPresenter _playListItemPresenter;

        public ICommand AddVideoItemPlayListCommand { get; set; }
        public ICommand RemoveVideoItemPlayListCommand { get; set; }
        public ICommand GetPlayListsCommand { get; set; }
        public ICommand SubscribeChannelCommand { get; set; }
        public ICommand VideoRatingCommand { get; set; }
        public ICommand AddVideoCommentThreadCommand { get; set; }
        public ICommand CleanVideoCommentThreadTextCommand { get; set; }
        public ICommand DeleteCommentCommand { get; set; }
        public ICommand ModifyCommentCommand { get; set; }
        public ICommand CancelModifyCommentCommand { get; set; }
        public ICommand SaveModifyCommentCommand { get; set; }

        public VideoDetailDTO VideoDetailDTO { get; private set; }

        public ObservableCollection<CommentThreadItem> CommentThreadItems { get; private set; } = new ObservableCollection<CommentThreadItem>(); // for CommentThreadItem

        public ObservableCollection<PlayListDTO> PlayListDTOs { get; set; }

        public string VideoRating { get; set; }
        public bool IsSubscription { get; set; }
        public string CommentThreadText { get; set; }
        //public bool CommentIsVisible { get; set; } = true;
        public string CommentInModify { get; set; }

        public VideoDetailContext()
        {
            this._videoDetailPresenter = new VideoDetailPresenter(this);
            this._playListItemPresenter = new PlayListItemPresenter();

            AddVideoItemPlayListCommand = new RelayCommand<PlayListDTO>(playList =>
            {
                _playListItemPresenter.AddVideoToPlayList(playList.PlaylistId, VideoDetailDTO.videoInfo.videoId);
            }, (x) => true);

            RemoveVideoItemPlayListCommand = new RelayCommand<PlayListDTO>(playList =>
            {
                _playListItemPresenter.RemoveVideoFromPlayList(playList.PlaylistId, VideoDetailDTO.videoInfo.videoId);
            }, (x) => true);

            this.GetPlayListsCommand = new RelayCommand(() => _videoDetailPresenter.GetOwnPlayList(), () => true);

            this.SubscribeChannelCommand = new RelayCommand(() =>
            {
                _videoDetailPresenter.SubscriptionChannel(this.VideoDetailDTO.channelId);
            }, () => true);

            this.VideoRatingCommand = new RelayCommand<string>((x) =>
            {
                VideoRating videoRating = (VideoRating)Enum.Parse(typeof(VideoRating), x);
                _videoDetailPresenter.VideoRatingAsync(VideoDetailDTO.videoInfo.videoId, videoRating);
            }, (x) => true);

            this.AddVideoCommentThreadCommand = new RelayCommand(() =>
            {
                _videoDetailPresenter.AddVideoCommentThread(this.VideoDetailDTO.channelId, this.VideoDetailDTO.videoInfo.videoId, this.CommentThreadText);
                this.CommentThreadText = null;
            }, () => true);

            this.CleanVideoCommentThreadTextCommand = new RelayCommand(() =>
            {
                this.CommentThreadText = null;
            }, () => true);

            this.DeleteCommentCommand = new RelayCommand<string>((x) =>
            {
                _videoDetailPresenter.DeleteComment(x);
            }, (x) => true);

            this.ModifyCommentCommand = new RelayCommand<CommentThreadItem>((x) =>
            {
                //this.CommentIsVisible = !this.CommentIsVisible;
                foreach (var item in this.CommentThreadItems)
                {
                    item.IsEditing = false;
                }
                this.CommentInModify = x.TextOrigin;
                x.IsEditing = true;
            }, (x) => true);

            this.CancelModifyCommentCommand = new RelayCommand<CommentThreadItem>((x) =>
            {
                //this.CommentIsVisible = !this.CommentIsVisible;
                x.IsEditing = false;
                this.CommentInModify = null;
            }, (x) => true);

            this.SaveModifyCommentCommand = new RelayCommand<CommentThreadItem>((x) =>
            {
                _videoDetailPresenter.ModifyCommentAsync(x.ChannelId, x.CommentId, this.CommentInModify);
                x.IsEditing = false;
            }, (x) => true);
        }

        public void RenderVideoDetail(VideoDetailDTO videoDetailDTO)
        {
            this.VideoDetailDTO = videoDetailDTO;
            this.CommentThreadItems = new ObservableCollection<CommentThreadItem>(videoDetailDTO.commentThreadItem);
            this.VideoRating = videoDetailDTO.videoRating;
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

        public void RenderOwnPlayList(List<PlayListDTO> playListDTOs)
        {
            this.PlayListDTOs = new ObservableCollection<PlayListDTO>(playListDTOs);
        }

        public void RenderVideoRating(string videoRating)
        {
            this.VideoRating = videoRating;
        }

        public void RenderVideoCahnnelSubscription(bool isSubscription)
        {
            this.IsSubscription = isSubscription;
        }

        public void RenderAddVideoCommentThread(CommentThreadItem newCommentThread)
        {
            this.CommentThreadItems.Insert(0, newCommentThread);
        }

        public void RenderRemoveVideoCommentThread(string commentId)
        {
            CommentThreadItem removeCommentThread = this.CommentThreadItems.FirstOrDefault(x => x.CommentId == commentId);

            this.CommentThreadItems.Remove(removeCommentThread);
        }

        public void RenderModifyVideoComment(CommentThreadItem newCommentThread)
        {
            CommentThreadItem modifyCommentThread = this.CommentThreadItems.FirstOrDefault(x => x.CommentId == newCommentThread.CommentId);

            modifyCommentThread.ChannelId = newCommentThread.ChannelId;
            modifyCommentThread.CommentId = newCommentThread.CommentId;
            modifyCommentThread.TextOrigin = newCommentThread.TextOrigin;
            modifyCommentThread.AuthorDisplayName = newCommentThread.AuthorDisplayName;
            modifyCommentThread.AuthorProfileImageUrl = newCommentThread.AuthorProfileImageUrl;
            modifyCommentThread.AuthorChannelUrl = newCommentThread.AuthorChannelUrl;
            modifyCommentThread.AuthorChannelId = newCommentThread.AuthorChannelId;
            modifyCommentThread.LikeCount = newCommentThread.LikeCount;
            modifyCommentThread.PublishedAt = newCommentThread.PublishedAt;

            //this.CommentIsVisible = !this.CommentIsVisible;
        }
    }
}
