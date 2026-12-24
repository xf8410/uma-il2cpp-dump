public sealed class RaceSimulateFrameData
{
	public float Time;

	public RaceSimulateHorseFrameData[] HorseDataArray;

	public RaceSimulateFrameData(float curTime, RaceSimulateHorseFrameData[] frameDataArray)
	{
		Time = curTime;
		HorseDataArray = frameDataArray;
	}

	public RaceSimulateFrameData(byte[] byteArray, int version, int charaNum, int charaSize)
	{
		if (version >= 20200406)
		{
			Deserialize_Ver20200406_OrNewer(byteArray, version, charaNum, charaSize);
		}
	}

	public void Deserialize(byte[] bytes, int version, int charaNum, int charaSize)
	{
		if (version >= 20200406)
		{
			Deserialize_Ver20200406_OrNewer(bytes, version, charaNum, charaSize);
		}
	}

	private void Deserialize_Ver20200406_OrNewer(byte[] bytes, int version, int charaNum, int charaSize)
	{
		float time = BitConverter.ToSingle(bytes, 0);
		Time = time;
		int num = default;
		RaceSimulateHorseFrameData[] array = (HorseDataArray = new RaceSimulateHorseFrameData[num]);
		int num2 = 0;
		int num3 = 4;
		int num5 = default;
		while (true)
		{
			int num4 = array.Length;
			if (num2 < num4)
			{
				byte[] array2 = new byte[num5];
				Array.Copy(bytes, num3, array2, 0, num5);
				RaceSimulateHorseFrameData[] horseDataArray = HorseDataArray;
				RaceSimulateHorseFrameData raceSimulateHorseFrameData = new RaceSimulateHorseFrameData();
				raceSimulateHorseFrameData.BlockFrontHorseIndex = -1;
				raceSimulateHorseFrameData.Deserialize(array2, version);
				horseDataArray[num2] = raceSimulateHorseFrameData;
				array = HorseDataArray;
				num3 += num5;
				num2++;
				continue;
			}
			break;
		}
	}
}

