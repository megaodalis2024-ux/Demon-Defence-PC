using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public class CCDrawingPrimitives
{
	public static void ccDrawPoint(CCPoint point)
	{
	}

	public static void ccDrawPoints(CCPoint points, int numberOfPoints)
	{
		throw new NotImplementedException();
	}

	public static void ccDrawLine(CCPoint origin, CCPoint destination, ccColor4F color)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		float contentScaleFactor = CCDirector.sharedDirector().ContentScaleFactor;
		VertexPositionColor[] array = new VertexPositionColor[2]
		{
			new VertexPositionColor(new Vector3(origin.x * contentScaleFactor, origin.y * contentScaleFactor, 0f), new Color(color.r, color.g, color.b, color.a)),
			new VertexPositionColor(new Vector3(destination.x * contentScaleFactor, destination.y * contentScaleFactor, 0f), new Color(color.r, color.g, color.b, color.a))
		};
		CCApplication cCApplication = CCApplication.sharedApplication();
		cCApplication.basicEffect.TextureEnabled = false;
		cCApplication.basicEffect.VertexColorEnabled = true;
		foreach (EffectPass pass in ((Effect)cCApplication.basicEffect).CurrentTechnique.Passes)
		{
			pass.Apply();
			((DrawableGameComponent)cCApplication).GraphicsDevice.DrawUserPrimitives<VertexPositionColor>((PrimitiveType)2, array, 0, 1);
		}
	}

	public static void ccDrawPoly(CCPoint[] vertices, int numOfVertices, bool closePolygon, ccColor4F color)
	{
		ccDrawPoly(vertices, numOfVertices, closePolygon, fill: false, color);
	}

	public static void ccDrawPoly(CCPoint[] vertices, int numOfVertices, bool closePolygon, bool fill, ccColor4F color)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		VertexPositionColor[] array = new VertexPositionColor[numOfVertices + 1];
		for (int i = 0; i < numOfVertices; i++)
		{
			array[i] = default;
			array[i].Position = new Vector3(vertices[i].x, vertices[i].y, 0f);
			array[i].Color = new Color(color.r, color.g, color.b, color.a);
		}
		CCApplication cCApplication = CCApplication.sharedApplication();
		GraphicsDevice graphicsDevice = ((DrawableGameComponent)cCApplication).GraphicsDevice;
		RasterizerState val = new RasterizerState();
		val.CullMode = (CullMode)0;
		graphicsDevice.RasterizerState = val;
		cCApplication.basicEffect.TextureEnabled = false;
		cCApplication.basicEffect.VertexColorEnabled = true;
		short[] array2 = new short[(numOfVertices - 2) * 3];
		if (fill)
		{
			for (int j = 0; j < numOfVertices - 2; j++)
			{
				array2[j * 3] = 0;
				array2[j * 3 + 1] = (short)(j + 2);
				array2[j * 3 + 2] = (short)(j + 1);
			}
			{
				foreach (EffectPass pass in ((Effect)cCApplication.basicEffect).CurrentTechnique.Passes)
				{
					pass.Apply();
					((DrawableGameComponent)cCApplication).GraphicsDevice.DrawUserIndexedPrimitives<VertexPositionColor>((PrimitiveType)1, array, 0, numOfVertices, array2, 0, numOfVertices - 2);
				}
				return;
			}
		}
		if (closePolygon)
		{
			ref VertexPositionColor reference = ref array[numOfVertices];
			reference = array[0];
			numOfVertices++;
		}
		foreach (EffectPass pass2 in ((Effect)cCApplication.basicEffect).CurrentTechnique.Passes)
		{
			pass2.Apply();
			((DrawableGameComponent)cCApplication).GraphicsDevice.DrawUserPrimitives<VertexPositionColor>((PrimitiveType)3, array, 0, numOfVertices - 1);
		}
	}

	public static void ccDrawCircle(CCPoint center, float radius, float angle, int segments, bool drawLineToCenter, ccColor4B color)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		int num = 1;
		if (drawLineToCenter)
		{
			num++;
		}
		CCApplication cCApplication = CCApplication.sharedApplication();
		float contentScaleFactor = CCDirector.sharedDirector().ContentScaleFactor;
		float num2 = (float)Math.PI * 2f / (float)segments;
		VertexPositionColor[] array = new VertexPositionColor[2 * (segments + 2)];
		for (int i = 0; i <= segments; i++)
		{
			float num3 = (float)i * num2;
			float num4 = radius * (float)Math.Cos(num3 + angle) + center.x;
			float num5 = radius * (float)Math.Sin(num3 + angle) + center.y;
			array[i] = default;
			array[i].Position = new Vector3(num4 * contentScaleFactor, num5 * contentScaleFactor, 0f);
			array[i].Color = new Color((int)color.r, (int)color.g, (int)color.b, (int)color.a);
		}
		cCApplication.basicEffect.TextureEnabled = false;
		cCApplication.basicEffect.VertexColorEnabled = true;
		foreach (EffectPass pass in ((Effect)cCApplication.basicEffect).CurrentTechnique.Passes)
		{
			pass.Apply();
			((DrawableGameComponent)cCApplication).GraphicsDevice.DrawUserPrimitives<VertexPositionColor>((PrimitiveType)3, array, 0, segments);
		}
	}

	public static void ccDrawQuadBezier(CCPoint origin, CCPoint control, CCPoint destination, int segments, ccColor4F color)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		VertexPositionColor[] array = new VertexPositionColor[segments + 1];
		float contentScaleFactor = CCDirector.sharedDirector().ContentScaleFactor;
		CCApplication cCApplication = CCApplication.sharedApplication();
		float num = 0f;
		for (int i = 0; i < segments; i++)
		{
			float num2 = (float)Math.Pow(1f - num, 2.0) * origin.x + 2f * (1f - num) * num * control.x + num * num * destination.x;
			float num3 = (float)Math.Pow(1f - num, 2.0) * origin.y + 2f * (1f - num) * num * control.y + num * num * destination.y;
			array[i] = default;
			array[i].Position = new Vector3(num2 * contentScaleFactor, num3 * contentScaleFactor, 0f);
			array[i].Color = new Color(color.r, color.g, color.b, color.a);
			num += 1f / (float)segments;
		}
		ref VertexPositionColor reference = ref array[segments];
		reference = new VertexPositionColor
		{
			Position = new Vector3(destination.x * contentScaleFactor, destination.y * contentScaleFactor, 0f),
			Color = new Color(color.r, color.g, color.b, color.a)
		};
		cCApplication.basicEffect.TextureEnabled = false;
		cCApplication.basicEffect.VertexColorEnabled = true;
		foreach (EffectPass pass in ((Effect)cCApplication.basicEffect).CurrentTechnique.Passes)
		{
			pass.Apply();
			((DrawableGameComponent)cCApplication).GraphicsDevice.DrawUserPrimitives<VertexPositionColor>((PrimitiveType)3, array, 0, segments);
		}
	}

	public static void ccDrawCubicBezier(CCPoint origin, CCPoint control1, CCPoint control2, CCPoint destination, int segments, ccColor4F color)
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		VertexPositionColor[] array = new VertexPositionColor[segments + 1];
		float contentScaleFactor = CCDirector.sharedDirector().ContentScaleFactor;
		CCApplication cCApplication = CCApplication.sharedApplication();
		float num = 0f;
		for (int i = 0; i < segments; i++)
		{
			float num2 = (float)Math.Pow(1f - num, 3.0) * origin.x + 3f * (float)Math.Pow(1f - num, 2.0) * num * control1.x + 3f * (1f - num) * num * num * control2.x + num * num * num * destination.x;
			float num3 = (float)Math.Pow(1f - num, 3.0) * origin.y + 3f * (float)Math.Pow(1f - num, 2.0) * num * control1.y + 3f * (1f - num) * num * num * control2.y + num * num * num * destination.y;
			array[i] = default;
			array[i].Position = new Vector3(num2 * contentScaleFactor, num3 * contentScaleFactor, 0f);
			array[i].Color = new Color(color.r, color.g, color.b, color.a);
			num += 1f / (float)segments;
		}
		ref VertexPositionColor reference = ref array[segments];
		reference = new VertexPositionColor
		{
			Color = new Color(color.r, color.g, color.b, color.a),
			Position = new Vector3(destination.x * contentScaleFactor, destination.y * contentScaleFactor, 0f)
		};
		cCApplication.basicEffect.TextureEnabled = false;
		cCApplication.basicEffect.VertexColorEnabled = true;
		foreach (EffectPass pass in ((Effect)cCApplication.basicEffect).CurrentTechnique.Passes)
		{
			pass.Apply();
			((DrawableGameComponent)cCApplication).GraphicsDevice.DrawUserPrimitives<VertexPositionColor>((PrimitiveType)3, array, 0, segments);
		}
	}
}
