using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public class CCTextureAtlas : CCObject
{
	protected short[] m_pIndices;

	private int[] m_pBuffersVBO;

	private bool m_bDirty;

	private int m_uTotalQuads;

	protected int m_uCapacity;

	protected CCTexture2D m_pTexture;

	protected ccV3F_C4B_T2F_Quad[] m_pQuads;

	public int TotalQuads => m_uTotalQuads;

	public int Capacity
	{
		get
		{
			return m_uCapacity;
		}
		set
		{
			m_uCapacity = value;
		}
	}

	public CCTexture2D Texture
	{
		get
		{
			return m_pTexture;
		}
		set
		{
			m_pTexture = value;
		}
	}

	public ccV3F_C4B_T2F_Quad[] Quads
	{
		get
		{
			return m_pQuads;
		}
		set
		{
			m_pQuads = value;
		}
	}

	public string description()
	{
		return $"<CCTextureAtlas | totalQuads = {m_uTotalQuads}>";
	}

	public static CCTextureAtlas textureAtlasWithFile(string file, int capacity)
	{
		CCTextureAtlas cCTextureAtlas = new CCTextureAtlas();
		if (cCTextureAtlas.initWithFile(file, capacity))
		{
			return cCTextureAtlas;
		}
		return null;
	}

	public bool initWithFile(string file, int capacity)
	{
		CCTexture2D cCTexture2D = CCTextureCache.sharedTextureCache().addImage(file);
		if (cCTexture2D != null)
		{
			return initWithTexture(cCTexture2D, capacity);
		}
		return false;
	}

	public static CCTextureAtlas textureAtlasWithTexture(CCTexture2D texture, int capacity)
	{
		CCTextureAtlas cCTextureAtlas = new CCTextureAtlas();
		if (cCTextureAtlas.initWithTexture(texture, capacity))
		{
			return cCTextureAtlas;
		}
		return null;
	}

	public bool initWithTexture(CCTexture2D texture, int capacity)
	{
		m_uCapacity = capacity;
		m_uTotalQuads = 0;
		m_pTexture = texture;
		m_pQuads = new ccV3F_C4B_T2F_Quad[m_uCapacity];
		m_pIndices = new short[m_uCapacity * 6];
		m_bDirty = true;
		initIndices();
		return true;
	}

	private void initIndices()
	{
		for (int i = 0; i < m_uCapacity; i++)
		{
			m_pIndices[i * 6] = (short)(i * 4);
			m_pIndices[i * 6 + 1] = (short)(i * 4 + 1);
			m_pIndices[i * 6 + 2] = (short)(i * 4 + 2);
			m_pIndices[i * 6 + 3] = (short)(i * 4 + 3);
			m_pIndices[i * 6 + 4] = (short)(i * 4 + 2);
			m_pIndices[i * 6 + 5] = (short)(i * 4 + 1);
		}
	}

	public void updateQuad(ccV3F_C4B_T2F_Quad quad, int index)
	{
		m_uTotalQuads = Math.Max(index + 1, m_uTotalQuads);
		m_pQuads[index] = quad;
		m_bDirty = true;
	}

	public void insertQuad(ccV3F_C4B_T2F_Quad quad, int index)
	{
		m_uTotalQuads++;
		int num = m_uTotalQuads - 1 - index;
		if (num > 0)
		{
			Array.Copy(m_pQuads, index, m_pQuads, index + 1, num);
		}
		m_pQuads[index] = quad;
		m_bDirty = true;
	}

	public void insertQuadFromIndex(int oldIndex, int newIndex)
	{
		if (oldIndex != newIndex)
		{
			int length = ((oldIndex - newIndex > 0) ? (oldIndex - newIndex) : (newIndex - oldIndex));
			ccV3F_C4B_T2F_Quad ccV3F_C4B_T2F_Quad2 = m_pQuads[oldIndex];
			if (oldIndex > newIndex)
			{
				Array.Copy(m_pQuads, newIndex, m_pQuads, newIndex + 1, length);
				m_pQuads[newIndex] = ccV3F_C4B_T2F_Quad2;
			}
			else
			{
				Array.Copy(m_pQuads, newIndex + 1, m_pQuads, newIndex, length);
				m_pQuads[newIndex] = ccV3F_C4B_T2F_Quad2;
			}
			m_bDirty = true;
		}
	}

	public void removeQuadAtIndex(int index)
	{
		ccV3F_C4B_T2F_Quad[] array = new ccV3F_C4B_T2F_Quad[m_uCapacity];
		Array.Copy(m_pQuads, array, index);
		Array.Copy(m_pQuads, index + 1, array, index, m_uTotalQuads - index - 1);
		m_pQuads = array;
		m_uTotalQuads--;
	}

	public void removeAllQuads()
	{
		m_pQuads = null;
		m_uTotalQuads = 0;
	}

	public bool resizeCapacity(int newCapacity)
	{
		if (newCapacity == m_uCapacity)
		{
			return true;
		}
		m_uTotalQuads = Math.Min(m_uTotalQuads, newCapacity);
		m_uCapacity = newCapacity;
		ccV3F_C4B_T2F_Quad[] array = new ccV3F_C4B_T2F_Quad[newCapacity];
		Array.Copy(m_pQuads, array, m_pQuads.Length);
		m_pQuads = array;
		m_pIndices = new short[m_uCapacity * 6];
		initIndices();
		m_bDirty = true;
		return true;
	}

	public void drawQuads()
	{
		drawNumberOfQuads(m_uTotalQuads, 0);
	}

	public void drawNumberOfQuads(int n)
	{
		drawNumberOfQuads(n, 0);
	}

	public void drawNumberOfQuads(int n, int start)
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		if (n == start || m_pQuads == null || m_pQuads.Length < 1)
		{
			return;
		}
		CCApplication cCApplication = CCApplication.sharedApplication();
		cCApplication.basicEffect.Texture = Texture.getTexture2D();
		cCApplication.basicEffect.TextureEnabled = true;
		((DrawableGameComponent)cCApplication).GraphicsDevice.BlendState = BlendState.AlphaBlend;
		cCApplication.basicEffect.VertexColorEnabled = true;
		// PC: buffers reutilizados (antes: una List, un short[] y dos arrays nuevos por llamada). Mismos datos.
		if (s_atlasVerts.Length < n * 4) s_atlasVerts = new VertexPositionColorTexture[n * 4];
		if (s_atlasIdx.Length < n * 6) s_atlasIdx = new short[n * 6];
		short[] array = s_atlasIdx;
		Array.Clear(array, 0, n * 6);
		int vertexCount = 0;
		for (int i = start; i < start + n; i++)
		{
			ccV3F_C4B_T2F_Quad ccV3F_C4B_T2F_Quad2 = m_pQuads[i];
			if (ccV3F_C4B_T2F_Quad2 != null)
			{
				VertexPositionColorTexture[] qv = ccV3F_C4B_T2F_Quad2.getVertices(ccDirectorProjection.kCCDirectorProjection3D);
				s_atlasVerts[vertexCount++] = qv[0];
				s_atlasVerts[vertexCount++] = qv[1];
				s_atlasVerts[vertexCount++] = qv[2];
				s_atlasVerts[vertexCount++] = qv[3];
				array[i * 6] = (short)(i * 4);
				array[i * 6 + 1] = (short)(i * 4 + 1);
				array[i * 6 + 2] = (short)(i * 4 + 2);
				array[i * 6 + 3] = (short)(i * 4 + 2);
				array[i * 6 + 4] = (short)(i * 4 + 1);
				array[i * 6 + 5] = (short)(i * 4 + 3);
			}
		}
		foreach (EffectPass pass in ((Effect)cCApplication.basicEffect).CurrentTechnique.Passes)
		{
			pass.Apply();
			((DrawableGameComponent)cCApplication).GraphicsDevice.DrawUserIndexedPrimitives<VertexPositionColorTexture>((PrimitiveType)0, s_atlasVerts, 0, vertexCount, array, 0, vertexCount / 2);
		}
	}

	private static VertexPositionColorTexture[] s_atlasVerts = new VertexPositionColorTexture[256];

	private static short[] s_atlasIdx = new short[384];
}
