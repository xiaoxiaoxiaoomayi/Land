namespace Gin.Event
{
    public static class EventRegister
    {
        /// <summary>按事件编号订阅，同一回调只注册一次。</summary>
        public static void Register(int s, EventPool.Action action) => Listeners<EventPool.Action>.Add(s, action);

        /// <summary>取消指定回调，从下一次分发开始生效。</summary>
        public static void UnRegister(int s, EventPool.Action action) => Listeners<EventPool.Action>.Remove(s, action);

        /// <summary>移除该编号和参数签名下的全部监听。</summary>
        public static void RemoveAllRegister(int s) => Listeners<EventPool.Action>.Clear(s);
    }
    public static class EventRegister<T1>
    {
        /// <summary>按事件编号订阅，同一回调只注册一次。</summary>
        public static void Register(int s, EventPool<T1>.Action<T1> action) => Listeners<EventPool<T1>.Action<T1>>.Add(s, action);

        /// <summary>取消指定回调，从下一次分发开始生效。</summary>
        public static void UnRegister(int s, EventPool<T1>.Action<T1> action) => Listeners<EventPool<T1>.Action<T1>>.Remove(s, action);

        /// <summary>移除该编号和参数签名下的全部监听。</summary>
        public static void RemoveAllRegister(int s) => Listeners<EventPool<T1>.Action<T1>>.Clear(s);
    }
    public static class EventRegister<T1, T2>
    {
        /// <summary>按事件编号订阅，同一回调只注册一次。</summary>
        public static void Register(int s, EventPool<T1, T2>.Action<T1, T2> action) => Listeners<EventPool<T1, T2>.Action<T1, T2>>.Add(s, action);

        /// <summary>取消指定回调，从下一次分发开始生效。</summary>
        public static void UnRegister(int s, EventPool<T1, T2>.Action<T1, T2> action) => Listeners<EventPool<T1, T2>.Action<T1, T2>>.Remove(s, action);

        /// <summary>移除该编号和参数签名下的全部监听。</summary>
        public static void RemoveAllRegister(int s) => Listeners<EventPool<T1, T2>.Action<T1, T2>>.Clear(s);
    }
    public static class EventRegister<T1, T2, T3>
    {
        /// <summary>按事件编号订阅，同一回调只注册一次。</summary>
        public static void Register(int s, EventPool<T1, T2, T3>.Action<T1, T2, T3> action) => Listeners<EventPool<T1, T2, T3>.Action<T1, T2, T3>>.Add(s, action);

        /// <summary>取消指定回调，从下一次分发开始生效。</summary>
        public static void UnRegister(int s, EventPool<T1, T2, T3>.Action<T1, T2, T3> action) => Listeners<EventPool<T1, T2, T3>.Action<T1, T2, T3>>.Remove(s, action);

        /// <summary>移除该编号和参数签名下的全部监听。</summary>
        public static void RemoveAllRegister(int s) => Listeners<EventPool<T1, T2, T3>.Action<T1, T2, T3>>.Clear(s);
    }
    public static class EventRegister<T1, T2, T3, T4>
    {
        /// <summary>按事件编号订阅，同一回调只注册一次。</summary>
        public static void Register(int s, EventPool<T1, T2, T3, T4>.Action<T1, T2, T3, T4> action) => Listeners<EventPool<T1, T2, T3, T4>.Action<T1, T2, T3, T4>>.Add(s, action);

        /// <summary>取消指定回调，从下一次分发开始生效。</summary>
        public static void UnRegister(int s, EventPool<T1, T2, T3, T4>.Action<T1, T2, T3, T4> action) => Listeners<EventPool<T1, T2, T3, T4>.Action<T1, T2, T3, T4>>.Remove(s, action);

        /// <summary>移除该编号和参数签名下的全部监听。</summary>
        public static void RemoveAllRegister(int s) => Listeners<EventPool<T1, T2, T3, T4>.Action<T1, T2, T3, T4>>.Clear(s);
    }
    public static class EventRegister<T1, T2, T3, T4, T5>
    {
        /// <summary>按事件编号订阅，同一回调只注册一次。</summary>
        public static void Register(int s, EventPool<T1, T2, T3, T4, T5>.Action<T1, T2, T3, T4, T5> action) => Listeners<EventPool<T1, T2, T3, T4, T5>.Action<T1, T2, T3, T4, T5>>.Add(s, action);

        /// <summary>取消指定回调，从下一次分发开始生效。</summary>
        public static void UnRegister(int s, EventPool<T1, T2, T3, T4, T5>.Action<T1, T2, T3, T4, T5> action) => Listeners<EventPool<T1, T2, T3, T4, T5>.Action<T1, T2, T3, T4, T5>>.Remove(s, action);

        /// <summary>移除该编号和参数签名下的全部监听。</summary>
        public static void RemoveAllRegister(int s) => Listeners<EventPool<T1, T2, T3, T4, T5>.Action<T1, T2, T3, T4, T5>>.Clear(s);
    }
    public static class EventRegister<T1, T2, T3, T4, T5, T6>
    {
        /// <summary>按事件编号订阅，同一回调只注册一次。</summary>
        public static void Register(int s, EventPool<T1, T2, T3, T4, T5, T6>.Action<T1, T2, T3, T4, T5, T6> action) => Listeners<EventPool<T1, T2, T3, T4, T5, T6>.Action<T1, T2, T3, T4, T5, T6>>.Add(s, action);

        /// <summary>取消指定回调，从下一次分发开始生效。</summary>
        public static void UnRegister(int s, EventPool<T1, T2, T3, T4, T5, T6>.Action<T1, T2, T3, T4, T5, T6> action) => Listeners<EventPool<T1, T2, T3, T4, T5, T6>.Action<T1, T2, T3, T4, T5, T6>>.Remove(s, action);

        /// <summary>移除该编号和参数签名下的全部监听。</summary>
        public static void RemoveAllRegister(int s) => Listeners<EventPool<T1, T2, T3, T4, T5, T6>.Action<T1, T2, T3, T4, T5, T6>>.Clear(s);
    }
    public static class EventRegister<T1, T2, T3, T4, T5, T6, T7>
    {
        /// <summary>按事件编号订阅，同一回调只注册一次。</summary>
        public static void Register(int s, EventPool<T1, T2, T3, T4, T5, T6, T7>.Action<T1, T2, T3, T4, T5, T6, T7> action) => Listeners<EventPool<T1, T2, T3, T4, T5, T6, T7>.Action<T1, T2, T3, T4, T5, T6, T7>>.Add(s, action);

        /// <summary>取消指定回调，从下一次分发开始生效。</summary>
        public static void UnRegister(int s, EventPool<T1, T2, T3, T4, T5, T6, T7>.Action<T1, T2, T3, T4, T5, T6, T7> action) => Listeners<EventPool<T1, T2, T3, T4, T5, T6, T7>.Action<T1, T2, T3, T4, T5, T6, T7>>.Remove(s, action);

        /// <summary>移除该编号和参数签名下的全部监听。</summary>
        public static void RemoveAllRegister(int s) => Listeners<EventPool<T1, T2, T3, T4, T5, T6, T7>.Action<T1, T2, T3, T4, T5, T6, T7>>.Clear(s);
    }
    public static class EventRegister<T1, T2, T3, T4, T5, T6, T7, T8>
    {
        /// <summary>按事件编号订阅，同一回调只注册一次。</summary>
        public static void Register(int s, EventPool<T1, T2, T3, T4, T5, T6, T7, T8>.Action<T1, T2, T3, T4, T5, T6, T7, T8> action) => Listeners<EventPool<T1, T2, T3, T4, T5, T6, T7, T8>.Action<T1, T2, T3, T4, T5, T6, T7, T8>>.Add(s, action);

        /// <summary>取消指定回调，从下一次分发开始生效。</summary>
        public static void UnRegister(int s, EventPool<T1, T2, T3, T4, T5, T6, T7, T8>.Action<T1, T2, T3, T4, T5, T6, T7, T8> action) => Listeners<EventPool<T1, T2, T3, T4, T5, T6, T7, T8>.Action<T1, T2, T3, T4, T5, T6, T7, T8>>.Remove(s, action);

        /// <summary>移除该编号和参数签名下的全部监听。</summary>
        public static void RemoveAllRegister(int s) => Listeners<EventPool<T1, T2, T3, T4, T5, T6, T7, T8>.Action<T1, T2, T3, T4, T5, T6, T7, T8>>.Clear(s);
    }
}
