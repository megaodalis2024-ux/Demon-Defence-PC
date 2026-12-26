namespace DemonDefence;

internal class BaseSite
{
	private float x;

	private float y;

	private float width;

	private float height;

	public BaseSite(float x, float y, float w, float h)
	{
		this.x = x;
		this.y = y;
		width = w;
		height = h;
	}

	public bool checkIsInSite(float x, float y)
	{
		if (x >= this.x && x < this.x + width && y > this.y && y <= this.y + height)
		{
			return true;
		}
		return false;
	}
}
