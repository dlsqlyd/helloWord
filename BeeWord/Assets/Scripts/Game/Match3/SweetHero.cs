using Slot.Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 英雄数据()
/// </summary>
namespace Slot.Game.Match3
{
public class SweetHero : MonoBehaviour
{
    // 星星表现允许显示的最大数量
    private const int MaxVisibleStarCount = 10;
    // 星级数字缓存
    private static readonly string[] StarCountTexts = { "", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" };
    // 当前英雄配置ID
    private int heroId;
    // 当前英雄附加星级
    private int star;
    // 当前格子的英雄Spine模板
    private UISpineRoleObject heroSpineObject;
    
    public RectTransform starGroup;
    // 当前格子的星星图标
    public Image starImage;
    // 当前格子的星级数字
    public TextMeshProUGUI starCountText;

    // 获取或更新当前英雄配置ID
    public int HeroId
    {
        get
        {
            return heroId;
        }
        set
        {
            SetHeroData(value, star);
        }
    }

    // 获取当前英雄附加星级
    public int Star => star;

    // Spine资源加载并显示后才播放新英雄的生成表现
    public bool IsSpineReady => heroSpineObject != null
        && heroSpineObject.skeletonGraphic != null
        && heroSpineObject.skeletonGraphic.gameObject.activeInHierarchy
        && heroSpineObject.skeletonGraphic.skeletonDataAsset != null;

    // 同步更新英雄配置和附加星级
    public void SetHeroData(int requestedHeroId, int requestedStar)
    {
        bool heroChanged = heroId != requestedHeroId;
        heroId = requestedHeroId;
        star = Mathf.Max(0, requestedStar);
        if (heroChanged)
            RefreshView(heroId);
        RefreshStarView();
    }
    
    // 根据英雄配置刷新Spine
    private void RefreshView(int requestedHeroId)
    {
        HideSpine();

        HeroMergeCfg cfg = ConfigCenter.HeroMergeCfgColl.GetDataById(requestedHeroId);
        if (cfg == null)
        {
            Debug.LogError($"Match3英雄配置不存在 HeroId={requestedHeroId}");
            return;
        }

        RefreshSpine(cfg, requestedHeroId);
    }

    // 根据HeroMerge模型刷新当前格子的Spine
    private void RefreshSpine(HeroMergeCfg cfg, int requestedHeroId)
    {
        if (heroSpineObject == null)
            heroSpineObject = GetComponentInChildren<UISpineRoleObject>(true);
        if (heroSpineObject == null)
        {
            Debug.LogError($"Match3英雄格子缺少Spine模板 HeroId={requestedHeroId}", this);
            return;
        }
        if (string.IsNullOrEmpty(cfg.Model))
        {
            Debug.LogError($"Match3英雄Spine模型配置为空 HeroId={requestedHeroId}", this);
            return;
        }

        heroSpineObject.SetSpine($"Assets/GameRes/spines/hero/{cfg.Model}/{cfg.Model}_SkeletonData.asset", null);
    }

    // 隐藏旧Spine直到当前英雄资源准备完成
    private void HideSpine()
    {
        if (heroSpineObject == null)
            heroSpineObject = GetComponentInChildren<UISpineRoleObject>(true);
        if (heroSpineObject == null)
            return;

        heroSpineObject.SetShadowActive(false);
        if (heroSpineObject.skeletonGraphic != null)
            heroSpineObject.skeletonGraphic.gameObject.SetActive(false);
    }

    // 按当前星级刷新星星显隐和数字
    private void RefreshStarView()
    {
        if (starGroup == null || starImage == null || starCountText == null)
            return;

        int visibleStarCount = Mathf.Clamp(star, 0, MaxVisibleStarCount);
        starGroup.gameObject.SetActive(visibleStarCount > 0);
        starCountText.text = StarCountTexts[visibleStarCount];
    }

    // 初始化英雄显示组件
    public void Awake()
    {
        Init();
    }

    // 初始化英雄显示组件
    public void Init()
    {
        heroSpineObject = GetComponentInChildren<UISpineRoleObject>(true);
        RefreshStarView();
    }
}
}
