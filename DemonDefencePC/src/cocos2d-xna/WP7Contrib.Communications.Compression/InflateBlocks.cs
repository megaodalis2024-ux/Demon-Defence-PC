using System;

namespace WP7Contrib.Communications.Compression;

internal sealed class InflateBlocks
{
	private const int MANY = 1440;

	private const int TYPE = 0;

	private const int LENS = 1;

	private const int STORED = 2;

	private const int TABLE = 3;

	private const int BTREE = 4;

	private const int DTREE = 5;

	private const int CODES = 6;

	private const int DRY = 7;

	private const int DONE = 8;

	private const int BAD = 9;

	private static readonly int[] inflate_mask;

	internal static readonly int[] border;

	internal int[] bb = new int[1];

	internal int[] tb = new int[1];

	internal InflateCodes codes = new InflateCodes();

	internal InfTree inftree = new InfTree();

	internal int mode;

	internal int left;

	internal int table;

	internal int index;

	internal int[] blens;

	internal int last;

	internal ZlibCodec _codec;

	internal int bitk;

	internal int bitb;

	internal int[] hufts;

	internal byte[] window;

	internal int end;

	internal int read;

	internal int write;

	internal object checkfn;

	internal long check;

	static InflateBlocks()
	{
		inflate_mask = new int[17]
		{
			0, 1, 3, 7, 15, 31, 63, 127, 255, 511,
			1023, 2047, 4095, 8191, 16383, 32767, 65535
		};
		border = new int[19]
		{
			16, 17, 18, 0, 8, 7, 9, 6, 10, 5,
			11, 4, 12, 3, 13, 2, 14, 1, 15
		};
	}

	internal InflateBlocks(ZlibCodec codec, object checkfn, int w)
	{
		_codec = codec;
		hufts = new int[4320];
		window = new byte[w];
		end = w;
		this.checkfn = checkfn;
		mode = 0;
		Reset(null);
	}

	internal void Reset(long[] c)
	{
		if (c != null)
		{
			c[0] = check;
		}
		if (mode != 4)
		{
			_ = mode;
			_ = 5;
		}
		_ = mode;
		_ = 6;
		mode = 0;
		bitk = 0;
		bitb = 0;
		read = (write = 0);
		if (checkfn != null)
		{
			_codec._Adler32 = (check = Adler.Adler32(0L, null, 0, 0));
		}
	}

