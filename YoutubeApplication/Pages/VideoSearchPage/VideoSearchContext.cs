using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using YoutubeApplication.Models;
using static YoutubeApplication.Contract.VideoSearchContract;
using YoutubeApplication.Presenter;
using YoutubeApplication.Utility;

namespace YoutubeApplication.Pages.VideoSearchPage
{
    [AddINotifyPropertyChangedInterface]
    internal class VideoSearchContext : IVideoSearchView, INavigationAware
    {

        IVideoSearchPresenter _videoSearchPresenter;

        public ICommand SelectedPageTitleCommand { get; set; }
        public ICommand GetPlayListsCommand { get; set; }


        public int TotalItemsCount { get; set; }  // 總資料筆數
        public int CountPerPage { get; set; } = 11;  // 每頁資料筆數

        private string _selectedPageTitle = "1";


        public ObservableCollection<SearchVideoDTO> RenderSearchVideos { get; set; }
        private List<SearchVideoDTO> TotalSearchVideoDTOs { get; set; }

        public ObservableCollection<PlayListDTO> PlayListDTOs { get; set; }

        public VideoSearchContext()
        {
            this._videoSearchPresenter = new VideoSearchPresenter(this);

            this.SelectedPageTitleCommand = new RelayCommand<string>((x) =>
            {
                this._selectedPageTitle = x;

                int pageTitleNum = int.TryParse(this._selectedPageTitle, out int size) ? size : 10;
                List<SearchVideoDTO> CalculateSearchVideoDTOs = TotalSearchVideoDTOs.Skip((pageTitleNum - 1) * CountPerPage).Take(CountPerPage).ToList();
                this.RenderSearchVideos = new ObservableCollection<SearchVideoDTO>(CalculateSearchVideoDTOs);

            }, (x) => true);

            this.GetPlayListsCommand = new RelayCommand(() => _videoSearchPresenter.GetOwnPlayList(), () => true);
        }


        public void RenderVideoSearch(List<SearchVideoDTO> searchVideoDTOs)
        {
            this.TotalSearchVideoDTOs = searchVideoDTOs;

            int pageTitleNum = int.TryParse(this._selectedPageTitle, out int size) ? size : 10;
            List<SearchVideoDTO> CalculateSearchVideoDTOs = TotalSearchVideoDTOs.Skip((pageTitleNum - 1) * CountPerPage).Take(CountPerPage).ToList();
            this.RenderSearchVideos = new ObservableCollection<SearchVideoDTO>(CalculateSearchVideoDTOs);


            this.TotalItemsCount = searchVideoDTOs.Count;
        }

        public void RenderOwnPlayList(List<PlayListDTO> playListDTOs)
        {
            this.PlayListDTOs = new ObservableCollection<PlayListDTO>(playListDTOs);
        }

        public async Task OnNavigated(object data)
        {
            if (data is VideoSearchQueryDTO query)
            {
                await _videoSearchPresenter.VideoSearch(
                      query.QueryText,
                      query.PublishedAfter,
                      query.VideoDuration,
                      query.SearchType,
                      query.VideoDefinition,
                      query.VideoType
                  );
            }
        }
    }
}
