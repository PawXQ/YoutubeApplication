using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeApplication.Models
{
    [AddINotifyPropertyChangedInterface]
    internal class CommentThreadItem
    {
        public string ChannelId { get; set; }
        public string TextOrigin { get; set; }
        public string VideoId { get; set; }
        public string CommentId { get; set; }
        public string AuthorDisplayName { get; set; }
        public string AuthorProfileImageUrl { get; set; }
        public string AuthorChannelUrl { get; set; }
        public string AuthorChannelId { get; set; }
        public int LikeCount { get; set; }
        public DateTime PublishedAt { get; set; }
        public bool IsEditing { get; set; } = false;
    }
}
