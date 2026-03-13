using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;
using SLSUtilities.General;

[CreateAssetMenu(fileName = "LevelEditorCollection", menuName = "Sokoban/Level Editor Collection")]
public class LevelEditorCollection : CollectionBase<LevelEditorCollection>
{
    [TitleGroup("Icons")]
    [LabelText("Player")]
    [PreviewField(40, ObjectFieldAlignment.Center)] 
    public Texture2D iconPlayer;

    [TitleGroup("Icons")]
    [LabelText("Box")]
    [PreviewField(40, ObjectFieldAlignment.Center)]
    public Texture2D iconBox;

    [TitleGroup("Icons")]
    [LabelText("Dye Pool")]
    [PreviewField(40, ObjectFieldAlignment.Center)]
    public Texture2D iconDyePool;

    [TitleGroup("Icons")]
    [LabelText("End Point")]
    [PreviewField(40, ObjectFieldAlignment.Center)]
    public Texture2D iconEndPoint;

    [TitleGroup("Icons")]
    [LabelText("Teleport Pad")]
    [PreviewField(40, ObjectFieldAlignment.Center)]
    public Texture2D iconTeleport;

}
