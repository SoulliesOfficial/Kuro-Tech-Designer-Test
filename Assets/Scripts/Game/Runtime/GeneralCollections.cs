using UnityEngine;

public enum ColorType { None, Red, Blue, Green }

public static class GeneralCollections
{
    public static Color ToColor(this ColorType colorType)
    {
        switch (colorType)
        {
            case ColorType.None:
                return Color.gray;
            case ColorType.Red:
                return Color.red;
            case ColorType.Blue:
                return Color.blue;
            case ColorType.Green:
                return Color.green;
            default:
                return Color.white;
        }
    }
}