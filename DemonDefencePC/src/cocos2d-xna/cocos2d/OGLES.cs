using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public class OGLES
{
	public const int GL_NEVER = 512;

	public const int GL_ZERO = 0;

	public const int GL_ONE = 1;

	public const int GL_SRC_COLOR = 768;

	public const int GL_ONE_MINUS_SRC_COLOR = 769;

	public const int GL_SRC_ALPHA = 770;

	public const int GL_ONE_MINUS_SRC_ALPHA = 771;

	public const int GL_DST_ALPHA = 772;

	public const int GL_ONE_MINUS_DST_ALPHA = 773;

	public const int GL_DST_COLOR = 774;

	public const int GL_ONE_MINUS_DST_COLOR = 775;

	public const int GL_SRC_ALPHA_SATURATE = 776;

	public static readonly int GL_LESS = 513;

	public static readonly int GL_EQUAL = 514;

	public static readonly int GL_LEQUAL = 515;

	public static readonly int GL_GREATER = 516;

	public static readonly int GL_NOTEQUAL = 517;

	public static readonly int GL_GEQUAL = 518;

	public static readonly int GL_ALWAYS = 519;

	public static Blend GetXNABlend(int glBlend)
	{
		return glBlend switch
		{
			0 => (Blend)1, 
			1 => (Blend)0, 
			768 => (Blend)2, 
			769 => (Blend)3, 
			770 => (Blend)4, 
			771 => (Blend)5, 
			772 => (Blend)8, 
			773 => (Blend)9, 
			774 => (Blend)6, 
			775 => (Blend)7, 
			776 => (Blend)12, 
			_ => (Blend)0, 
		};
	}
}
