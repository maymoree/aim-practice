// // SimplePool.cs
// using UnityEngine;
// using System.Collections.Generic;

// public class SimplePool<T> where T : Component
// {
//     readonly T prefab;
//     readonly Transform parent;
//     readonly Queue<T> q = new();

//     public SimplePool(T prefab, int initial, Transform parent = null)
//     {
//         this.prefab = prefab;
//         this.parent = parent;
//         for (int i = 0; i < initial; i++)
//         {
//             var obj = Object.Instantiate(prefab, parent);
//             obj.gameObject.SetActive(false);
//             q.Enqueue(obj);
//         }
//     }

//     public T Get()
//     {
//         if (q.Count == 0)
//         {
//             var obj = Object.Instantiate(prefab, parent);
//             obj.gameObject.SetActive(false);
//             q.Enqueue(obj);
//         }
//         return q.Dequeue();
//     }

//     public void Return(T item) => q.Enqueue(item);
// }

using UnityEngine;
using System.Collections.Generic;

public class SimplePool<T> where T : Component
{
    readonly T prefab;
    readonly Transform parent;

    readonly Queue<T> q = new();         // Inactive items
    readonly List<T> active = new();     // Active items

    public SimplePool(T prefab, int initial, Transform parent = null)
    {
        this.prefab = prefab;
        this.parent = parent;
        for (int i = 0; i < initial; i++)
        {
            var obj = Object.Instantiate(prefab, parent);
            obj.gameObject.SetActive(false);
            q.Enqueue(obj);
        }
    }

    public T Get()
    {
        if (q.Count == 0)
        {
            var obj = Object.Instantiate(prefab, parent);
            obj.gameObject.SetActive(false);
            q.Enqueue(obj);
        }

        var item = q.Dequeue();
        item.gameObject.SetActive(true);
        active.Add(item); // ✅ Track it
        return item;
    }

    public void Return(T item)
    {
        item.gameObject.SetActive(false);
        active.Remove(item); // ✅ Remove from active list
        q.Enqueue(item);
    }

    public IEnumerable<T> AllActive()
    {
        return active;
    }
}
