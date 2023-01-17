using System.Collections.Generic;
using UnityEngine;

public static class TransformExtensions 
{
    /// <summary>
    /// Destroy all children of a transform
    /// </summary>
    /// <param name="transform"></param>
    public static void DestroyChildren(this Transform transform) {
        foreach(Transform child in transform) {
            GameObject.Destroy(child.gameObject);
        }
    }

    /// <summary>
    /// Destroy all children of a transform
    /// </summary>
    /// <param name="transform"></param>
    public static void DestroyChildrenImmediate(this Transform transform) {
        foreach (Transform child in transform) {
            GameObject.DestroyImmediate(child.gameObject);
        }
    }

    /// <summary>
    /// Find a child of this transform with the given name even if its not an immediate child.
    /// </summary>
    /// <param name="aParent"></param>
    /// <param name="aName"></param>
    /// <param name="strategy">Default is FindDeepStrategy.Breadth which is usually preferred</param>
    /// <returns></returns>
    public static Transform FindDeepChild(this Transform aParent, string aName,
        FindDeepStrategy strategy = FindDeepStrategy.Breadth)
    {
        return strategy == FindDeepStrategy.Breadth
            ? FindDeepChildBreadth(aParent, aName)
            : FindDeepChildDepth(aParent, aName);
    }
    
    /// <summary>
    /// Find a child of this transform with the given name even if its not an immediate child. This method will perform a deep search using a breadth-first search
    /// </summary>
    /// <param name="aParent"></param>
    /// <param name="aName"></param>
    /// <returns></returns>
    private static Transform FindDeepChildBreadth(this Transform aParent, string aName)
    {
        Queue<Transform> queue = new Queue<Transform>();
        queue.Enqueue(aParent);
        while (queue.Count > 0)
        {
            var c = queue.Dequeue();
            if (c.name == aName)
                return c;
            foreach(Transform t in c)
                queue.Enqueue(t);
        }
        return null;
    }  
    
    /// <summary>
    /// Find a child of this transform with the given name even if its not an immediate child. This method will perform a deep search using a depth-first search
    /// </summary>
    /// <param name="aParent"></param>
    /// <param name="aName"></param>
    /// <returns></returns>
    private static Transform FindDeepChildDepth(this Transform aParent, string aName)
    {
        foreach(Transform child in aParent)
        {
            if(child.name == aName )
                return child;
            var result = child.FindDeepChildDepth(aName);
            if (result != null)
                return result;
        }
        return null;
    }
    
    public enum FindDeepStrategy
    {
        Breadth, Depth        
    }
    
    public static string GetPath(this Transform current) {
        if (current.parent == null)
            return "/" + current.name;
        return current.parent.GetPath() + "/" + current.name;
    }
}
