namespace cocos2d;

public class CCGridBase : CCObject
{
	protected CCTexture2D m_pTexture;

	protected CCGrabber m_pGrabber;

	protected bool m_bActive;

	protected int m_nReuseGrid;

	protected ccGridSize m_sGridSize;

	protected CCPoint m_obStep;

	protected bool m_bIsTextureFlipped;

	public bool Active
	{
		get
		{
			return m_bActive;
		}
		set
		{
			m_bActive = value;
		}
	}

	public int ReuseGrid
	{
		get
		{
			return m_nReuseGrid;
		}
		set
		{
			m_nReuseGrid = value;
		}
	}

	public ccGridSize GridSize
	{
		get
		{
			return m_sGridSize;
		}
		set
		{
			m_sGridSize = value;
		}
	}

	public CCPoint Step
	{
		get
		{
			return m_obStep;
		}
		set
		{
			m_obStep = value;
		}
	}

	public bool TextureFlipped
	{
		get
		{
			return m_bIsTextureFlipped;
		}
		set
		{
			m_bIsTextureFlipped = value;
		}
	}

	public static CCGridBase gridWithSize(ccGridSize gridSize, CCTexture2D texture, bool flipped)
	{
		CCGridBase cCGridBase = new CCGridBase();
		if (cCGridBase.initWithSize(gridSize, texture, flipped))
		{
			return cCGridBase;
		}
		return null;
	}

	public static CCGridBase gridWithSize(ccGridSize gridSize)
	{
		CCGridBase cCGridBase = new CCGridBase();
		if (cCGridBase.initWithSize(gridSize))
		{
			return cCGridBase;
		}
		return null;
	}

	public bool initWithSize(ccGridSize gridSize, CCTexture2D pTexture, bool bFlipped)
	{
		bool result = true;
		m_bActive = false;
		m_nReuseGrid = 0;
		m_sGridSize = gridSize;
		m_pTexture = pTexture;
		m_bIsTextureFlipped = bFlipped;
		CCSize contentSizeInPixels = m_pTexture.ContentSizeInPixels;
		m_obStep = new CCPoint();
		m_obStep.x = contentSizeInPixels.width / (float)m_sGridSize.x;
		m_obStep.y = contentSizeInPixels.height / (float)m_sGridSize.y;
		m_pGrabber = new CCGrabber();
		if (m_pGrabber != null)
		{
			m_pGrabber.grab(ref m_pTexture);
		}
		else
		{
			result = false;
		}
		calculateVertexPoints();
		return result;
	}

	public bool initWithSize(ccGridSize gridSize)
	{
		CCDirector cCDirector = CCDirector.sharedDirector();
		CCSize winSizeInPixels = cCDirector.winSizeInPixels;
		ulong num = ccNextPOT((uint)winSizeInPixels.width);
		ulong num2 = ccNextPOT((uint)winSizeInPixels.height);
		CCTexture2DPixelFormat pixelFormat = CCTexture2DPixelFormat.kCCTexture2DPixelFormat_RGBA8888;
		CCTexture2D cCTexture2D = new CCTexture2D();
		cCTexture2D.initWithData(null, pixelFormat, (uint)num, (uint)num2, winSizeInPixels);
		if (cCTexture2D == null)
		{
			CCLog.Log("cocos2d: CCGrid: error creating texture");
			return false;
		}
		initWithSize(gridSize, cCTexture2D, bFlipped: false);
		return true;
	}

	public ulong ccNextPOT(ulong x)
	{
		x--;
		x |= x >> 1;
		x |= x >> 2;
		x |= x >> 4;
		x |= x >> 8;
		x |= x >> 16;
		return x + 1;
	}

	public void beforeDraw()
	{
		m_pGrabber.beforeRender(ref m_pTexture);
	}

	public void afterDraw(CCNode pTarget)
	{
		m_pGrabber.afterRender(ref m_pTexture);
		blit();
	}

	public virtual void blit()
	{
	}

	public virtual void reuse()
	{
	}

	public virtual void calculateVertexPoints()
	{
	}

	public void set2DProjection()
	{
		_ = CCDirector.sharedDirector().winSizeInPixels;
	}

	public void set3DProjection()
	{
		_ = CCDirector.sharedDirector().displaySizeInPixels;
	}

	protected void applyLandscape()
	{
		CCDirector cCDirector = CCDirector.sharedDirector();
		CCSize displaySizeInPixels = cCDirector.displaySizeInPixels;
		_ = displaySizeInPixels.width / 2f;
		_ = displaySizeInPixels.height / 2f;
	}
}
