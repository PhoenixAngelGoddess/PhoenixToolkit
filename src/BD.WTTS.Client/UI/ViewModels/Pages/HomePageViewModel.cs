using BD.WTTS.Client.Resources;
using DynamicData;
using static BD.WTTS.Services.IMicroServiceClient;

namespace BD.WTTS.UI.ViewModels;

public sealed partial class HomePageViewModel : TabItemViewModel
{
    public const string OfficialWebsite_Article = Constants.Urls.OfficialWebsite_Article;
    public const string OfficialWebsite_Article_Detail_ = Constants.Urls.OfficialWebsite_Article_Detail_;

    public override string Name => Strings.Welcome;

    public override string IconKey => "avares://BD.WTTS.Client.Avalonia/UI/Assets/Icons/home.ico";

    [Reactive]
    public partial ObservableCollection<ArticleItemDTO> Articles { get; set; }

    [Reactive]
    public partial ObservableCollection<AdvertisementDTO> NavigationBanners { get; set; }

    [Reactive]
    public partial bool IsArticlesLoading { get; set; } = true;

    [Reactive]
    public partial bool IsBannersLoading { get; set; } = true;

    bool isLoading;

    public ICommand NavgationToMenuPageCommand { get; }

    public HomePageViewModel()
    {
        Articles = new ObservableCollection<ArticleItemDTO>();
        NavigationBanners = new ObservableCollection<AdvertisementDTO>();

        NavgationToMenuPageCommand = ReactiveCommand.Create<TabItemViewModel>(NavgationToMenuPage);
    }

    public async Task GetServerContent()
    {
        if (isLoading)
            return;

        isLoading = true;
        IsArticlesLoading = IsBannersLoading = true;
        try
        {
            await Task.WhenAll(LoadArticles(), LoadBanners());
        }
        finally
        {
            isLoading = false;
        }
    }

    /// <summary>
    /// 首页最新消息（自用分支：不再请求官方文章/资讯接口，首页不展示任何推广资讯）
    /// </summary>
    Task LoadArticles()
    {
        Articles.Clear();
        IsArticlesLoading = false;
        return Task.CompletedTask;
    }

    /// <summary>
    /// 首页横幅（自用分支：不再请求服务端广告位，首页不展示任何推广横幅）
    /// </summary>
    Task LoadBanners()
    {
        NavigationBanners.Clear();
        IsBannersLoading = false;
        return Task.CompletedTask;
    }

    public void NavgationToMenuPage(TabItemViewModel tabItem)
    {
        INavigationService.Instance.Navigate(tabItem.PageType);
    }
}
