using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class ContentLoader : MonoBehaviour
{
    public string jsonFileName = "content.json"; // placed in StreamingAssets
    public static ContentLoader Instance { get; private set; }

    public Dictionary<string, ContentItem> contents = new Dictionary<string, ContentItem>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
        DontDestroyOnLoad(gameObject);
        LoadFromStreamingAssets();
    }

    public void LoadFromStreamingAssets()
    {
        string path = Path.Combine(Application.streamingAssetsPath, jsonFileName);
        if (!File.Exists(path))
        {
            Debug.LogWarning($"ContentLoader: JSON file not found at {path}");
            return;
        }

        string json = File.ReadAllText(path);
        // JsonUtility requires a wrapper class for arrays -> ContentList
        try
        {
            ContentList list = JsonUtility.FromJson<ContentList>(json);
            contents.Clear();
            if (list != null && list.items != null)
            {
                foreach (var it in list.items)
                {
                    if (!string.IsNullOrEmpty(it.id)) contents[it.id] = it;
                }
                Debug.Log($"ContentLoader: loaded {list.items.Length} items.");
            }
            else
            {
                Debug.LogWarning("ContentLoader: content.json parsed but empty.");
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError("ContentLoader JSON parse error: " + ex.Message);
        }
    }

    public ContentItem Get(string id)
    {
        if (contents.TryGetValue(id, out var item)) return item;
        return null;
    }
}