	internal int Process(int r)
	{
		int num = _codec.NextIn;
		int num2 = _codec.AvailableBytesIn;
		int num3 = bitb;
		int i = bitk;
		int num4 = write;
		int num5 = ((num4 < read) ? (read - num4 - 1) : (end - num4));
		while (true)
		{
			switch (mode)
			{
			case 0:
			{
				for (; i < 3; i += 8)
				{
					if (num2 != 0)
					{
						r = 0;
						num2--;
						num3 |= (_codec.InputBuffer[num++] & 0xFF) << i;
						continue;
					}
					bitb = num3;
					bitk = i;
					_codec.AvailableBytesIn = num2;
					_codec.TotalBytesIn += num - _codec.NextIn;
					_codec.NextIn = num;
					write = num4;
					return Flush(r);
				}
				int num10 = num3 & 7;
				last = num10 & 1;
				switch (SharedUtils.URShift(num10, 1))
				{
				case 0:
				{
					int number = SharedUtils.URShift(num3, 3);
					int num13 = i - 3;
					int num14 = num13 & 7;
					num3 = SharedUtils.URShift(number, num14);
					i = num13 - num14;
					mode = 1;
					break;
				}
				case 1:
				{
					int[] array = new int[1];
					int[] array2 = new int[1];
					int[][] array3 = new int[1][];
					int[][] array4 = new int[1][];
					InfTree.inflate_trees_fixed(array, array2, array3, array4, _codec);
					codes.Init(array[0], array2[0], array3[0], 0, array4[0], 0);
					num3 = SharedUtils.URShift(num3, 3);
					i -= 3;
					mode = 6;
					break;
				}
				case 2:
					num3 = SharedUtils.URShift(num3, 3);
					i -= 3;
					mode = 3;
					break;
				case 3:
				{
					int num11 = SharedUtils.URShift(num3, 3);
					int num12 = i - 3;
					mode = 9;
					_codec.Message = "invalid block type";
					r = -3;
					bitb = num11;
					bitk = num12;
					_codec.AvailableBytesIn = num2;
					_codec.TotalBytesIn += num - _codec.NextIn;
					_codec.NextIn = num;
					write = num4;
					return Flush(r);
				}
				}
				break;
			}
			case 1:
				for (; i < 32; i += 8)
				{
					if (num2 != 0)
					{
						r = 0;
						num2--;
						num3 |= (_codec.InputBuffer[num++] & 0xFF) << i;
						continue;
					}
					bitb = num3;
					bitk = i;
					_codec.AvailableBytesIn = num2;
					_codec.TotalBytesIn += num - _codec.NextIn;
					_codec.NextIn = num;
					write = num4;
					return Flush(r);
				}
				if ((SharedUtils.URShift(~num3, 16) & 0xFFFF) == (num3 & 0xFFFF))
				{
					left = num3 & 0xFFFF;
					num3 = (i = 0);
					mode = ((left != 0) ? 2 : ((last != 0) ? 7 : 0));
					break;
				}
				mode = 9;
				_codec.Message = "invalid stored block lengths";
				r = -3;
				bitb = num3;
				bitk = i;
				_codec.AvailableBytesIn = num2;
				_codec.TotalBytesIn += num - _codec.NextIn;
				_codec.NextIn = num;
				write = num4;
				return Flush(r);
			case 2:
				if (num2 != 0)
				{
					if (num5 == 0)
					{
						if (num4 == end && read != 0)
						{
							num4 = 0;
							num5 = ((num4 < read) ? (read - num4 - 1) : (end - num4));
						}
						if (num5 == 0)
						{
							write = num4;
							r = Flush(r);
							num4 = write;
							num5 = ((num4 < read) ? (read - num4 - 1) : (end - num4));
							if (num4 == end && read != 0)
							{
								num4 = 0;
								num5 = ((num4 < read) ? (read - num4 - 1) : (end - num4));
							}
							if (num5 == 0)
							{
								bitb = num3;
								bitk = i;
								_codec.AvailableBytesIn = num2;
								_codec.TotalBytesIn += num - _codec.NextIn;
								_codec.NextIn = num;
								write = num4;
								return Flush(r);
							}
						}
					}
					r = 0;
					int num9 = left;
					if (num9 > num2)
					{
						num9 = num2;
					}
					if (num9 > num5)
					{
						num9 = num5;
					}
					Array.Copy(_codec.InputBuffer, num, window, num4, num9);
					num += num9;
					num2 -= num9;
					num4 += num9;
					num5 -= num9;
					if ((left -= num9) == 0)
					{
						mode = ((last != 0) ? 7 : 0);
					}
					break;
				}
				bitb = num3;
				bitk = i;
				_codec.AvailableBytesIn = num2;
				_codec.TotalBytesIn += num - _codec.NextIn;
				_codec.NextIn = num;
				write = num4;
				return Flush(r);
			case 3:
			{
				for (; i < 14; i += 8)
				{
					if (num2 != 0)
					{
						r = 0;
						num2--;
						num3 |= (_codec.InputBuffer[num++] & 0xFF) << i;
						continue;
					}
					bitb = num3;
					bitk = i;
					_codec.AvailableBytesIn = num2;
					_codec.TotalBytesIn += num - _codec.NextIn;
					_codec.NextIn = num;
					write = num4;
					return Flush(r);
				}
				int num6 = (table = num3 & 0x3FFF);
				if ((num6 & 0x1F) <= 29 && ((num6 >> 5) & 0x1F) <= 29)
				{
					int num7 = 258 + (num6 & 0x1F) + ((num6 >> 5) & 0x1F);
					if (blens == null || blens.Length < num7)
					{
						blens = new int[num7];
					}
					else
					{
						for (int j = 0; j < num7; j++)
						{
							blens[j] = 0;
						}
					}
					num3 = SharedUtils.URShift(num3, 14);
					i -= 14;
					index = 0;
					mode = 4;
					goto case 4;
				}
				mode = 9;
				_codec.Message = "too many length or distance symbols";
				r = -3;
				bitb = num3;
				bitk = i;
				_codec.AvailableBytesIn = num2;
				_codec.TotalBytesIn += num - _codec.NextIn;
				_codec.NextIn = num;
				write = num4;
				return Flush(r);
			}
			case 4:
			{
				while (index < 4 + SharedUtils.URShift(table, 10))
				{
					for (; i < 3; i += 8)
					{
						if (num2 != 0)
						{
							r = 0;
							num2--;
							num3 |= (_codec.InputBuffer[num++] & 0xFF) << i;
							continue;
						}
						bitb = num3;
						bitk = i;
						_codec.AvailableBytesIn = num2;
						_codec.TotalBytesIn += num - _codec.NextIn;
						_codec.NextIn = num;
						write = num4;
						return Flush(r);
					}
					blens[border[index++]] = num3 & 7;
					num3 = SharedUtils.URShift(num3, 3);
					i -= 3;
				}
				while (index < 19)
				{
					blens[border[index++]] = 0;
				}
				bb[0] = 7;
				int num8 = inftree.inflate_trees_bits(blens, bb, tb, hufts, _codec);
				if (num8 == 0)
				{
					index = 0;
					mode = 5;
					goto case 5;
				}
				r = num8;
				if (r == -3)
				{
					blens = null;
					mode = 9;
				}
				bitb = num3;
				bitk = i;
				_codec.AvailableBytesIn = num2;
				_codec.TotalBytesIn += num - _codec.NextIn;
				_codec.NextIn = num;
				write = num4;
				return Flush(r);
			}
			case 5:
			{
				while (true)
				{
					int num15 = table;
					if (index >= 258 + (num15 & 0x1F) + ((num15 >> 5) & 0x1F))
					{
						break;
					}
					int num16;
					for (num16 = bb[0]; i < num16; i += 8)
					{
						if (num2 != 0)
						{
							r = 0;
							num2--;
							num3 |= (_codec.InputBuffer[num++] & 0xFF) << i;
							continue;
						}
						bitb = num3;
						bitk = i;
						_codec.AvailableBytesIn = num2;
						_codec.TotalBytesIn += num - _codec.NextIn;
						_codec.NextIn = num;
						write = num4;
						return Flush(r);
					}
					_ = tb[0];
					_ = -1;
					int num17 = hufts[(tb[0] + (num3 & inflate_mask[num16])) * 3 + 1];
					int num18 = hufts[(tb[0] + (num3 & inflate_mask[num17])) * 3 + 2];
					if (num18 < 16)
					{
						num3 = SharedUtils.URShift(num3, num17);
						i -= num17;
						blens[index++] = num18;
						continue;
					}
					int num19 = ((num18 == 18) ? 7 : (num18 - 14));
					int num20 = ((num18 == 18) ? 11 : 3);
					for (; i < num17 + num19; i += 8)
					{
						if (num2 != 0)
						{
							r = 0;
							num2--;
							num3 |= (_codec.InputBuffer[num++] & 0xFF) << i;
							continue;
						}
						bitb = num3;
						bitk = i;
						_codec.AvailableBytesIn = num2;
						_codec.TotalBytesIn += num - _codec.NextIn;
						_codec.NextIn = num;
						write = num4;
						return Flush(r);
					}
					int num21 = SharedUtils.URShift(num3, num17);
					int num22 = i - num17;
					int num23 = num20 + (num21 & inflate_mask[num19]);
					num3 = SharedUtils.URShift(num21, num19);
					i = num22 - num19;
					int num24 = index;
					int num25 = table;
					if (num24 + num23 <= 258 + (num25 & 0x1F) + ((num25 >> 5) & 0x1F) && (num18 != 16 || num24 >= 1))
					{
						int num26 = ((num18 == 16) ? blens[num24 - 1] : 0);
						do
						{
							blens[num24++] = num26;
						}
						while (--num23 != 0);
						index = num24;
						continue;
					}
					blens = null;
					mode = 9;
					_codec.Message = "invalid bit length repeat";
					r = -3;
					bitb = num3;
					bitk = i;
					_codec.AvailableBytesIn = num2;
					_codec.TotalBytesIn += num - _codec.NextIn;
					_codec.NextIn = num;
					write = num4;
					return Flush(r);
				}
				tb[0] = -1;
				int[] array5 = new int[1] { 9 };
				int[] array6 = new int[1] { 6 };
				int[] array7 = new int[1];
				int[] array8 = new int[1];
				int num27 = table;
				int num28 = inftree.inflate_trees_dynamic(257 + (num27 & 0x1F), 1 + ((num27 >> 5) & 0x1F), blens, array5, array6, array7, array8, hufts, _codec);
				int num29 = num28;
				if (num29 != -3)
				{
					if (num29 == 0)
					{
						codes.Init(array5[0], array6[0], hufts, array7[0], hufts, array8[0]);
						mode = 6;
						goto case 6;
					}
				}
				else
				{
					blens = null;
					mode = 9;
				}
				r = num28;
				bitb = num3;
				bitk = i;
				_codec.AvailableBytesIn = num2;
				_codec.TotalBytesIn += num - _codec.NextIn;
				_codec.NextIn = num;
				write = num4;
				return Flush(r);
			}
			case 6:
				bitb = num3;
				bitk = i;
				_codec.AvailableBytesIn = num2;
				_codec.TotalBytesIn += num - _codec.NextIn;
				_codec.NextIn = num;
				write = num4;
				if ((r = codes.Process(this, r)) == 1)
				{
					r = 0;
					num = _codec.NextIn;
					num2 = _codec.AvailableBytesIn;
					num3 = bitb;
					i = bitk;
					num4 = write;
					num5 = ((num4 < read) ? (read - num4 - 1) : (end - num4));
					if (last == 0)
					{
						mode = 0;
						break;
					}
					mode = 7;
					goto case 7;
				}
				return Flush(r);
			case 7:
				write = num4;
				r = Flush(r);
				num4 = write;
				if (read != write)
				{
					bitb = num3;
					bitk = i;
					_codec.AvailableBytesIn = num2;
					_codec.TotalBytesIn += num - _codec.NextIn;
					_codec.NextIn = num;
					write = num4;
					return Flush(r);
				}
				mode = 8;
				goto case 8;
			case 8:
				r = 1;
				bitb = num3;
				bitk = i;
				_codec.AvailableBytesIn = num2;
				_codec.TotalBytesIn += num - _codec.NextIn;
				_codec.NextIn = num;
				write = num4;
				return Flush(r);
			case 9:
				r = -3;
				bitb = num3;
				bitk = i;
				_codec.AvailableBytesIn = num2;
				_codec.TotalBytesIn += num - _codec.NextIn;
				_codec.NextIn = num;
				write = num4;
				return Flush(r);
			default:
				r = -2;
				bitb = num3;
				bitk = i;
				_codec.AvailableBytesIn = num2;
				_codec.TotalBytesIn += num - _codec.NextIn;
				_codec.NextIn = num;
				write = num4;
				return Flush(r);
			}
		}
	}

