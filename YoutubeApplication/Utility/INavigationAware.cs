using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeApplication.Utility
{
    internal interface INavigationAware
    {
        Task OnNavigated(object data);
    }
}
