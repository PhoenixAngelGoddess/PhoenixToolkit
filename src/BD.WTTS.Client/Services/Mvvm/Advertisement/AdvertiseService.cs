// ReSharper disable once CheckNamespace
// -----------------------------------------------------------------------------
// 基于 Watt Toolkit（上游仓库 https://github.com/BeyondDimension/SteamTools ，GPL-3.0）修改
// 修改内容：停用内置广告接口与广告位展示；本文件属本机自用分支，不对外分发。
// 原始版权归 BeyondDimension 及 Watt Toolkit 贡献者所有，本修改部分由 Phoenix Studio 维护。
// -----------------------------------------------------------------------------
namespace BD.WTTS.Services;

/// <summary>
/// 广告服务（本机自用分支：已停用）
/// <para>保留原有属性与命令形状，避免现有视图绑定与调用方编译中断；不再发起任何广告接口请求。</para>
/// </summary>
public sealed partial class AdvertiseService : ReactiveObject
{
    static readonly Lazy<AdvertiseService> mCurrent = new(() => new(), LazyThreadSafetyMode.ExecutionAndPublication);

    public static AdvertiseService Current => mCurrent.Value;

    [Reactive]
    public partial ObservableCollection<AdvertisementDTO>? HorizontalBannerAdvertisements { get; set; }

    [Reactive]
    public partial ObservableCollection<AdvertisementDTO>? VerticalBannerAdvertisements { get; set; }

    [Reactive]
    public partial bool IsInitialized { get; set; }

    /// <summary>
    /// 是否展示广告，自用分支固定为 <see langword="false"/>
    /// </summary>
    [Reactive]
    public partial bool IsShowAdvertise { get; set; }

    public ICommand ClickAdvertisementCommand { get; }

    AdvertiseService()
    {
        HorizontalBannerAdvertisements = new ObservableCollection<AdvertisementDTO>();
        VerticalBannerAdvertisements = new ObservableCollection<AdvertisementDTO>();
        ClickAdvertisementCommand = ReactiveCommand.Create<AdvertisementDTO>(static _ => { });
    }

    /// <summary>
    /// 初始化（自用分支：不请求接口）
    /// </summary>
    public void InitAdvertise()
    {
        if (IsInitialized) return;
        IsInitialized = true;
        IsShowAdvertise = false;
    }

    /// <summary>
    /// 刷新广告（自用分支：空实现，不访问广告接口）
    /// </summary>
    public Task RefrshAdvertiseAsync() => Task.CompletedTask;
}
