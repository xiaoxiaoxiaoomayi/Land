namespace Gin.Event
{
    public static class EventDispatcher
    {
        /// <summary>按注册顺序分发，回调中增删监听不会改变本轮快照。</summary>
        public static void Dispatch(int name)
        {
            foreach (var listener in Listeners<EventPool.Action>.Get(name))
            {
                try { listener(); }
                catch (System.Exception error) { UnityEngine.Debug.LogException(error); }
            }
        }
    }
    public static class EventDispatcher<T1>
    {
        /// <summary>按注册顺序分发，回调中增删监听不会改变本轮快照。</summary>
        public static void Dispatch(int name, T1 value1)
        {
            foreach (var listener in Listeners<EventPool<T1>.Action<T1>>.Get(name))
            {
                try { listener(value1); }
                catch (System.Exception error) { UnityEngine.Debug.LogException(error); }
            }
        }
    }
    public static class EventDispatcher<T1, T2>
    {
        /// <summary>按注册顺序分发，回调中增删监听不会改变本轮快照。</summary>
        public static void Dispatch(int name, T1 value1, T2 value2)
        {
            foreach (var listener in Listeners<EventPool<T1, T2>.Action<T1, T2>>.Get(name))
            {
                try { listener(value1, value2); }
                catch (System.Exception error) { UnityEngine.Debug.LogException(error); }
            }
        }
    }
    public static class EventDispatcher<T1, T2, T3>
    {
        /// <summary>按注册顺序分发，回调中增删监听不会改变本轮快照。</summary>
        public static void Dispatch(int name, T1 value1, T2 value2, T3 value3)
        {
            foreach (var listener in Listeners<EventPool<T1, T2, T3>.Action<T1, T2, T3>>.Get(name))
            {
                try { listener(value1, value2, value3); }
                catch (System.Exception error) { UnityEngine.Debug.LogException(error); }
            }
        }
    }
    public static class EventDispatcher<T1, T2, T3, T4>
    {
        /// <summary>按注册顺序分发，回调中增删监听不会改变本轮快照。</summary>
        public static void Dispatch(int name, T1 value1, T2 value2, T3 value3, T4 value4)
        {
            foreach (var listener in Listeners<EventPool<T1, T2, T3, T4>.Action<T1, T2, T3, T4>>.Get(name))
            {
                try { listener(value1, value2, value3, value4); }
                catch (System.Exception error) { UnityEngine.Debug.LogException(error); }
            }
        }
    }
    public static class EventDispatcher<T1, T2, T3, T4, T5>
    {
        /// <summary>按注册顺序分发，回调中增删监听不会改变本轮快照。</summary>
        public static void Dispatch(int name, T1 value1, T2 value2, T3 value3, T4 value4, T5 value5)
        {
            foreach (var listener in Listeners<EventPool<T1, T2, T3, T4, T5>.Action<T1, T2, T3, T4, T5>>.Get(name))
            {
                try { listener(value1, value2, value3, value4, value5); }
                catch (System.Exception error) { UnityEngine.Debug.LogException(error); }
            }
        }
    }
    public static class EventDispatcher<T1, T2, T3, T4, T5, T6>
    {
        /// <summary>按注册顺序分发，回调中增删监听不会改变本轮快照。</summary>
        public static void Dispatch(int name, T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6)
        {
            foreach (var listener in Listeners<EventPool<T1, T2, T3, T4, T5, T6>.Action<T1, T2, T3, T4, T5, T6>>.Get(name))
            {
                try { listener(value1, value2, value3, value4, value5, value6); }
                catch (System.Exception error) { UnityEngine.Debug.LogException(error); }
            }
        }
    }
    public static class EventDispatcher<T1, T2, T3, T4, T5, T6, T7>
    {
        /// <summary>按注册顺序分发，回调中增删监听不会改变本轮快照。</summary>
        public static void Dispatch(int name, T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6, T7 value7)
        {
            foreach (var listener in Listeners<EventPool<T1, T2, T3, T4, T5, T6, T7>.Action<T1, T2, T3, T4, T5, T6, T7>>.Get(name))
            {
                try { listener(value1, value2, value3, value4, value5, value6, value7); }
                catch (System.Exception error) { UnityEngine.Debug.LogException(error); }
            }
        }
    }
    public static class EventDispatcher<T1, T2, T3, T4, T5, T6, T7, T8>
    {
        /// <summary>按注册顺序分发，回调中增删监听不会改变本轮快照。</summary>
        public static void Dispatch(int name, T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6, T7 value7, T8 value8)
        {
            foreach (var listener in Listeners<EventPool<T1, T2, T3, T4, T5, T6, T7, T8>.Action<T1, T2, T3, T4, T5, T6, T7, T8>>.Get(name))
            {
                try { listener(value1, value2, value3, value4, value5, value6, value7, value8); }
                catch (System.Exception error) { UnityEngine.Debug.LogException(error); }
            }
        }
    }
}
