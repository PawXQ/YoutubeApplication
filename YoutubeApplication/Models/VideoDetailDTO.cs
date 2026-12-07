using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static YoutubeApplication.Contract.PlayListItemContract;
using System.Windows.Input;
using YoutubeApplication.Presenter;
using YoutubeApplication.Utility;
using static YoutubeApi.Model.GetVideoCommentThread;

namespace YoutubeApplication.Models
{
    internal class VideoDetailDTO
    {
        public VideoBasicInfo videoInfo { get; set; }
        public List<CommentThreadItem> commentThreadItem { get; set; }
        public string channelSubscriber { get; set; }
        public string description { get; set; }
        public string channelId { get; set; }
        public string videoRating { get; set; }

        public VideoDetailDTO(VideoBasicInfo videoInfo)
        {
            this.videoInfo = videoInfo;
        }
    }
}
