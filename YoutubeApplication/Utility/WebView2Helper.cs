using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using System;
using System.Windows;

namespace YoutubeApplication.Utility
{
    internal static class WebView2Helper
    {
        // 官方規範：使用 https:// 搭配你的 App 識別名稱或網域（不可填 https://www.youtube.com）
        private const string AppReferer = "https://youtubeapplication.app/";

        public static readonly DependencyProperty VideoIdProperty =
            DependencyProperty.RegisterAttached(
                "VideoId",
                typeof(string),
                typeof(WebView2Helper),
                new PropertyMetadata(null, OnVideoIdChanged));

        // 記錄該 WebView2 實例是否已掛載攔截器，避免切換影片時重複註冊事件
        //private static readonly DependencyProperty IsRefererHookedProperty =
        //    DependencyProperty.RegisterAttached(
        //        "IsRefererHooked",
        //        typeof(bool),
        //        typeof(WebView2Helper),
        //        new PropertyMetadata(false));

        public static string GetVideoId(DependencyObject obj) =>
            (string)obj.GetValue(VideoIdProperty);

        public static void SetVideoId(DependencyObject obj, string value) =>
            obj.SetValue(VideoIdProperty, value);

        private static async void OnVideoIdChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is WebView2 webView &&
                e.NewValue is string videoId &&
                !string.IsNullOrWhiteSpace(videoId))
            {
                await webView.EnsureCoreWebView2Async();
                webView.CoreWebView2.WebResourceRequested -= CoreWebView2_WebResourceRequested;
                //if (!(bool)webView.GetValue(IsRefererHookedProperty))
                //{
                webView.CoreWebView2.AddWebResourceRequestedFilter(
                        "https://www.youtube.com/embed/*",
                        CoreWebView2WebResourceContext.Document);

                webView.CoreWebView2.WebResourceRequested += CoreWebView2_WebResourceRequested;
                //    webView.SetValue(IsRefererHookedProperty, true);
                //}

                // 醒來時確認：1. 頁面沒被按返回關掉  2. 核心沒被釋放  3. VideoId 沒被換掉
                if (!webView.IsLoaded ||
                    webView.CoreWebView2 == null ||
                    !string.Equals(GetVideoId(webView), videoId, StringComparison.Ordinal))
                {
                    return;
                }

                string embedUrl = $"https://www.youtube.com/embed/{Uri.EscapeDataString(videoId)}?autoplay=1&mute=1";
                webView.CoreWebView2.Navigate(embedUrl);
            }
        }

        private static void CoreWebView2_WebResourceRequested(
            object sender,
            CoreWebView2WebResourceRequestedEventArgs e)
        {
            e.Request.Headers.SetHeader("Referer", AppReferer);
        }
    }
}