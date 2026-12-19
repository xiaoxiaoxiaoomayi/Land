namespace Gin.Event
{
    public static class EventPool
    {
        /// <summary>保留原有 0 参数回调的委托签名。</summary>
        public delegate void Action();
    }
    public static class EventPool<T1>
    {
        /// <summary>保留原有 1 参数回调的委托签名。</summary>
        public delegate void Action<TArg1>(TArg1 value1);
    }
    public static class EventPool<T1, T2>
    {
        /// <summary>保留原有 2 参数回调的委托签名。</summary>
        public delegate void Action<TArg1, TArg2>(TArg1 value1, TArg2 value2);
    }
    public static class EventPool<T1, T2, T3>
    {
        /// <summary>保留原有 3 参数回调的委托签名。</summary>
        public delegate void Action<TArg1, TArg2, TArg3>(TArg1 value1, TArg2 value2, TArg3 value3);
    }
    public static class EventPool<T1, T2, T3, T4>
    {
        /// <summary>保留原有 4 参数回调的委托签名。</summary>
        public delegate void Action<TArg1, TArg2, TArg3, TArg4>(TArg1 value1, TArg2 value2, TArg3 value3, TArg4 value4);
    }
    public static class EventPool<T1, T2, T3, T4, T5>
    {
        /// <summary>保留原有 5 参数回调的委托签名。</summary>
        public delegate void Action<TArg1, TArg2, TArg3, TArg4, TArg5>(TArg1 value1, TArg2 value2, TArg3 value3, TArg4 value4, TArg5 value5);
    }
    public static class EventPool<T1, T2, T3, T4, T5, T6>
    {
        /// <summary>保留原有 6 参数回调的委托签名。</summary>
        public delegate void Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6>(TArg1 value1, TArg2 value2, TArg3 value3, TArg4 value4, TArg5 value5, TArg6 value6);
    }
    public static class EventPool<T1, T2, T3, T4, T5, T6, T7>
    {
        /// <summary>保留原有 7 参数回调的委托签名。</summary>
        public delegate void Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7>(TArg1 value1, TArg2 value2, TArg3 value3, TArg4 value4, TArg5 value5, TArg6 value6, TArg7 value7);
    }
    public static class EventPool<T1, T2, T3, T4, T5, T6, T7, T8>
    {
        /// <summary>保留原有 8 参数回调的委托签名。</summary>
        public delegate void Action<TArg1, TArg2, TArg3, TArg4, TArg5, TArg6, TArg7, TArg8>(TArg1 value1, TArg2 value2, TArg3 value3, TArg4 value4, TArg5 value5, TArg6 value6, TArg7 value7, TArg8 value8);
    }
}
