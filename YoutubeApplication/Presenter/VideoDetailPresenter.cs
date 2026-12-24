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
                    ChannelId = snippet.channelId,
                    VideoId = snippet.videoId,
                    CommentId = x.id,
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

            ResponseResult<VideoRatingInfo> videoRatingInfo = await GetVideoRatingInfoAsync(videoBasicInfo.videoId);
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
            ResponseResult<GetSubScriptionChannel> getSubScriptionChannel = await GetSubscriptionChannelByIdAsync(channelId);

            if (getSubScriptionChannel.Data.items.Length == 0)
            {
                await youtubeContext.Subscription.SubscriptionChannelAsync(channelId);
            }
            else
            {
                await youtubeContext.Subscription.UnScriptionChannelAsync(getSubScriptionChannel.Data.items[0].id);
            }

            GetSubscriptionChannelById(channelId);
        }

        public async void VideoRatingAsync(string id, VideoRating videoRating)
        {
            ResponseResult<VideoRatingInfo> videoRatingInfo = await GetVideoRatingInfoAsync(id);

            string currenrVideoRatingInfo = videoRatingInfo.Data.items[0].rating;

            if (videoRating == VideoRating.Like && currenrVideoRatingInfo == "like") videoRating = VideoRating.None;
            else if (videoRating == VideoRating.Dislike && currenrVideoRatingInfo == "dislike") videoRating = VideoRating.None;

            await youtubeContext.Video.VideoRatingAsync(id, videoRating);
            GetVideoRatingInfo(id);
        }

        public async void GetVideoRatingInfo(string id)
        {
            ResponseResult<VideoRatingInfo> videoRatingInfo = await GetVideoRatingInfoAsync(id);

            this._videoDetailView.RenderVideoRating(videoRatingInfo.Data.items[0].rating);
        }

        public Task<ResponseResult<VideoRatingInfo>> GetVideoRatingInfoAsync(string id)
        {
            return youtubeContext.Video.GetVideoRatingInfoAsync(id);
        }

        public async void GetSubscriptionChannelById(string channelId)
        {
            bool isSubscription = false;
            ResponseResult<GetSubScriptionChannel> getSubScriptionChannel = await GetSubscriptionChannelByIdAsync(channelId);

            if (getSubScriptionChannel.Data.items.Length != 0) isSubscription = true;

            this._videoDetailView.RenderVideoCahnnelSubscription(isSubscription);
        }


        public Task<ResponseResult<GetSubScriptionChannel>> GetSubscriptionChannelByIdAsync(string channelId)
        {
            return youtubeContext.Subscription.GetSubscriptionByChannelIdAsync(channelId);
        }

        public async void AddVideoCommentThread(string channelId, string videoId, string comment)
        {
            ResponseResult<AddVideoCommentThread> addVideoCommentThreadResult = await youtubeContext.CommentThread.AddVideoCommentThreadAsync(channelId, videoId, comment);

            var snippet = addVideoCommentThreadResult.Data.snippet.topLevelComment.snippet;

            CommentThreadItem commentThreadItem = new CommentThreadItem()
            {
                ChannelId = channelId,
                VideoId = snippet.videoId,
                CommentId = addVideoCommentThreadResult.Data.id,
                TextOrigin = snippet.textOriginal,
                AuthorDisplayName = snippet.authorDisplayName,
                AuthorProfileImageUrl = snippet.authorProfileImageUrl,
                AuthorChannelUrl = snippet.authorChannelUrl,
                AuthorChannelId = snippet.authorChannelId.value,
                LikeCount = snippet.likeCount,
                PublishedAt = snippet.publishedAt,
            };

            this._videoDetailView.RenderAddVideoCommentThread(commentThreadItem);
        }

        public async void DeleteComment(string commentId)
        {
            await youtubeContext.Comment.DeleteCommentAsync(commentId);

            this._videoDetailView.RenderRemoveVideoCommentThread(commentId);
        }

        public async void ModifyCommentAsync(string channelId, string commentId, string comment)
        {
            ResponseResult<ModifyComment> modifyCommentResult = await youtubeContext.Comment.ModifyCommentAsync(channelId, commentId, comment);

            var snippet = modifyCommentResult.Data.snippet;

            CommentThreadItem commentThreadItem = new CommentThreadItem()
            {
                ChannelId = snippet.channelId,
                CommentId = modifyCommentResult.Data.id,
                TextOrigin = snippet.textOriginal,
                AuthorDisplayName = snippet.authorDisplayName,
                AuthorProfileImageUrl = snippet.authorProfileImageUrl,
                AuthorChannelUrl = snippet.authorChannelUrl,
                AuthorChannelId = snippet.authorChannelId.value,
                LikeCount = snippet.likeCount,
                PublishedAt = snippet.publishedAt,
            };

            this._videoDetailView.RenderModifyVideoComment(commentThreadItem);
        }
    }
}
