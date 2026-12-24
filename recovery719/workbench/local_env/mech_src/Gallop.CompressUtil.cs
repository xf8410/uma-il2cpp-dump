public abstract class CompressUtil
{
	public static byte[] Compress(byte[] unCompressed)
	{
		MemoryStream memoryStream = new MemoryStream();
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress);
		gZipStream..ctor(memoryStream, CompressionMode.Compress);
		int count = unCompressed.Length;
		gZipStream.Write(unCompressed, 0, count);
		gZipStream.Close();
		byte[] result = memoryStream.ToArray();
		((IDisposable)gZipStream).Dispose();
		if (0 == 0)
		{
			((IDisposable)memoryStream)?.Dispose();
			if (0 == 0)
			{
				return result;
			}
			throw new OutOfMemoryException();
		}
		throw new OutOfMemoryException();
	}

	public static byte[] UnCompress(byte[] compressed)
	{
		MemoryStream memoryStream = new MemoryStream(compressed);
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
		gZipStream..ctor(memoryStream, CompressionMode.Decompress);
		MemoryStream memoryStream2 = new MemoryStream();
		byte[] array = new byte[1024];
		while (true)
		{
			int count = array.Length;
			int num = gZipStream.Read(array, 0, count);
			if (num > 0)
			{
				memoryStream2.Write(array, 0, num);
				continue;
			}
			break;
		}
		byte[] result = memoryStream2.ToArray();
		((IDisposable)memoryStream2).Dispose();
		if (0 == 0)
		{
			((IDisposable)gZipStream)?.Dispose();
			if (0 == 0)
			{
				((IDisposable)memoryStream)?.Dispose();
				if (0 == 0)
				{
					return result;
				}
				throw new OutOfMemoryException();
			}
			throw new OutOfMemoryException();
		}
		throw new OutOfMemoryException();
	}
}

