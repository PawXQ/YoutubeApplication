using HttpUtility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeApi.Enum;
using YoutubeApi.Model;
using YoutubeApplication.Models;
using YoutubeApplication.Utility;

namespace YoutubeApplication.Contract
{
    internal class VideoDetailContract
    {
        internal interface IVideoDetailPresenter
        {
            Task VideoDeatilSearch(VideoBasicInfo videoBasicInfo);
            Task<ResponseResult<GetVideoCommentThread>> GetVideoCommentThread(string videoId);
            Task<ResponseResult<GetChannelsInfo>> GetChannelsInfo(string channelsId);
            Task<ResponseResult<GetVideoInfo>> GetVideoInfo(string id);
            Task GetOwnPlayList();
            Task SubscriptionChannel(string channelId);
            void VideoRatingAsync(string id, VideoRating videoRating);
            Task<ResponseResult<VideoRatingInfo>> GetVideoRatingInfoAsync(string id);
            void GetVideoRatingInfo(string id);
            Task<ResponseResult<GetSubScriptionChannel>> GetSubscriptionChannelByIdAsync(string channelId);
            void GetSubscriptionChannelById(string channeId);
            void AddVideoCommentThread(string channelId, string videoId, string comment);
            void DeleteComment(string commentId);
            void ModifyCommentAsync(string channelId, string commentId, string comment);
        }

        internal interface IVideoDetailView
        {
            void RenderVideoDetail(VideoDetailDTO videoDetailDTO);
            void RenderOwnPlayList(List<PlayListDTO> playListDTOs);
            void RenderVideoRating(string videoRating);
            void RenderVideoCahnnelSubscription(bool isSubscription);
            void RenderAddVideoCommentThread(CommentThreadItem newCommentThread);
            void RenderRemoveVideoCommentThread(string commentId);
            void RenderModifyVideoComment(CommentThreadItem newCommentThread);
        }
    }
}
