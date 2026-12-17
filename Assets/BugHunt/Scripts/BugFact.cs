using UnityEngine;

[System.Serializable]
public class BugFact
{
    public string title;
    [TextArea(3, 6)] public string body;
    public string section;   
    public Vector2 spot;     
    public Color colour = Color.cyan;
}
