using System;

namespace WP7Contrib.Communications.Compression;

internal sealed class InflateCodes
{
	private const int START = 0;

	private const int LEN = 1;

	private const int LENEXT = 2;

	private const int DIST = 3;

	private const int DISTEXT = 4;

	private const int COPY = 5;

	private const int LIT = 6;

	private const int WASH = 7;

	private const int END = 8;

	private const int BADCODE = 9;

	private static readonly int[] inflate_mask;

	internal int tree_index;

	internal int mode;

	internal int len;

	internal int[] tree;

	internal int need;

	internal int lit;

	internal int get_Renamed;

	internal int dist;

	internal byte lbits;

	internal byte dbits;

	internal int[] ltree;

	internal int ltree_index;

	internal int[] dtree;

	internal int dtree_index;

	static InflateCodes()
	{
		inflate_mask = new int[17]
		{
			0, 1, 3, 7, 15, 31, 63, 127, 255, 511,
			1023, 2047, 4095, 8191, 16383, 32767, 65535
		};
	}

	internal InflateCodes()
	{
	}

	internal void Init(int bl, int bd, int[] tl, int tl_index, int[] td, int td_index)
	{
		mode = 0;
		lbits = (byte)bl;
		dbits = (byte)bd;
		ltree = tl;
		ltree_index = tl_index;
		dtree = td;
		dtree_index = td_index;
		tree = null;
	}

