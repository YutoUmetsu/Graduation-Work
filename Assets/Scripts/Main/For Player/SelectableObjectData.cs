
using System;
using UnityEngine;

[Serializable]
public class ObjectImageData
{
    public ObjectImageType imageType;
    public Texture2D image;
}

public class SelectableObjectData : MonoBehaviour
{
    [Header("UI•\¦İ’è")]
    public string objectName;

    [Header("‰æ‘œİ’è")]
    [SerializeField]
    private ObjectImageData[] images;

    // enum‚©‚ç‰æ‘œ‚ğæ“¾
    public Texture2D GetImage(ObjectImageType type)
    {
        foreach (var data in images)
        {
            if (data.imageType == type)
            {
                return data.image;
            }
        }

        return null;
    }
}