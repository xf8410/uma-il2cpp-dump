public class RaceSimulateDataHeader
{
	public const int SIMULATE_DATA_VERSION_20200406 = 20200406;

	public const int SIMULATE_DATA_VERSION_20200708 = 20200708;

	public const int SIMULATE_DATA_VERSION_20201027 = 20201027;

	public const int SIMULATE_DATA_VERSION_100000000 = 100000000;

	public const int SIMULATE_DATA_VERSION_100000001 = 100000001;

	public const int SIMULATE_DATA_VERSION_100000002 = 100000002;

	public const int SIMULATE_DATA_VERSION_100000003 = 100000003;

	public const int SIMULATE_DATA_VERSION_100000004 = 100000004;

	public const int SIMULATE_DATA_VERSION_100000005 = 100000005;

	public const int SIMULATE_DATA_VERSION = 100000005;

	public int Version = 100000005;

	public RaceSimulateDataHeader(int version)
	{
		Version = version;
	}

	public RaceSimulateDataHeader(byte[] byteArray)
	{
		int version = BitConverter.ToInt32(byteArray, 0);
		Version = version;
	}

	public byte[] Serialize()
	{
		byte[][] array = new byte[1][];
		int version = Version;
		byte[] bytes = BitConverter.GetBytes(version);
		array[0] = bytes;
		Func<, > func = <>c.static_8;
		if (func == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			func = (Func<, >)(object)(<>c.static_8 = (byte[] b) => b.Length);
		}
		int num = Enumerable.Sum<byte[]>((IEnumerable<byte[]>)array, func);
		byte[] array2 = new byte[num];
		int num2 = array.Length;
		if (num2 >= 1)
		{
			int num3 = 0;
			int num4 = 0;
			int num5;
			do
			{
				Array sourceArray = array[num3];
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v145 @ X0_v20 (System.Array)+18]");
				int length = 0;
				Array.Copy(sourceArray, 0, array2, num4, length);
				num5 = array.Length;
				byte[] array3 = array[num3];
				int num6 = array3.Length;
				num3++;
				num4 += num6;
			}
			while (num3 < num5);
		}
		return array2;
	}

	private void Deserialize(byte[] bytes)
	{
		int version = BitConverter.ToInt32(bytes, 0);
		Version = version;
	}
}

