using System;
using UnityEngine;

[Serializable]
public class ContentItem
{
    public string id;
    public string title;
    public string subtitle;
    public string image;      // URL or path in StreamingAssets
    public string description;
    public string audio;      // URL or path in StreamingAssets
    public string type;       // "gallery", "video", "text"
}

[Serializable]
public class ContentList
{
    public ContentItem[] items;
}