	internal void Free()
	{
		Reset(null);
		window = null;
		hufts = null;
	}

	internal void SetDictionary(byte[] d, int start, int n)
	{
		Array.Copy(d, start, window, 0, n);
		read = (write = n);
	}

	internal int SyncPoint()
	{
		if (mode != 1)
		{
			return 0;
		}
		return 1;
	}

	internal int Flush(int r)
	{
		int nextOut = _codec.NextOut;
		int num = read;
		int num2 = ((num <= write) ? write : end) - num;
		if (num2 > _codec.AvailableBytesOut)
		{
			num2 = _codec.AvailableBytesOut;
		}
		if (num2 != 0 && r == -5)
		{
			r = 0;
		}
		_codec.AvailableBytesOut -= num2;
		_codec.TotalBytesOut += num2;
		if (checkfn != null)
		{
			_codec._Adler32 = (check = Adler.Adler32(check, window, num, num2));
		}
		Array.Copy(window, num, _codec.OutputBuffer, nextOut, num2);
		int num3 = nextOut + num2;
		int num4 = num + num2;
		if (num4 == end)
		{
			int num5 = 0;
			if (write == end)
			{
				write = 0;
			}
			int num6 = write - num5;
			if (num6 > _codec.AvailableBytesOut)
			{
				num6 = _codec.AvailableBytesOut;
			}
			if (num6 != 0 && r == -5)
			{
				r = 0;
			}
			_codec.AvailableBytesOut -= num6;
			_codec.TotalBytesOut += num6;
			if (checkfn != null)
			{
				_codec._Adler32 = (check = Adler.Adler32(check, window, num5, num6));
			}
			Array.Copy(window, num5, _codec.OutputBuffer, num3, num6);
			num3 += num6;
			num4 = num5 + num6;
		}
		_codec.NextOut = num3;
		read = num4;
		return r;
	}
}
