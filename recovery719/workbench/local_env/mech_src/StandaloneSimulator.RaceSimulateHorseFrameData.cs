public sealed class RaceSimulateHorseFrameData
{
	public const int BLOCK_HORSEINDEX_NULL = -1;

	public float Distance;

	public float LanePosition;

	public float Speed;

	public float Hp;

	public sbyte TemptationMode;

	public sbyte BlockFrontHorseIndex = -1;

	private const float SpeedAccuracy = 100f;

	private const float LaneAccuracy = 10000f;

	public RaceSimulateHorseFrameData(byte[] byteArray, int version)
	{
		Deserialize(byteArray, version);
	}

	public static int CalcSize()
	{
		return 12;
	}

	public void Deserialize(byte[] bytes, int version)
	{
		int num = 20200406 + 621;
		if (version < num)
		{
			if (version >= 20200406)
			{
				Deserialize_Ver20200406_OrNewer(bytes);
			}
		}
		else
		{
			Deserialize_Ver20201027_OrNewer(bytes);
		}
	}

	private unsafe void Deserialize_Ver20201027_OrNewer(byte[] bytes)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Ref, but got Unknown
		//IL_00d8: Expected F4, but got I4
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected Ref, but got Unknown
		float distance = BitConverter.ToSingle(bytes, 0);
		Distance = distance;
		ushort num = BitConverter.ToUInt16(bytes, 4);
		int num2 = num & 0xFFFF;
		float lanePosition = (float)num2 / 10000f;
		LanePosition = lanePosition;
		ushort num3 = BitConverter.ToUInt16(bytes, 6);
		int num4 = num3 & 0xFFFF;
		float speed = (float)num4 / 1.1204035E+09f;
		Speed = speed;
		ushort num5 = BitConverter.ToUInt16(bytes, 8);
		int num6 = num5 & 0xFFFF;
		ref sbyte retVal = ref *(sbyte*)(this + 32);
		int retOffset = 10;
		Hp = num6;
		RaceUtil.BytesToSByteAddOffset(bytes, ref retVal, ref retOffset);
		RaceUtil.BytesToSByteAddOffset(bytes, ref *(sbyte*)(this + 33), ref retOffset);
	}

	private unsafe void Deserialize_Ver20200406_OrNewer(byte[] bytes)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Ref, but got Unknown
		//IL_00d8: Expected F4, but got I4
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected Ref, but got Unknown
		float distance = BitConverter.ToSingle(bytes, 0);
		Distance = distance;
		ushort num = BitConverter.ToUInt16(bytes, 4);
		int num2 = num & 0xFFFF;
		float lanePosition = (float)num2 / 10000f;
		LanePosition = lanePosition;
		ushort num3 = BitConverter.ToUInt16(bytes, 6);
		int num4 = num3 & 0xFFFF;
		float speed = (float)num4 / 1.1204035E+09f;
		Speed = speed;
		ushort num5 = BitConverter.ToUInt16(bytes, 8);
		int num6 = num5 & 0xFFFF;
		ref sbyte retVal = ref *(sbyte*)(this + 32);
		int retOffset = 10;
		Hp = num6;
		RaceUtil.BytesToSByteAddOffset(bytes, ref retVal, ref retOffset);
		byte b = RaceUtil.BytesToByteAddOffset(bytes, ref retOffset);
		RaceUtil.BytesToSByteAddOffset(bytes, ref *(sbyte*)(this + 33), ref retOffset);
	}
}

