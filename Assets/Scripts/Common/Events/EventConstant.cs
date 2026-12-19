namespace Gin.Event
{
    public static class EventConstant
    {
        /// <summary>语言切换完成，参数为 LanguageEnum。</summary>
        public const int OnLanguageChanged = 1000000;
        /// <summary>按当前语言重新绘制所有文本，无参数。</summary>
        public const int OnLanguageRefresh = 1001000;
    }
}
