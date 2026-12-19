using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>叶子保存业务数量，父节点只表示子树合计。</summary>
public sealed class RedPointNode
{
    public string nodeName { get; }
    public int pointNum { get; private set; }
    public RedPointNode parentNode { get; }
    internal bool HasChildren { get; private set; }
    internal event RedPointSystem.OnPointNumChange Changed;

    internal RedPointNode(string name, RedPointNode parent)
    {
        nodeName = name;
        parentNode = parent;
        if (parent == null) return;
        if (!parent.HasChildren && parent.pointNum != 0)
            throw new InvalidOperationException($"请先清空叶子节点 {parent.nodeName} 的数量，再添加子节点。");
        parent.HasChildren = true;
    }

    /// <summary>先同步整条父链，再通知界面，保证回调能读取一致的汇总值。</summary>
    public void SetRedPointNum(int num)
    {
        if (num < 0) throw new ArgumentOutOfRangeException(nameof(num));
        if (HasChildren) throw new InvalidOperationException($"汇总节点 {nodeName} 不能直接赋值。");
        int delta = num - pointNum;
        if (delta == 0) return;
        for (var node = this; node != null; node = node.parentNode)
            if ((long)node.pointNum + delta > int.MaxValue) throw new OverflowException(node.nodeName);
        for (var node = this; node != null; node = node.parentNode)
            node.pointNum += delta;
        for (var node = this; node != null; node = node.parentNode)
            node.Changed?.Invoke(node);
    }
}

public sealed class RedPointSystem
{
    /// <summary>数量改变时传入对应节点。</summary>
    public delegate void OnPointNumChange(RedPointNode node);
    public static RedPointSystem Instance { get; private set; } = new();
    private readonly Dictionary<string, RedPointNode> _nodes = new();

    /// <summary>进入新会话时释放旧计数和监听。</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSession() => Instance = new RedPointSystem();

    /// <summary>按点分隔的完整路径声明节点，共用前缀自动汇总。</summary>
    public void InitRedPointTreeNode(params string[] paths)
    {
        foreach (var path in paths) EnsureNode(path);
    }

    private RedPointNode EnsureNode(string path)
    {
        if (_nodes.TryGetValue(path, out var node)) return node;
        int index = path.LastIndexOf('.');
        string name = path.Substring(index + 1);
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException($"无效红点路径 {path}");
        node = new RedPointNode(name, index < 0 ? null : EnsureNode(path.Substring(0, index)));
        _nodes.Add(path, node);
        return node;
    }

    /// <summary>写入叶子，允许数据先于界面到达。</summary>
    public void SetRedPointNum(string path, int count) => EnsureNode(path).SetRedPointNum(count);

    /// <summary>保留原项目注册和更新数量的组合接口。</summary>
    public void SetRedPointNodeCallBack(string strNode, OnPointNumChange callBack = null, int redPointNum = -1)
    {
        var node = EnsureNode(strNode);
        if (callBack != null)
        {
            node.Changed -= callBack;
            node.Changed += callBack;
        }
        if (redPointNum != -1) node.SetRedPointNum(redPointNum);
    }

    /// <summary>解除单个界面的监听。</summary>
    public void RemoveRedPointNodeCallBack(string strNode, OnPointNumChange callBack) => _nodes[strNode].Changed -= callBack;

    /// <summary>读取已声明或已绑定的节点，拼错路径会直接报错。</summary>
    public int GetRedPointNum(string strNode) => _nodes[strNode].pointNum;
}
