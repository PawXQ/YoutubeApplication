using HttpUtility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeApi;
using YoutubeApi.Model;
using static YoutubeApplication.Contract.MainViewModelContract;
using static YoutubeApplication.Contract.VideoDetailContract;

namespace YoutubeApplication.Presenter
{
    internal class MainViewModelPresenter : IMainViewModelPresenter
    {
        YoutubeContext youtubeContext;

        public MainViewModelPresenter()
        {
            this.youtubeContext = new YoutubeContext();
        }

        public async Task GetUserInfoAsync()
        {
            ResponseResult<GetChannelsInfo> channelsInfo = await youtubeContext.Channels.GetChannelsInfoAsync();

            App.UserInfo.ChannelId = channelsInfo.Data.items[0].id;
        }
    }
}
