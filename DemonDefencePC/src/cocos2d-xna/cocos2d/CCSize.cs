namespace cocos2d;

public class CCSize
{
	public float width;

	public float height;

	public CCSize(CCSize copy)
	{
		width = copy.width;
		height = copy.height;
	}

	public CCSize()
	{
		width = 0f;
		height = 0f;
	}

	public CCSize(float width, float height)
	{
		this.width = width;
		this.height = height;
	}

	public static bool CCSizeEqualToSize(CCSize size1, CCSize size2)
	{
		if (size1 == null || size2 == null)
		{
			return false;
		}
		if (size1.width == size2.width)
		{
			return size1.height == size2.height;
		}
		return false;
	}
}
