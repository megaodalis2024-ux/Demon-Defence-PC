using System;
using Microsoft.Xna.Framework;

namespace cocos2d;

public class CCLayerGradient : CCLayerColor
{
	private ccColor3B m_endColor;

	private byte m_cStartOpacity;

	private byte m_cEndOpacity;

	private CCPoint m_AlongVector;

	private bool m_bCompressedInterpolation;

	public ccColor3B StartColor
	{
		get
		{
			return m_tColor;
		}
		set
		{
			base.Color = value;
		}
	}

	public ccColor3B EndColor
	{
		get
		{
			return m_endColor;
		}
		set
		{
			m_endColor = value;
			updateColor();
		}
	}

	public byte StartOpacity
	{
		get
		{
			return m_cStartOpacity;
		}
		set
		{
			m_cStartOpacity = value;
			updateColor();
		}
	}

	public byte EndOpacity
	{
		get
		{
			return m_cEndOpacity;
		}
		set
		{
			m_cEndOpacity = value;
			updateColor();
		}
	}

	public CCPoint Vector
	{
		get
		{
			return m_AlongVector;
		}
		set
		{
			m_AlongVector = value;
			updateColor();
		}
	}

	public bool IsCompressedInterpolation
	{
		get
		{
			return m_bCompressedInterpolation;
		}
		set
		{
			m_bCompressedInterpolation = value;
			updateColor();
		}
	}

	public static CCLayerGradient layerWithColor(ccColor4B start, ccColor4B end)
	{
		CCLayerGradient cCLayerGradient = new CCLayerGradient();
		if (cCLayerGradient.initWithColor(start, end))
		{
			return cCLayerGradient;
		}
		return null;
	}

	public static CCLayerGradient layerWithColor(ccColor4B start, ccColor4B end, CCPoint v)
	{
		CCLayerGradient cCLayerGradient = new CCLayerGradient();
		if (cCLayerGradient.initWithColor(start, end, v))
		{
			return cCLayerGradient;
		}
		return null;
	}

	public virtual bool initWithColor(ccColor4B start, ccColor4B end)
	{
		return initWithColor(start, end, new CCPoint(0f, -1f));
	}

	public virtual bool initWithColor(ccColor4B start, ccColor4B end, CCPoint v)
	{
		m_endColor = new ccColor3B();
		m_endColor.r = end.r;
		m_endColor.g = end.g;
		m_endColor.b = end.b;
		m_cEndOpacity = end.a;
		m_cStartOpacity = start.a;
		m_AlongVector = v;
		m_bCompressedInterpolation = true;
		return base.initWithColor(new ccColor4B(start.r, start.g, start.b, byte.MaxValue));
	}

	public new static CCLayerGradient node()
	{
		CCLayerGradient cCLayerGradient = new CCLayerGradient();
		if (cCLayerGradient.init())
		{
			return cCLayerGradient;
		}
		return null;
	}

