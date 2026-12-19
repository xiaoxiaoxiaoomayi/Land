using System;
using System.Collections.Generic;
using UnityEngine.Events;

namespace Gin.Event
{
    /// <summary>可观察值，支持内部保存或绑定外部读写方法。</summary>
    public sealed class EventProperty<T>
    {
        private readonly UnityEvent<T> _read = new();
        private readonly UnityEvent<T> _write = new();
        private readonly Func<T> _getter;
        private readonly Action<T> _setter;
        private readonly Func<T, T, bool> _equal = EqualityComparer<T>.Default.Equals;
        private T _value;
        private T Current => _getter == null ? _value : _getter();

        /// <summary>使用类型默认值。</summary>
        public EventProperty() { }
        /// <summary>指定初始值。</summary>
        public EventProperty(T value) => _value = value;
        /// <summary>指定比较规则，过滤重复赋值。</summary>
        public EventProperty(T value, Func<T, T, bool> equaler) : this(value) => _equal = equaler;
        /// <summary>将读写转交给外部数据源。</summary>
        public EventProperty(Func<T> getter, Action<T> setter)
        {
            _getter = getter ?? throw new ArgumentNullException(nameof(getter));
            _setter = setter ?? throw new ArgumentNullException(nameof(setter));
        }

        /// <summary>保留原项目属性名，读写分别通知。</summary>
        public T propValue
        {
            get
            {
                var current = Current;
                _read.Invoke(current);
                return current;
            }
            set
            {
                if (_equal(value, Current)) return;
                if (_setter == null) _value = value;
                else _setter(value);
                Invoke();
            }
        }

        /// <summary>通知监听器同步当前值。</summary>
        public void Invoke() => _write.Invoke(Current);
        /// <summary>首次绑定时主动同步。</summary>
        public void Init() => Invoke();
        /// <summary>订阅值变化。</summary>
        public void AddSetListener(UnityAction<T> call) => _write.AddListener(call);
        /// <summary>解除值变化监听。</summary>
        public void RemoveSetListener(UnityAction<T> call) => _write.RemoveListener(call);
        /// <summary>清空写监听。</summary>
        public void RemoveAllSetListener() => _write.RemoveAllListeners();
        /// <summary>订阅读取。</summary>
        public void AddGetListener(UnityAction<T> call) => _read.AddListener(call);
        /// <summary>解除读取监听。</summary>
        public void RemoveGetListener(UnityAction<T> call) => _read.RemoveListener(call);
        /// <summary>清空读监听。</summary>
        public void RemoveAllGetListener() => _read.RemoveAllListeners();
    }
}
