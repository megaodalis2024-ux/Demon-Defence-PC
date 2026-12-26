using System;
using System.IO;
using System.Text;

namespace WP7Contrib.Communications.Compression;

internal class GZipStream : Stream
{
	internal static DateTime _unixEpoch;

	internal static Encoding iso8859dash1;

	public DateTime? LastModified;

	internal ZlibBaseStream _baseStream;

	private bool _disposed;

	private bool _firstReadDone;

	private string _FileName;

	private string _Comment;

	private int _Crc32;

	public string Comment
	{
		get
		{
			return _Comment;
		}
		set
		{
			if (_disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			_Comment = value;
		}
	}

	public string FileName
	{
		get
		{
			return _FileName;
		}
		set
		{
			if (_disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			_FileName = value;
			if (_FileName != null)
			{
				if (_FileName.IndexOf("/") != -1)
				{
					_FileName = _FileName.Replace("/", "\\");
				}
				if (_FileName.EndsWith("\\"))
				{
					throw new Exception("Illegal filename");
				}
				if (_FileName.IndexOf("\\") != -1)
				{
					_FileName = Path.GetFileName(_FileName);
				}
			}
		}
	}

	public int Crc32 => _Crc32;

	public virtual FlushType FlushMode
	{
		get
		{
			return _baseStream._flushMode;
		}
		set
		{
			if (_disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			_baseStream._flushMode = value;
		}
	}

	public int BufferSize
	{
		get
		{
			return _baseStream._bufferSize;
		}
		set
		{
			if (_disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			if (_baseStream._workingBuffer != null)
			{
				throw new ZlibException("The working buffer is already set.");
			}
			if (value < 128)
			{
				throw new ZlibException($"Don't be silly. {value} bytes?? Use a bigger buffer.");
			}
			_baseStream._bufferSize = value;
		}
	}

	public virtual long TotalIn => _baseStream._z.TotalBytesIn;

	public virtual long TotalOut => _baseStream._z.TotalBytesOut;

	public override bool CanRead
	{
		get
		{
			if (_disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			return _baseStream._stream.CanRead;
		}
	}

	public override bool CanSeek => false;

	public override bool CanWrite
	{
		get
		{
			if (_disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			return _baseStream._stream.CanWrite;
		}
	}

	public override long Length => _baseStream.Length;

	public override long Position
	{
		get
		{
			if (_baseStream._streamMode == ZlibBaseStream.StreamMode.Reader)
			{
				return _baseStream._z.TotalBytesIn + _baseStream._gzipHeaderByteCount;
			}
			return 0L;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	static GZipStream()
	{
		_unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		iso8859dash1 = Encoding.GetEncoding("iso-8859-1");
	}

	public GZipStream(Stream stream)
	{
		_baseStream = new ZlibBaseStream(stream, ZlibStreamFlavor.GZIP, leaveOpen: false);
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (!_disposed)
			{
				if (disposing && _baseStream != null)
				{
					_baseStream.Close();
					_Crc32 = _baseStream.Crc32;
				}
				_disposed = true;
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	public override void Flush()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("GZipStream");
		}
		_baseStream.Flush();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("GZipStream");
		}
		int result = _baseStream.Read(buffer, offset, count);
		if (!_firstReadDone)
		{
			_firstReadDone = true;
			FileName = _baseStream._GzipFileName;
			Comment = _baseStream._GzipComment;
		}
		return result;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotImplementedException();
	}

	public override void SetLength(long value)
	{
		throw new NotImplementedException();
	}

	private int EmitHeader()
	{
		byte[] array = ((Comment == null) ? null : iso8859dash1.GetBytes(Comment));
		byte[] array2 = ((FileName == null) ? null : iso8859dash1.GetBytes(FileName));
		int num = ((Comment != null) ? (array.Length + 1) : 0);
		int num2 = ((FileName != null) ? (array2.Length + 1) : 0);
		byte[] array3 = new byte[10 + num + num2];
		int num3 = 0;
		byte[] array4 = array3;
		int num4 = num3;
		int num5 = 1;
		int num6 = num4 + num5;
		int num7 = 31;
		array4[num4] = (byte)num7;
		byte[] array5 = array3;
		int num8 = num6;
		int num9 = 1;
		int num10 = num8 + num9;
		int num11 = 139;
		array5[num8] = (byte)num11;
		byte[] array6 = array3;
		int num12 = num10;
		int num13 = 1;
		int num14 = num12 + num13;
		int num15 = 8;
		array6[num12] = (byte)num15;
		byte b = 0;
		if (Comment != null)
		{
			b ^= 0x10;
		}
		if (FileName != null)
		{
			b ^= 8;
		}
		byte[] array7 = array3;
		int num16 = num14;
		int num17 = 1;
		int num18 = num16 + num17;
		int num19 = b;
		array7[num16] = (byte)num19;
		if (!LastModified.HasValue)
		{
			LastModified = DateTime.Now;
		}
		Array.Copy(BitConverter.GetBytes((int)(LastModified.Value - _unixEpoch).TotalSeconds), 0, array3, num18, 4);
		int num20 = num18 + 4;
		byte[] array8 = array3;
		int num21 = num20;
		int num22 = 1;
		int num23 = num21 + num22;
		int num24 = 0;
		array8[num21] = (byte)num24;
		byte[] array9 = array3;
		int num25 = num23;
		int num26 = 1;
		int num27 = num25 + num26;
		int num28 = 255;
		array9[num25] = (byte)num28;
		if (num2 != 0)
		{
			Array.Copy(array2, 0, array3, num27, num2 - 1);
			int num29 = num27 + (num2 - 1);
			byte[] array10 = array3;
			int num30 = num29;
			int num31 = 1;
			num27 = num30 + num31;
			int num32 = 0;
			array10[num30] = (byte)num32;
		}
		if (num != 0)
		{
			Array.Copy(array, 0, array3, num27, num - 1);
			int num33 = num27 + (num - 1);
			byte[] array11 = array3;
			int num34 = num33;
			int num35 = 1;
			int num36 = 0;
			array11[num34] = (byte)num36;
		}
		_baseStream._stream.Write(array3, 0, array3.Length);
		return array3.Length;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotImplementedException();
	}
}