	protected override void updateColor()
	{
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		base.updateColor();
		float num = CCPointExtension.ccpLength(m_AlongVector);
		if (num != 0f)
		{
			double num2 = Math.Sqrt(2.0);
			CCPoint cCPoint = new CCPoint(m_AlongVector.x / num, m_AlongVector.y / num);
			if (m_bCompressedInterpolation)
			{
				float num3 = 1f / (Math.Abs(cCPoint.x) + Math.Abs(cCPoint.y));
				cCPoint = CCPointExtension.ccpMult(cCPoint, num3 * (float)num2);
			}
			float num4 = (float)(int)m_cOpacity / 255f;
			ccColor4B ccColor4B2 = new ccColor4B();
			ccColor4B2.r = m_tColor.r;
			ccColor4B2.g = m_tColor.g;
			ccColor4B2.b = m_tColor.b;
			ccColor4B2.a = (byte)((float)(int)m_cStartOpacity * num4);
			ccColor4B ccColor4B3 = ccColor4B2;
			ccColor4B ccColor4B4 = new ccColor4B();
			ccColor4B4.r = m_endColor.r;
			ccColor4B4.g = m_endColor.g;
			ccColor4B4.b = m_endColor.b;
			ccColor4B4.a = (byte)((float)(int)m_cEndOpacity * num4);
			ccColor4B ccColor4B5 = ccColor4B4;
			m_pSquareColors[0].r = (byte)((double)(int)ccColor4B5.r + (double)(ccColor4B3.r - ccColor4B5.r) * ((num2 + (double)cCPoint.x + (double)cCPoint.y) / (2.0 * num2)));
			m_pSquareColors[0].g = (byte)((double)(int)ccColor4B5.g + (double)(ccColor4B3.g - ccColor4B5.g) * ((num2 + (double)cCPoint.x + (double)cCPoint.y) / (2.0 * num2)));
			m_pSquareColors[0].b = (byte)((double)(int)ccColor4B5.b + (double)(ccColor4B3.b - ccColor4B5.b) * ((num2 + (double)cCPoint.x + (double)cCPoint.y) / (2.0 * num2)));
			m_pSquareColors[0].a = (byte)((double)(int)ccColor4B5.a + (double)(ccColor4B3.a - ccColor4B5.a) * ((num2 + (double)cCPoint.x + (double)cCPoint.y) / (2.0 * num2)));
			m_pSquareColors[1].r = (byte)((double)(int)ccColor4B5.r + (double)(ccColor4B3.r - ccColor4B5.r) * ((num2 - (double)cCPoint.x + (double)cCPoint.y) / (2.0 * num2)));
			m_pSquareColors[1].g = (byte)((double)(int)ccColor4B5.g + (double)(ccColor4B3.g - ccColor4B5.g) * ((num2 - (double)cCPoint.x + (double)cCPoint.y) / (2.0 * num2)));
			m_pSquareColors[1].b = (byte)((double)(int)ccColor4B5.b + (double)(ccColor4B3.b - ccColor4B5.b) * ((num2 - (double)cCPoint.x + (double)cCPoint.y) / (2.0 * num2)));
			m_pSquareColors[1].a = (byte)((double)(int)ccColor4B5.a + (double)(ccColor4B3.a - ccColor4B5.a) * ((num2 - (double)cCPoint.x + (double)cCPoint.y) / (2.0 * num2)));
			m_pSquareColors[2].r = (byte)((double)(int)ccColor4B5.r + (double)(ccColor4B3.r - ccColor4B5.r) * ((num2 + (double)cCPoint.x - (double)cCPoint.y) / (2.0 * num2)));
			m_pSquareColors[2].g = (byte)((double)(int)ccColor4B5.g + (double)(ccColor4B3.g - ccColor4B5.g) * ((num2 + (double)cCPoint.x - (double)cCPoint.y) / (2.0 * num2)));
			m_pSquareColors[2].b = (byte)((double)(int)ccColor4B5.b + (double)(ccColor4B3.b - ccColor4B5.b) * ((num2 + (double)cCPoint.x - (double)cCPoint.y) / (2.0 * num2)));
			m_pSquareColors[2].a = (byte)((double)(int)ccColor4B5.a + (double)(ccColor4B3.a - ccColor4B5.a) * ((num2 + (double)cCPoint.x - (double)cCPoint.y) / (2.0 * num2)));
			m_pSquareColors[3].r = (byte)((double)(int)ccColor4B5.r + (double)(ccColor4B3.r - ccColor4B5.r) * ((num2 - (double)cCPoint.x - (double)cCPoint.y) / (2.0 * num2)));
			m_pSquareColors[3].g = (byte)((double)(int)ccColor4B5.g + (double)(ccColor4B3.g - ccColor4B5.g) * ((num2 - (double)cCPoint.x - (double)cCPoint.y) / (2.0 * num2)));
			m_pSquareColors[3].b = (byte)((double)(int)ccColor4B5.b + (double)(ccColor4B3.b - ccColor4B5.b) * ((num2 - (double)cCPoint.x - (double)cCPoint.y) / (2.0 * num2)));
			m_pSquareColors[3].a = (byte)((double)(int)ccColor4B5.a + (double)(ccColor4B3.a - ccColor4B5.a) * ((num2 - (double)cCPoint.x - (double)cCPoint.y) / (2.0 * num2)));
			vertices[0].Color = new Color((int)m_pSquareColors[0].r, (int)m_pSquareColors[0].g, (int)m_pSquareColors[0].b, (int)m_pSquareColors[0].a);
			vertices[1].Color = new Color((int)m_pSquareColors[1].r, (int)m_pSquareColors[1].g, (int)m_pSquareColors[1].b, (int)m_pSquareColors[1].a);
			vertices[2].Color = new Color((int)m_pSquareColors[2].r, (int)m_pSquareColors[2].g, (int)m_pSquareColors[2].b, (int)m_pSquareColors[2].a);
			vertices[3].Color = new Color((int)m_pSquareColors[3].r, (int)m_pSquareColors[3].g, (int)m_pSquareColors[3].b, (int)m_pSquareColors[3].a);
		}
	}
}
