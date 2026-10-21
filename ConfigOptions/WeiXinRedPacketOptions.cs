using BearPlan.Core.Attributes;

namespace BearPlan.Core.ConfigOptions;

/// <summary>
/// 微信红包配置（支付要素取 Senparc 全局 SenparcWeixinSetting，此处仅开关与金额区间）
/// </summary>
[OptionsSettings]
public class WeiXinRedPacketOptions
{
    /// <summary>
    /// 是否开启红包发放
    /// </summary>
    public bool IsEnable { get; set; }

    /// <summary>
    /// 随机金额下限（分，含）
    /// </summary>
    public int Min { get; set; }

    /// <summary>
    /// 随机金额上限（分，含）
    /// </summary>
    public int Max { get; set; }
}