	internal int Process(InflateBlocks blocks, int r)
	{
		ZlibCodec codec = blocks._codec;
		int num = codec.NextIn;
		int num2 = codec.AvailableBytesIn;
		int num3 = blocks.bitb;
		int i = blocks.bitk;
		int num4 = blocks.write;
		int num5 = ((num4 < blocks.read) ? (blocks.read - num4 - 1) : (blocks.end - num4));
		while (true)
		{
			switch (mode)
			{
			case 0:
				if (num5 >= 258 && num2 >= 10)
				{
					blocks.bitb = num3;
					blocks.bitk = i;
					codec.AvailableBytesIn = num2;
					codec.TotalBytesIn += num - codec.NextIn;
					codec.NextIn = num;
					blocks.write = num4;
					r = InflateFast(lbits, dbits, ltree, ltree_index, dtree, dtree_index, blocks, codec);
					num = codec.NextIn;
					num2 = codec.AvailableBytesIn;
					num3 = blocks.bitb;
					i = blocks.bitk;
					num4 = blocks.write;
					num5 = ((num4 < blocks.read) ? (blocks.read - num4 - 1) : (blocks.end - num4));
					if (r != 0)
					{
						mode = ((r == 1) ? 7 : 9);
						break;
					}
				}
				need = lbits;
				tree = ltree;
				tree_index = ltree_index;
				mode = 1;
				goto case 1;
			case 1:
			{
				int num10;
				for (num10 = need; i < num10; i += 8)
				{
					if (num2 != 0)
					{
						r = 0;
						num2--;
						num3 |= (codec.InputBuffer[num++] & 0xFF) << i;
						continue;
					}
					blocks.bitb = num3;
					blocks.bitk = i;
					codec.AvailableBytesIn = num2;
					codec.TotalBytesIn += num - codec.NextIn;
					codec.NextIn = num;
					blocks.write = num4;
					return blocks.Flush(r);
				}
				int num11 = (tree_index + (num3 & inflate_mask[num10])) * 3;
				num3 = SharedUtils.URShift(num3, tree[num11 + 1]);
				i -= tree[num11 + 1];
				int num12 = tree[num11];
				if (num12 == 0)
				{
					lit = tree[num11 + 2];
					mode = 6;
					break;
				}
				if ((num12 & 0x10) != 0)
				{
					get_Renamed = num12 & 0xF;
					len = tree[num11 + 2];
					mode = 2;
					break;
				}
				if ((num12 & 0x40) == 0)
				{
					need = num12;
					tree_index = num11 / 3 + tree[num11 + 2];
					break;
				}
				if ((num12 & 0x20) != 0)
				{
					mode = 7;
					break;
				}
				mode = 9;
				codec.Message = "invalid literal/length code";
				r = -3;
				blocks.bitb = num3;
				blocks.bitk = i;
				codec.AvailableBytesIn = num2;
				codec.TotalBytesIn += num - codec.NextIn;
				codec.NextIn = num;
				blocks.write = num4;
				return blocks.Flush(r);
			}
			case 2:
			{
				int num6;
				for (num6 = get_Renamed; i < num6; i += 8)
				{
					if (num2 != 0)
					{
						r = 0;
						num2--;
						num3 |= (codec.InputBuffer[num++] & 0xFF) << i;
						continue;
					}
					blocks.bitb = num3;
					blocks.bitk = i;
					codec.AvailableBytesIn = num2;
					codec.TotalBytesIn += num - codec.NextIn;
					codec.NextIn = num;
					blocks.write = num4;
					return blocks.Flush(r);
				}
				len += num3 & inflate_mask[num6];
				num3 >>= num6;
				i -= num6;
				need = dbits;
				tree = dtree;
				tree_index = dtree_index;
				mode = 3;
				goto case 3;
			}
			case 3:
			{
				int num7;
				for (num7 = need; i < num7; i += 8)
				{
					if (num2 != 0)
					{
						r = 0;
						num2--;
						num3 |= (codec.InputBuffer[num++] & 0xFF) << i;
						continue;
					}
					blocks.bitb = num3;
					blocks.bitk = i;
					codec.AvailableBytesIn = num2;
					codec.TotalBytesIn += num - codec.NextIn;
					codec.NextIn = num;
					blocks.write = num4;
					return blocks.Flush(r);
				}
				int num8 = (tree_index + (num3 & inflate_mask[num7])) * 3;
				num3 >>= tree[num8 + 1];
				i -= tree[num8 + 1];
				int num9 = tree[num8];
				if ((num9 & 0x10) != 0)
				{
					get_Renamed = num9 & 0xF;
					dist = tree[num8 + 2];
					mode = 4;
					break;
				}
				if ((num9 & 0x40) == 0)
				{
					need = num9;
					tree_index = num8 / 3 + tree[num8 + 2];
					break;
				}
				mode = 9;
				codec.Message = "invalid distance code";
				r = -3;
				blocks.bitb = num3;
				blocks.bitk = i;
				codec.AvailableBytesIn = num2;
				codec.TotalBytesIn += num - codec.NextIn;
				codec.NextIn = num;
				blocks.write = num4;
				return blocks.Flush(r);
			}
			case 4:
			{
				int num13;
				for (num13 = get_Renamed; i < num13; i += 8)
				{
					if (num2 != 0)
					{
						r = 0;
						num2--;
						num3 |= (codec.InputBuffer[num++] & 0xFF) << i;
						continue;
					}
					blocks.bitb = num3;
					blocks.bitk = i;
					codec.AvailableBytesIn = num2;
					codec.TotalBytesIn += num - codec.NextIn;
					codec.NextIn = num;
					blocks.write = num4;
					return blocks.Flush(r);
				}
				dist += num3 & inflate_mask[num13];
				num3 >>= num13;
				i -= num13;
				mode = 5;
				goto case 5;
			}
			case 5:
			{
				int j;
				for (j = num4 - dist; j < 0; j += blocks.end)
				{
				}
				while (len != 0)
				{
					if (num5 == 0)
					{
						if (num4 == blocks.end && blocks.read != 0)
						{
							num4 = 0;
							num5 = ((num4 < blocks.read) ? (blocks.read - num4 - 1) : (blocks.end - num4));
						}
						if (num5 == 0)
						{
							blocks.write = num4;
							r = blocks.Flush(r);
							num4 = blocks.write;
							num5 = ((num4 < blocks.read) ? (blocks.read - num4 - 1) : (blocks.end - num4));
							if (num4 == blocks.end && blocks.read != 0)
							{
								num4 = 0;
								num5 = ((num4 < blocks.read) ? (blocks.read - num4 - 1) : (blocks.end - num4));
							}
							if (num5 == 0)
							{
								blocks.bitb = num3;
								blocks.bitk = i;
								codec.AvailableBytesIn = num2;
								codec.TotalBytesIn += num - codec.NextIn;
								codec.NextIn = num;
								blocks.write = num4;
								return blocks.Flush(r);
							}
						}
					}
					blocks.window[num4++] = blocks.window[j++];
					num5--;
					if (j == blocks.end)
					{
						j = 0;
					}
					len--;
				}
				mode = 0;
				break;
			}
			case 6:
				if (num5 == 0)
				{
					if (num4 == blocks.end && blocks.read != 0)
					{
						num4 = 0;
						num5 = ((num4 < blocks.read) ? (blocks.read - num4 - 1) : (blocks.end - num4));
					}
					if (num5 == 0)
					{
						blocks.write = num4;
						r = blocks.Flush(r);
						num4 = blocks.write;
						num5 = ((num4 < blocks.read) ? (blocks.read - num4 - 1) : (blocks.end - num4));
						if (num4 == blocks.end && blocks.read != 0)
						{
							num4 = 0;
							num5 = ((num4 < blocks.read) ? (blocks.read - num4 - 1) : (blocks.end - num4));
						}
						if (num5 == 0)
						{
							blocks.bitb = num3;
							blocks.bitk = i;
							codec.AvailableBytesIn = num2;
							codec.TotalBytesIn += num - codec.NextIn;
							codec.NextIn = num;
							blocks.write = num4;
							return blocks.Flush(r);
						}
					}
				}
				r = 0;
				blocks.window[num4++] = (byte)lit;
				num5--;
				mode = 0;
				break;
			case 7:
				if (i > 7)
				{
					i -= 8;
					num2++;
					num--;
				}
				blocks.write = num4;
				r = blocks.Flush(r);
				num4 = blocks.write;
				if (num4 >= blocks.read)
				{
					_ = blocks.end;
				}
				else
				{
					_ = blocks.read;
				}
				if (blocks.read != blocks.write)
				{
					blocks.bitb = num3;
					blocks.bitk = i;
					codec.AvailableBytesIn = num2;
					codec.TotalBytesIn += num - codec.NextIn;
					codec.NextIn = num;
					blocks.write = num4;
					return blocks.Flush(r);
				}
				mode = 8;
				goto case 8;
			case 8:
				r = 1;
				blocks.bitb = num3;
				blocks.bitk = i;
				codec.AvailableBytesIn = num2;
				codec.TotalBytesIn += num - codec.NextIn;
				codec.NextIn = num;
				blocks.write = num4;
				return blocks.Flush(r);
			case 9:
				r = -3;
				blocks.bitb = num3;
				blocks.bitk = i;
				codec.AvailableBytesIn = num2;
				codec.TotalBytesIn += num - codec.NextIn;
				codec.NextIn = num;
				blocks.write = num4;
				return blocks.Flush(r);
			default:
				r = -2;
				blocks.bitb = num3;
				blocks.bitk = i;
				codec.AvailableBytesIn = num2;
				codec.TotalBytesIn += num - codec.NextIn;
				codec.NextIn = num;
				blocks.write = num4;
				return blocks.Flush(r);
			}
		}
	}

