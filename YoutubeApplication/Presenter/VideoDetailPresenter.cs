using HttpUtility.Model;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeApi;
using YoutubeApi.Enum;
using YoutubeApi.Model;
using YoutubeApplication.Models;
using static YoutubeApplication.Contract.VideoDetailContract;
using static YoutubeApplication.Contract.VideoSearchContract;

namespace YoutubeApplication.Presenter
{
    internal class VideoDetailPresenter : IVideoDetailPresenter
    {
        IVideoDetailView _videoDetailView;
        YoutubeContext youtubeContext;

        private ConcurrentBag<PlayListDTO> playListDTOs = new ConcurrentBag<PlayListDTO>();

        public VideoDetailPresenter(IVideoDetailView videoDerailView)
        {
            this._videoDetailView = videoDerailView;

            this.youtubeContext = new YoutubeContext();
        }

        public async Task VideoDeatilSearch(VideoBasicInfo videoBasicInfo)
        {
            VideoDetailDTO videoDetailDTO = new VideoDetailDTO(videoBasicInfo);


            ResponseResult<GetVideoCommentThread> videoCommentThread = await GetVideoCommentThread(videoBasicInfo.videoId);
            ResponseResult<GetVideoInfo> videolInfo = await GetVideoInfo(videoBasicInfo.videoId);

            string channelId = videolInfo.Data.items[0].snippet.channelId;
            videoDetailDTO.channelId = channelId;
            ResponseResult<GetChannelsInfo> channelsInfo = await GetChannelsInfo(channelId);


            videoDetailDTO.description = videolInfo.Data.items[0].snippet.description;
            videoDetailDTO.commentThreadItem = videoCommentThread.Data.items.Select(x =>
            {
                var snippet = x.snippet.topLevelComment.snippet;
                return new CommentThreadItem()
                {
                    ToplevelcommentId = x.snippet.topLevelComment.id,
                    TextOrigin = snippet.textOriginal,
                    AuthorDisplayName = snippet.authorDisplayName,
                    AuthorProfileImageUrl = snippet.authorProfileImageUrl,
                    AuthorChannelUrl = snippet.authorChannelUrl,
                    AuthorChannelId = snippet.authorChannelId.value,
                    LikeCount = snippet.likeCount,
                    PublishedAt = snippet.publishedAt,
                };
            }).ToList();
            videoDetailDTO.channelSubscriber = channelsInfo.Data.items[0].statistics.subscriberCount;

            ResponseResult<VideoRatingInfo> videoRatingInfo = await GetVideoRatingInfo(videoBasicInfo.videoId);
            videoDetailDTO.videoRating = videoRatingInfo.Data.items[0].rating;

            this._videoDetailView.RenderVideoDetail(videoDetailDTO);
        }

        public Task<ResponseResult<GetChannelsInfo>> GetChannelsInfo(string channelsId)
        {
            return youtubeContext.Channels.GetChannelsInfoAsync(channelsId);
        }

        public Task<ResponseResult<GetVideoCommentThread>> GetVideoCommentThread(string videoId)
        {
            return youtubeContext.CommentThread.GetVideoCommentThreadAsync(videoId); ;
        }

        public Task<ResponseResult<GetVideoInfo>> GetVideoInfo(string id)
        {
            return youtubeContext.Video.GetVideoInfoAsync(id); ;
        }

        public async Task GetOwnPlayList()
        {
            ResponseResult<GetPlayList> responseResult = await youtubeContext.PlayList.GetPlayListAsync();
            playListDTOs = new ConcurrentBag<PlayListDTO>();

            foreach (var item in responseResult.Data.items)
            {
                PlayListDTO playListDTO = new PlayListDTO();

                playListDTO.PlaylistId = item.id;
                playListDTO.Title = item.snippet.title;
                playListDTO.Thumbnails = item.snippet.thumbnails.medium.url;

                playListDTOs.Add(playListDTO);
            }

            this._videoDetailView.RenderOwnPlayList(playListDTOs.ToList());
        }

        public async Task SubscriptionChannel(string channelId)
        {
            _ = await youtubeContext.Subscription.SubscriptionChannelAsync(channelId);
        }

        public void VideoRating(string id, VideoRating videoRating)
        {
            youtubeContext.Video.VideoRatingAsync(id, videoRating);
        }

        public Task<ResponseResult<VideoRatingInfo>> GetVideoRatingInfo(string id)
        {
            return youtubeContext.Video.GetVideoRatingInfoAsync(id);
        }
    }
}
