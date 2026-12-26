using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public class CCTiledGrid3D : CCGridBase
{
	protected ccQuad2[] m_pTexCoordinates;

	protected ccQuad3[] m_pVertices;

	protected ccQuad3[] m_pOriginalVertices;

	protected short[] m_pIndices;

	public virtual ccQuad3 tile(ccGridSize pos)
	{
		return tile(pos.x, pos.y);
	}

	public virtual ccQuad3 tile(int x, int y)
	{
		int num = m_sGridSize.y * x + y;
		ccQuad3[] pVertices = m_pVertices;
		ccQuad3 ccQuad4 = new ccQuad3();
		ccQuad4.bl = new ccVertex3F(pVertices[num].bl.x, pVertices[num].bl.y, pVertices[num].bl.z);
		ccQuad4.br = new ccVertex3F(pVertices[num].br.x, pVertices[num].br.y, pVertices[num].br.z);
		ccQuad4.tl = new ccVertex3F(pVertices[num].tl.x, pVertices[num].tl.y, pVertices[num].tl.z);
		ccQuad4.tr = new ccVertex3F(pVertices[num].tr.x, pVertices[num].tr.y, pVertices[num].tr.z);
		return ccQuad4;
	}

	public virtual ccQuad3 originalTile(int x, int y)
	{
		int num = m_sGridSize.y * x + y;
		ccQuad3[] pOriginalVertices = m_pOriginalVertices;
		ccQuad3 ccQuad4 = new ccQuad3();
		ccQuad4.bl = new ccVertex3F(pOriginalVertices[num].bl.x, pOriginalVertices[num].bl.y, pOriginalVertices[num].bl.z);
		ccQuad4.br = new ccVertex3F(pOriginalVertices[num].br.x, pOriginalVertices[num].br.y, pOriginalVertices[num].br.z);
		ccQuad4.tl = new ccVertex3F(pOriginalVertices[num].tl.x, pOriginalVertices[num].tl.y, pOriginalVertices[num].tl.z);
		ccQuad4.tr = new ccVertex3F(pOriginalVertices[num].tr.x, pOriginalVertices[num].tr.y, pOriginalVertices[num].tr.z);
		return ccQuad4;
	}

	public virtual ccQuad3 originalTile(ccGridSize pos)
	{
		return originalTile(pos.x, pos.y);
	}

	public virtual void setTile(ccGridSize pos, ccQuad3 coords)
	{
		int num = m_sGridSize.y * pos.x + pos.y;
		ccQuad3[] pVertices = m_pVertices;
		pVertices[num] = coords;
	}

	public virtual void setTile(int x, int y, ccQuad3 coords)
	{
		int num = m_sGridSize.y * x + y;
		ccQuad3[] pVertices = m_pVertices;
		pVertices[num] = coords;
	}

	public override void blit()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		int num = m_sGridSize.x * m_sGridSize.y;
		CCApplication cCApplication = CCApplication.sharedApplication();
		CCDirector.sharedDirector().getWinSize();
		cCApplication.basicEffect.Texture = m_pTexture.getTexture2D();
		cCApplication.basicEffect.TextureEnabled = true;
		((DrawableGameComponent)cCApplication).GraphicsDevice.BlendState = BlendState.AlphaBlend;
		cCApplication.basicEffect.VertexColorEnabled = true;
		List<VertexPositionColorTexture> list = new List<VertexPositionColorTexture>();
		for (int i = 0; i < num; i++)
		{
			ccQuad3 ccQuad4 = m_pVertices[i];
			ccQuad2 ccQuad5 = m_pTexCoordinates[i];
			if (ccQuad4 != null)
			{
				list.Add(new VertexPositionColorTexture
				{
					Position = new Vector3(ccQuad4.bl.x, ccQuad4.bl.y, ccQuad4.bl.z),
					Color = Color.White,
					TextureCoordinate = new Vector2(ccQuad5.bl.x, ccQuad5.bl.y)
				});
				list.Add(new VertexPositionColorTexture
				{
					Position = new Vector3(ccQuad4.br.x, ccQuad4.br.y, ccQuad4.br.z),
					Color = Color.White,
					TextureCoordinate = new Vector2(ccQuad5.br.x, ccQuad5.br.y)
				});
				list.Add(new VertexPositionColorTexture
				{
					Position = new Vector3(ccQuad4.tl.x, ccQuad4.tl.y, ccQuad4.tl.z),
					Color = Color.White,
					TextureCoordinate = new Vector2(ccQuad5.tl.x, ccQuad5.tl.y)
				});
				list.Add(new VertexPositionColorTexture
				{
					Position = new Vector3(ccQuad4.tr.x, ccQuad4.tr.y, ccQuad4.tr.z),
					Color = Color.White,
					TextureCoordinate = new Vector2(ccQuad5.tr.x, ccQuad5.tr.y)
				});
			}
		}
		foreach (EffectPass pass in ((Effect)cCApplication.basicEffect).CurrentTechnique.Passes)
		{
			pass.Apply();
			((DrawableGameComponent)cCApplication).GraphicsDevice.DrawUserIndexedPrimitives<VertexPositionColorTexture>((PrimitiveType)0, list.ToArray(), 0, list.Count, m_pIndices, 0, m_pIndices.Length / 3);
		}
	}

	public override void reuse()
	{
		if (m_nReuseGrid > 0)
		{
			int length = m_sGridSize.x * m_sGridSize.y;
			Array.Copy(m_pVertices, m_pOriginalVertices, length);
			m_pOriginalVertices = m_pVertices;
			m_nReuseGrid--;
		}
	}

	public override void calculateVertexPoints()
	{
		float width = m_pTexture.ContentSizeInPixels.width;
		float height = m_pTexture.ContentSizeInPixels.height;
		float height2 = m_pTexture.ContentSizeInPixels.height;
		int num = m_sGridSize.x * m_sGridSize.y;
		m_pVertices = new ccQuad3[num];
		m_pOriginalVertices = new ccQuad3[num];
		m_pTexCoordinates = new ccQuad2[num];
		m_pIndices = new short[num * 6];
		ccQuad3[] pVertices = m_pVertices;
		ccQuad2[] pTexCoordinates = m_pTexCoordinates;
		short[] pIndices = m_pIndices;
		int num2 = 0;
		for (int i = 0; i < m_sGridSize.x; i++)
		{
			for (int j = 0; j < m_sGridSize.y; j++)
			{
				float num3 = (float)i * m_obStep.x;
				float num4 = num3 + m_obStep.x;
				float num5 = (float)j * m_obStep.y;
				float num6 = num5 + m_obStep.y;
				pVertices[num2] = new ccQuad3();
				pVertices[num2].bl = new ccVertex3F(num3, num5, 0f);
				pVertices[num2].br = new ccVertex3F(num4, num5, 0f);
				pVertices[num2].tl = new ccVertex3F(num3, num6, 0f);
				pVertices[num2].tr = new ccVertex3F(num4, num6, 0f);
				float num7 = num5;
				float num8 = num6;
				if (!m_bIsTextureFlipped)
				{
					num7 = height2 - num5;
					num8 = height2 - num6;
				}
				pTexCoordinates[num2] = new ccQuad2();
				pTexCoordinates[num2].bl = new ccVertex2F(num3 / width, num7 / height);
				pTexCoordinates[num2].br = new ccVertex2F(num4 / width, num7 / height);
				pTexCoordinates[num2].tl = new ccVertex2F(num3 / width, num8 / height);
				pTexCoordinates[num2].tr = new ccVertex2F(num4 / width, num8 / height);
				num2++;
			}
		}
		for (int i = 0; i < num; i++)
		{
			pIndices[i * 6] = (short)(i * 4);
			pIndices[i * 6 + 1] = (short)(i * 4 + 2);
			pIndices[i * 6 + 2] = (short)(i * 4 + 1);
			pIndices[i * 6 + 3] = (short)(i * 4 + 1);
			pIndices[i * 6 + 4] = (short)(i * 4 + 2);
			pIndices[i * 6 + 5] = (short)(i * 4 + 3);
		}
		Array.Copy(m_pVertices, m_pOriginalVertices, num);
	}

	public new static CCTiledGrid3D gridWithSize(ccGridSize gridSize, CCTexture2D pTexture, bool bFlipped)
	{
		CCTiledGrid3D cCTiledGrid3D = new CCTiledGrid3D();
		if (cCTiledGrid3D.initWithSize(gridSize, pTexture, bFlipped))
		{
			return cCTiledGrid3D;
		}
		return null;
	}

	public new static CCTiledGrid3D gridWithSize(ccGridSize gridSize)
	{
		CCTiledGrid3D cCTiledGrid3D = new CCTiledGrid3D();
		if (cCTiledGrid3D.initWithSize(gridSize))
		{
			return cCTiledGrid3D;
		}
		return null;
	}
}
