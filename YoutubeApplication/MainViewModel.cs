using HttpUtility.Model;
using Newtonsoft.Json;
using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using YoutubeApi;
using YoutubeApi.Interface;
using YoutubeApi.Model;
using YoutubeApplication.Models;
using YoutubeApplication.Pages.VideoSearchPage;
using YoutubeApplication.Presenter;
using YoutubeApplication.Utility;
using static YoutubeApplication.Contract.MainViewModelContract;
using static YoutubeApplication.Contract.VideoSearchContract;

namespace YoutubeApplication
{
    [AddINotifyPropertyChangedInterface]
    internal class MainViewModel
    {
        INavigationService _navigationService;
        IMainViewModelPresenter _mainViewModelPresenter;

        public ICommand ClickCommand { get; set; }
        public ICommand GetConfirmFilterCommand { get; set; }

        public string QueryText { get; set; }

        public SearchFilter SearchFilter { get; set; } = new SearchFilter();

        public MainViewModel(INavigationService navigationService)
        {
            this._mainViewModelPresenter = new MainViewModelPresenter();

            this._mainViewModelPresenter.GetUserInfoAsync();

            this._navigationService = navigationService;
            this.ClickCommand = new RelayCommand(ClickTask, () => true);

            this.GetConfirmFilterCommand = new RelayCommand<SearchFilter>((x) =>
            {
                this.SearchFilter = x;
            }, (x) => true);
        }

        public void ClickTask()
        {
            VideoSearchQueryDTO data = new VideoSearchQueryDTO
            {
                QueryText = this.QueryText,
                PublishedAfter = this.SearchFilter.PublishedAfter,
                VideoDuration = this.SearchFilter.VideoDuration,
                SearchType = this.SearchFilter.SearchType,
                VideoDefinition = this.SearchFilter.VideoDefinition,
                VideoType = this.SearchFilter.VideoType
            };

            _navigationService.Navigate(typeof(VideoSearch), data);
        }

        public SearchFilter GetConfirmFilterCommandTask(SearchFilter searchFilter)
        {
            return searchFilter;
        }
    }
}
