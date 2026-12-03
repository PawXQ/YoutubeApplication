using HttpUtility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        }

        internal interface IVideoDetailView
        {
            void RenderVideoDetail(VideoDetailDTO videoDetailDTO);
        }
    }
}