	internal int InflateFast(int bl, int bd, int[] tl, int tl_index, int[] td, int td_index, InflateBlocks s, ZlibCodec z)
	{
		int nextIn = z.NextIn;
		int num = z.AvailableBytesIn;
		int num2 = s.bitb;
		int num3 = s.bitk;
		int num4 = s.write;
		int num5 = ((num4 < s.read) ? (s.read - num4 - 1) : (s.end - num4));
		int num6 = inflate_mask[bl];
		int num7 = inflate_mask[bd];
		while (true)
		{
			if (num3 < 20)
			{
				num--;
				num2 |= (z.InputBuffer[nextIn++] & 0xFF) << num3;
				num3 += 8;
				continue;
			}
			int num8 = num2 & num6;
			int num9 = (tl_index + num8) * 3;
			int num10;
			if ((num10 = tl[num9]) == 0)
			{
				num2 >>= tl[num9 + 1];
				num3 -= tl[num9 + 1];
				s.window[num4++] = (byte)tl[num9 + 2];
				num5--;
			}
			else
			{
				while (true)
				{
					num2 >>= tl[num9 + 1];
					num3 -= tl[num9 + 1];
					if ((num10 & 0x10) == 0)
					{
						if ((num10 & 0x40) == 0)
						{
							num8 = num8 + tl[num9 + 2] + (num2 & inflate_mask[num10]);
							num9 = (tl_index + num8) * 3;
							if ((num10 = tl[num9]) != 0)
							{
								continue;
							}
							num2 >>= tl[num9 + 1];
							num3 -= tl[num9 + 1];
							s.window[num4++] = (byte)tl[num9 + 2];
							num5--;
							break;
						}
						if ((num10 & 0x20) != 0)
						{
							int num11 = z.AvailableBytesIn - num;
							int num12 = ((num3 >> 3 < num11) ? (num3 >> 3) : num11);
							int availableBytesIn = num + num12;
							int num13 = nextIn - num12;
							int bitk = num3 - (num12 << 3);
							s.bitb = num2;
							s.bitk = bitk;
							z.AvailableBytesIn = availableBytesIn;
							z.TotalBytesIn += num13 - z.NextIn;
							z.NextIn = num13;
							s.write = num4;
							return 1;
						}
						z.Message = "invalid literal/length code";
						int num14 = z.AvailableBytesIn - num;
						int num15 = ((num3 >> 3 < num14) ? (num3 >> 3) : num14);
						int availableBytesIn2 = num + num15;
						int num16 = nextIn - num15;
						int bitk2 = num3 - (num15 << 3);
						s.bitb = num2;
						s.bitk = bitk2;
						z.AvailableBytesIn = availableBytesIn2;
						z.TotalBytesIn += num16 - z.NextIn;
						z.NextIn = num16;
						s.write = num4;
						return -3;
					}
					int num17 = num10 & 0xF;
					int num18 = tl[num9 + 2] + (num2 & inflate_mask[num17]);
					int num19 = num2 >> num17;
					int i;
					for (i = num3 - num17; i < 15; i += 8)
					{
						num--;
						num19 |= (z.InputBuffer[nextIn++] & 0xFF) << i;
					}
					int num20 = num19 & num7;
					int num21 = (td_index + num20) * 3;
					int num22 = td[num21];
					while (true)
					{
						num19 >>= td[num21 + 1];
						i -= td[num21 + 1];
						if ((num22 & 0x10) != 0)
						{
							break;
						}
						if ((num22 & 0x40) == 0)
						{
							num20 = num20 + td[num21 + 2] + (num19 & inflate_mask[num22]);
							num21 = (td_index + num20) * 3;
							num22 = td[num21];
							continue;
						}
						z.Message = "invalid distance code";
						int num23 = z.AvailableBytesIn - num;
						int num24 = ((i >> 3 < num23) ? (i >> 3) : num23);
						int availableBytesIn3 = num + num24;
						int num25 = nextIn - num24;
						int bitk3 = i - (num24 << 3);
						s.bitb = num19;
						s.bitk = bitk3;
						z.AvailableBytesIn = availableBytesIn3;
						z.TotalBytesIn += num25 - z.NextIn;
						z.NextIn = num25;
						s.write = num4;
						return -3;
					}
					int num26;
					for (num26 = num22 & 0xF; i < num26; i += 8)
					{
						num--;
						num19 |= (z.InputBuffer[nextIn++] & 0xFF) << i;
					}
					int num27 = td[num21 + 2] + (num19 & inflate_mask[num26]);
					num2 = num19 >> num26;
					num3 = i - num26;
					num5 -= num18;
					int num40;
					if (num4 >= num27)
					{
						int num28 = num4 - num27;
						if (num4 - num28 > 0 && 2 > num4 - num28)
						{
							byte[] window = s.window;
							int num29 = num4;
							int num30 = 1;
							int num31 = num29 + num30;
							byte[] window2 = s.window;
							int num32 = num28;
							int num33 = 1;
							int num34 = num32 + num33;
							int num35 = window2[num32];
							window[num29] = (byte)num35;
							byte[] window3 = s.window;
							int num36 = num31;
							int num37 = 1;
							num4 = num36 + num37;
							byte[] window4 = s.window;
							int num38 = num34;
							int num39 = 1;
							num40 = num38 + num39;
							int num41 = window4[num38];
							window3[num36] = (byte)num41;
							num18 -= 2;
						}
						else
						{
							Array.Copy(s.window, num28, s.window, num4, 2);
							num4 += 2;
							num40 = num28 + 2;
							num18 -= 2;
						}
					}
					else
					{
						num40 = num4 - num27;
						do
						{
							num40 += s.end;
						}
						while (num40 < 0);
						int num42 = s.end - num40;
						if (num18 > num42)
						{
							num18 -= num42;
							if (num4 - num40 > 0 && num42 > num4 - num40)
							{
								do
								{
									s.window[num4++] = s.window[num40++];
								}
								while (--num42 != 0);
							}
							else
							{
								Array.Copy(s.window, num40, s.window, num4, num42);
								num4 += num42;
							}
							num40 = 0;
						}
					}
					if (num4 - num40 > 0 && num18 > num4 - num40)
					{
						do
						{
							s.window[num4++] = s.window[num40++];
						}
						while (--num18 != 0);
					}
					else
					{
						Array.Copy(s.window, num40, s.window, num4, num18);
						num4 += num18;
					}
					break;
				}
			}
			if (num5 < 258 || num < 10)
			{
				break;
			}
		}
		int num43 = z.AvailableBytesIn - num;
		int num44 = ((num3 >> 3 < num43) ? (num3 >> 3) : num43);
		int availableBytesIn4 = num + num44;
		int num45 = nextIn - num44;
		int bitk4 = num3 - (num44 << 3);
		s.bitb = num2;
		s.bitk = bitk4;
		z.AvailableBytesIn = availableBytesIn4;
		z.TotalBytesIn += num45 - z.NextIn;
		z.NextIn = num45;
		s.write = num4;
		return 0;
	}
}
