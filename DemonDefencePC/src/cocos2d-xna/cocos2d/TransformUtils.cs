using Microsoft.Xna.Framework;

namespace cocos2d;

public class TransformUtils
{
	public static Matrix CGAffineToMatrix(float[] m)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		return new Matrix
		{
			M11 = m[0],
			M21 = m[4],
			M31 = m[8],
			M41 = m[12],
			M12 = m[1],
			M22 = m[5],
			M32 = m[9],
			M42 = m[13],
			M13 = m[2],
			M23 = m[6],
			M33 = m[10],
			M43 = m[14],
			M14 = m[3],
			M24 = m[7],
			M34 = m[11],
			M44 = m[15]
		};
	}

	public static Matrix CGAffineToMatrix(CCAffineTransform t)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		// PC: mismos valores que CGAffineToGL + CGAffineToMatrix, sin crear un float[16] por llamada.
		return new Matrix(t.a, t.b, 0f, 0f, t.c, t.d, 0f, 0f, 0f, 0f, 1f, 0f, t.tx, t.ty, 0f, 1f);
	}

	public static void CGAffineToGL(CCAffineTransform t, ref float[] m)
	{
		m[2] = (m[3] = (m[6] = (m[7] = (m[8] = (m[9] = (m[11] = (m[14] = 0f)))))));
		m[10] = (m[15] = 1f);
		m[0] = t.a;
		m[4] = t.c;
		m[12] = t.tx;
		m[1] = t.b;
		m[5] = t.d;
		m[13] = t.ty;
	}

	public static void GLToCGAffine(float[] m, CCAffineTransform t)
	{
		t.a = m[0];
		t.c = m[4];
		t.tx = m[12];
		t.b = m[1];
		t.d = m[5];
		t.ty = m[13];
	}
}
