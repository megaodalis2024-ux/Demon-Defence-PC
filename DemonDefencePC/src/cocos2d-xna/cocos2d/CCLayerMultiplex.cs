using System.Collections.Generic;

namespace cocos2d;

public class CCLayerMultiplex : CCLayer
{
	protected uint m_nEnabledLayer;

	protected List<CCLayer> m_pLayers;

	public static CCLayerMultiplex layerWithLayers(params CCLayer[] layer)
	{
		CCLayerMultiplex cCLayerMultiplex = new CCLayerMultiplex();
		if (cCLayerMultiplex != null && cCLayerMultiplex.initWithLayers(layer))
		{
			return cCLayerMultiplex;
		}
		cCLayerMultiplex = null;
		return null;
	}

	public static CCLayerMultiplex layerWithLayer(CCLayer layer)
	{
		CCLayerMultiplex cCLayerMultiplex = new CCLayerMultiplex();
		cCLayerMultiplex.initWithLayer(layer);
		return cCLayerMultiplex;
	}

	public virtual void addLayer(CCLayer layer)
	{
		m_pLayers.Add(layer);
	}

	public virtual bool initWithLayer(CCLayer layer)
	{
		m_pLayers = new List<CCLayer>(1);
		m_pLayers.Add(layer);
		m_nEnabledLayer = 0u;
		addChild(layer);
		return true;
	}

	public virtual bool initWithLayers(params CCLayer[] layer)
	{
		m_pLayers = new List<CCLayer>(5);
		m_pLayers.AddRange(layer);
		m_nEnabledLayer = 0u;
		addChild(m_pLayers[(int)m_nEnabledLayer]);
		return true;
	}

	public virtual void switchTo(uint n)
	{
		if (n >= m_pLayers.Count)
		{
			CCLog.Log("Invalid index in MultiplexLayer switchTo message");
			return;
		}
		removeChild(m_pLayers[(int)m_nEnabledLayer], cleanup: false);
		m_nEnabledLayer = n;
		addChild(m_pLayers[(int)n]);
	}

	public virtual void switchToAndReleaseMe(uint n)
	{
		if (n >= m_pLayers.Count)
		{
			CCLog.Log("Invalid index in MultiplexLayer switchTo message");
			return;
		}
		removeChild(m_pLayers[(int)m_nEnabledLayer], cleanup: true);
		m_pLayers[(int)m_nEnabledLayer] = null;
		m_nEnabledLayer = n;
		addChild(m_pLayers[(int)n]);
	}
}
