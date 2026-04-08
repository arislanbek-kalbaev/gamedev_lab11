using System;
using UnityEngine;

/// <summary>
/// ScriptableObject that holds the content displayed in the Readme inspector window.
/// </summary>
public class Readme : ScriptableObject
{
    public Texture2D icon;
    public string    title;
    public Section[] sections;
    public bool      loadedLayout;

    [Serializable]
    public class Section
    {
        public string heading;
        public string body;
        public string linkLabel;
        public string linkUrl;
    }
}
