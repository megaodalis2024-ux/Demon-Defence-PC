using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public class CCGrid3D : CCGridBase
{
	protected CCPoint[] m_pTexCoordinates;

	protected ccVertex3F[] m_pVertices;

	protected ccVertex3F[] m_pOriginalVertices;

	protected short[] m_pIndices;

	public ccVertex3F vertex(ccGridSize pos)
	{
		int num = pos.x * (m_sGridSize.y + 1) + pos.y;
		ccVertex3F[] pVertices = m_pVertices;
		ccVertex3F ccVertex3F2 = new ccVertex3F();
		ccVertex3F2.x = pVertices[num].x;
		ccVertex3F2.y = pVertices[num].y;
		ccVertex3F2.z = pVertices[num].z;
		return ccVertex3F2;
	}

	public ccVertex3F originalVertex(ccGridSize pos)
	{
		int num = pos.x * (m_sGridSize.y + 1) + pos.y;
		ccVertex3F[] pOriginalVertices = m_pOriginalVertices;
		ccVertex3F ccVertex3F2 = new ccVertex3F();
		ccVertex3F2.x = pOriginalVertices[num].x;
		ccVertex3F2.y = pOriginalVertices[num].y;
		ccVertex3F2.z = pOriginalVertices[num].z;
		return ccVertex3F2;
	}

	public ccVertex3F originalVertex(int px, int py)
	{
		int num = px * (m_sGridSize.y + 1) + py;
		ccVertex3F[] pOriginalVertices = m_pOriginalVertices;
		ccVertex3F ccVertex3F2 = new ccVertex3F();
		ccVertex3F2.x = pOriginalVertices[num].x;
		ccVertex3F2.y = pOriginalVertices[num].y;
		ccVertex3F2.z = pOriginalVertices[num].z;
		return ccVertex3F2;
	}

	public void setVertex(ccGridSize pos, ccVertex3F vertex)
	{
		int num = pos.x * (m_sGridSize.y + 1) + pos.y;
		ccVertex3F[] pVertices = m_pVertices;
		pVertices[num].x = vertex.x;
		pVertices[num].y = vertex.y;
		pVertices[num].z = vertex.z;
	}

	public void setVertex(int px, int py, ccVertex3F vertex)
	{
		int num = px * (m_sGridSize.y + 1) + py;
		ccVertex3F[] pVertices = m_pVertices;
		pVertices[num].x = vertex.x;
		pVertices[num].y = vertex.y;
		pVertices[num].z = vertex.z;
	}

	public override void blit()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		_ = m_sGridSize.x;
		_ = m_sGridSize.y;
		CCApplication cCApplication = CCApplication.sharedApplication();
		CCDirector.sharedDirector().getWinSize();
		cCApplication.basicEffect.Texture = m_pTexture.getTexture2D();
		cCApplication.basicEffect.TextureEnabled = true;
		((DrawableGameComponent)cCApplication).GraphicsDevice.BlendState = BlendState.AlphaBlend;
		cCApplication.basicEffect.VertexColorEnabled = true;
		List<VertexPositionColorTexture> list = new List<VertexPositionColorTexture>();
		for (int i = 0; i < (m_sGridSize.x + 1) * (m_sGridSize.y + 1); i++)
		{
			list.Add(new VertexPositionColorTexture
			{
				Position = new Vector3(m_pVertices[i].x, m_pVertices[i].y, m_pVertices[i].z),
				TextureCoordinate = new Vector2(m_pTexCoordinates[i].x, m_pTexCoordinates[i].y),
				Color = Color.White
			});
		}
		short[] pIndices = m_pIndices;
		foreach (EffectPass pass in ((Effect)cCApplication.basicEffect).CurrentTechnique.Passes)
		{
			pass.Apply();
			((DrawableGameComponent)cCApplication).GraphicsDevice.DrawUserIndexedPrimitives<VertexPositionColorTexture>((PrimitiveType)0, list.ToArray(), 0, list.Count, pIndices, 0, pIndices.Length / 3);
		}
	}

	public override void reuse()
	{
		if (m_nReuseGrid > 0)
		{
			Array.Copy(m_pVertices, m_pOriginalVertices, (m_sGridSize.x + 1) * (m_sGridSize.y + 1));
			m_nReuseGrid--;
		}
	}

	public override void calculateVertexPoints()
	{
		float num = m_pTexture.ContentSizeInPixels.width;
		float num2 = m_pTexture.ContentSizeInPixels.height;
		float height = m_pTexture.ContentSizeInPixels.height;
		m_pVertices = new ccVertex3F[(m_sGridSize.x + 1) * (m_sGridSize.y + 1)];
		m_pOriginalVertices = new ccVertex3F[(m_sGridSize.x + 1) * (m_sGridSize.y + 1)];
		m_pTexCoordinates = new CCPoint[(m_sGridSize.x + 1) * (m_sGridSize.y + 1)];
		m_pIndices = new short[m_sGridSize.x * m_sGridSize.y * 6];
		ccVertex3F[] pVertices = m_pVertices;
		CCPoint[] pTexCoordinates = m_pTexCoordinates;
		short[] pIndices = m_pIndices;
		for (int i = 0; i < m_sGridSize.x; i++)
		{
			for (int j = 0; j < m_sGridSize.y; j++)
			{
				int num3 = j * m_sGridSize.x + i;
				float num4 = (float)i * m_obStep.x;
				float num5 = num4 + m_obStep.x;
				float num6 = (float)j * m_obStep.y;
				float num7 = num6 + m_obStep.y;
				int num8 = i * (m_sGridSize.y + 1) + j;
				int num9 = (i + 1) * (m_sGridSize.y + 1) + j;
				int num10 = (i + 1) * (m_sGridSize.y + 1) + (j + 1);
				int num11 = i * (m_sGridSize.y + 1) + (j + 1);
				short[] array = new short[6]
				{
					(short)num8,
					(short)num11,
					(short)num9,
					(short)num9,
					(short)num11,
					(short)num10
				};
				Array.Copy(array, 0, pIndices, 6 * num3, array.Length);
				int[] array2 = new int[4] { num8, num9, num10, num11 };
				ccVertex3F ccVertex3F2 = new ccVertex3F(num4, num6, 0f);
				ccVertex3F ccVertex3F3 = new ccVertex3F(num5, num6, 0f);
				ccVertex3F ccVertex3F4 = new ccVertex3F(num5, num7, 0f);
				ccVertex3F ccVertex3F5 = new ccVertex3F(num4, num7, 0f);
				ccVertex3F[] array3 = new ccVertex3F[4] { ccVertex3F2, ccVertex3F3, ccVertex3F4, ccVertex3F5 };
				int[] array4 = new int[4] { num8, num9, num10, num11 };
				CCPoint[] array5 = new CCPoint[4]
				{
					new CCPoint(num4, num6),
					new CCPoint(num5, num6),
					new CCPoint(num5, num7),
					new CCPoint(num4, num7)
				};
				for (int k = 0; k < 4; k++)
				{
					pVertices[array2[k]] = new ccVertex3F();
					pVertices[array2[k]].x = array3[k].x;
					pVertices[array2[k]].y = array3[k].y;
					pVertices[array2[k]].z = array3[k].z;
					pTexCoordinates[array4[k]] = new CCPoint();
					pTexCoordinates[array4[k]].x = array5[k].x / num;
					if (m_bIsTextureFlipped)
					{
						pTexCoordinates[array4[k]].y = array5[k].y / num2;
					}
					else
					{
						pTexCoordinates[array4[k]].y = (height - array5[k].y) / num2;
					}
				}
			}
		}
		Array.Copy(m_pVertices, m_pOriginalVertices, (m_sGridSize.x + 1) * (m_sGridSize.y + 1));
	}

	public new static CCGrid3D gridWithSize(ccGridSize gridSize, CCTexture2D pTexture, bool bFlipped)
	{
		CCGrid3D cCGrid3D = new CCGrid3D();
		if (cCGrid3D.initWithSize(gridSize, pTexture, bFlipped))
		{
			return cCGrid3D;
		}
		return null;
	}

	public new static CCGrid3D gridWithSize(ccGridSize gridSize)
	{
		CCGrid3D cCGrid3D = new CCGrid3D();
		if (cCGrid3D.initWithSize(gridSize))
		{
			return cCGrid3D;
		}
		return null;
	}
}
