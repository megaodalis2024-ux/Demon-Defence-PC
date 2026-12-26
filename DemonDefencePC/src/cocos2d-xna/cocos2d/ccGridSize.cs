namespace cocos2d;

public class ccGridSize
{
	public int x;

	public int y;

	public ccGridSize()
	{
		x = 0;
		y = 0;
	}

	public ccGridSize(int inx, int iny)
	{
		x = inx;
		y = iny;
	}

	public void set(int inx, int iny)
	{
		x = inx;
		y = iny;
	}
}
