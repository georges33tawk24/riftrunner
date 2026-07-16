using System;
using System.Collections.Generic;
using UnityEngine;

namespace RiftRunner.Pooling
{
public sealed class ComponentPool<T>
    where T : Component
{
    private readonly Func<T> factory;
    private readonly Transform parent;
    private readonly Action<T> onAcquire;
    private readonly Action<T> onRelease;
    private readonly Stack<T> available = new Stack<T>();
    private readonly HashSet<T> active = new HashSet<T>();
    private readonly HashSet<T> all = new HashSet<T>();

    public ComponentPool(
        Func<T> factory,
        int initialCapacity,
        Transform parent = null,
        Action<T> onAcquire = null,
        Action<T> onRelease = null)
    {
        this.factory = factory ?? throw new ArgumentNullException(nameof(factory));
        if (initialCapacity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialCapacity));
        }

        this.parent = parent;
        this.onAcquire = onAcquire;
        this.onRelease = onRelease;
        for (int index = 0; index < initialCapacity; index++)
        {
            T component = Create();
            component.gameObject.SetActive(false);
            available.Push(component);
        }
    }

    public int ActiveCount
    {
        get { return active.Count; }
    }

    public int TotalCount
    {
        get { return all.Count; }
    }

    public T Acquire()
    {
        T component = available.Count > 0 ? available.Pop() : Create();
        if (!active.Add(component))
        {
            throw new InvalidOperationException("Pool attempted to acquire an already active component.");
        }

        component.gameObject.SetActive(true);
        onAcquire?.Invoke(component);
        return component;
    }

    public bool Release(T component)
    {
        if (component == null || !active.Remove(component))
        {
            return false;
        }

        onRelease?.Invoke(component);
        component.gameObject.SetActive(false);
        available.Push(component);
        return true;
    }

    private T Create()
    {
        T component = factory();
        if (component == null)
        {
            throw new InvalidOperationException("Pool factory returned null.");
        }

        if (!all.Add(component))
        {
            throw new InvalidOperationException("Pool factory returned a component it already owns.");
        }

        if (parent != null)
        {
            component.transform.SetParent(parent, false);
        }

        return component;
    }
}
}
