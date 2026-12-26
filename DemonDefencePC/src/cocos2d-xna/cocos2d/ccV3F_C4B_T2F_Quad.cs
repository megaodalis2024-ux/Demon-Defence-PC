using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace cocos2d;

public class ccV3F_C4B_T2F_Quad
{
	public ccV3F_C4B_T2F tl;

	public ccV3F_C4B_T2F bl;

	public ccV3F_C4B_T2F tr;

	public ccV3F_C4B_T2F br;

	public ccV3F_C4B_T2F_Quad()
	{
		tl = new ccV3F_C4B_T2F();
		bl = new ccV3F_C4B_T2F();
		tr = new ccV3F_C4B_T2F();
		br = new ccV3F_C4B_T2F();
	}

	public VertexPositionColorTexture[] getVertices(ccDirectorProjection projection)
	{
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		// PC: el array se reutiliza (antes se creaba uno nuevo por sprite y por frame).
		VertexPositionColorTexture[] array = m_vertexCache;
		if (projection == ccDirectorProjection.kCCDirectorProjection2D)
		{
			ref VertexPositionColorTexture reference = ref array[0];
			reference = new VertexPositionColorTexture(new Vector3(bl.vertices.x, bl.vertices.y, bl.vertices.z), new Color((int)tl.colors.r, (int)tl.colors.g, (int)tl.colors.b, (int)tl.colors.a), new Vector2(bl.texCoords.u, bl.texCoords.v));
			ref VertexPositionColorTexture reference2 = ref array[1];
			reference2 = new VertexPositionColorTexture(new Vector3(br.vertices.x, br.vertices.y, br.vertices.z), new Color((int)tr.colors.r, (int)tr.colors.g, (int)tr.colors.b, (int)tr.colors.a), new Vector2(br.texCoords.u, br.texCoords.v));
			ref VertexPositionColorTexture reference3 = ref array[2];
			reference3 = new VertexPositionColorTexture(new Vector3(tl.vertices.x, tl.vertices.y, tl.vertices.z), new Color((int)bl.colors.r, (int)bl.colors.g, (int)bl.colors.b, (int)bl.colors.a), new Vector2(tl.texCoords.u, tl.texCoords.v));
			ref VertexPositionColorTexture reference4 = ref array[3];
			reference4 = new VertexPositionColorTexture(new Vector3(tr.vertices.x, tr.vertices.y, tr.vertices.z), new Color((int)br.colors.r, (int)br.colors.g, (int)br.colors.b, (int)br.colors.a), new Vector2(tr.texCoords.u, tr.texCoords.v));
		}
		else
		{
			ref VertexPositionColorTexture reference5 = ref array[0];
			reference5 = new VertexPositionColorTexture(new Vector3(tl.vertices.x, tl.vertices.y, tl.vertices.z), new Color((int)tl.colors.r, (int)tl.colors.g, (int)tl.colors.b, (int)tl.colors.a), new Vector2(tl.texCoords.u, tl.texCoords.v));
			ref VertexPositionColorTexture reference6 = ref array[1];
			reference6 = new VertexPositionColorTexture(new Vector3(tr.vertices.x, tr.vertices.y, tr.vertices.z), new Color((int)tr.colors.r, (int)tr.colors.g, (int)tr.colors.b, (int)tr.colors.a), new Vector2(tr.texCoords.u, tr.texCoords.v));
			ref VertexPositionColorTexture reference7 = ref array[2];
			reference7 = new VertexPositionColorTexture(new Vector3(bl.vertices.x, bl.vertices.y, bl.vertices.z), new Color((int)bl.colors.r, (int)bl.colors.g, (int)bl.colors.b, (int)bl.colors.a), new Vector2(bl.texCoords.u, bl.texCoords.v));
			ref VertexPositionColorTexture reference8 = ref array[3];
			reference8 = new VertexPositionColorTexture(new Vector3(br.vertices.x, br.vertices.y, br.vertices.z), new Color((int)br.colors.r, (int)br.colors.g, (int)br.colors.b, (int)br.colors.a), new Vector2(br.texCoords.u, br.texCoords.v));
		}
		return array;
	}

	private readonly VertexPositionColorTexture[] m_vertexCache = new VertexPositionColorTexture[4];

	private static readonly short[] s_indexes = new short[6] { 0, 1, 2, 2, 1, 3 };

	public short[] getIndexes(ccDirectorProjection projection)
	{
		return s_indexes;
	}
}
