namespace WP7Contrib.Communications.Compression;

internal sealed class Adler
{
	private static int BASE;

	private static int NMAX;

	static Adler()
	{
		BASE = 65521;
		NMAX = 5552;
	}

	internal static long Adler32(long adler, byte[] buf, int index, int len)
	{
		if (buf == null)
		{
			return 1L;
		}
		long num = adler & 0xFFFF;
		long num2 = (adler >> 16) & 0xFFFF;
		while (len > 0)
		{
			int num3 = ((len < NMAX) ? len : NMAX);
			len -= num3;
			while (num3 >= 16)
			{
				long num4 = num + (buf[index++] & 0xFF);
				long num5 = num2 + num4;
				long num6 = num4 + (buf[index++] & 0xFF);
				long num7 = num5 + num6;
				long num8 = num6 + (buf[index++] & 0xFF);
				long num9 = num7 + num8;
				long num10 = num8 + (buf[index++] & 0xFF);
				long num11 = num9 + num10;
				long num12 = num10 + (buf[index++] & 0xFF);
				long num13 = num11 + num12;
				long num14 = num12 + (buf[index++] & 0xFF);
				long num15 = num13 + num14;
				long num16 = num14 + (buf[index++] & 0xFF);
				long num17 = num15 + num16;
				long num18 = num16 + (buf[index++] & 0xFF);
				long num19 = num17 + num18;
				long num20 = num18 + (buf[index++] & 0xFF);
				long num21 = num19 + num20;
				long num22 = num20 + (buf[index++] & 0xFF);
				long num23 = num21 + num22;
				long num24 = num22 + (buf[index++] & 0xFF);
				long num25 = num23 + num24;
				long num26 = num24 + (buf[index++] & 0xFF);
				long num27 = num25 + num26;
				long num28 = num26 + (buf[index++] & 0xFF);
				long num29 = num27 + num28;
				long num30 = num28 + (buf[index++] & 0xFF);
				long num31 = num29 + num30;
				long num32 = num30 + (buf[index++] & 0xFF);
				long num33 = num31 + num32;
				num = num32 + (buf[index++] & 0xFF);
				num2 = num33 + num;
				num3 -= 16;
			}
			if (num3 != 0)
			{
				do
				{
					num += buf[index++] & 0xFF;
					num2 += num;
				}
				while (--num3 != 0);
			}
			num %= BASE;
			num2 %= BASE;
		}
		return (num2 << 16) | num;
	}
}
