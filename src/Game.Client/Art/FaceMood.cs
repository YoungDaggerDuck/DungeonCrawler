// How somebody of the tavern looks in their portrait (decision 0145; FacePictures.cs), in the order tools/mockups/export_faces.py draws them.

namespace Game.Art;

public enum FaceMood
{
    /// <summary>As they are; speaking, their mouth open; their eyes shut for a moment.</summary>
    Plain, Says, Shut,

    /// <summary>Glad; laughing out loud; startled.</summary>
    Glad, Laughs, Startled,
}
