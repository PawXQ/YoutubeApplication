using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeApplication.Contract
{
    internal class MainViewModelContract
    {
        internal interface IMainViewModelPresenter
        {
            Task GetUserInfoAsync();
        }
    }
}
