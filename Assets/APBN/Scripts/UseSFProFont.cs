// ----------------------------------------------------------------------------
// UseSFProFont.cs
// Marker component. When present on a GameObject (or any of its parents),
// PixelFontProvider applies the SF Pro font instead of the pixel font to
// all TMP_Text components beneath it. Use this for buttons / labels where
// readability matters more than the SNES pixel feel (e.g. the inline
// "Lanjut" button inside the dialog box).
// ----------------------------------------------------------------------------

using UnityEngine;

namespace APBN
{
    [DisallowMultipleComponent]
    public class UseSFProFont : MonoBehaviour { }
}
