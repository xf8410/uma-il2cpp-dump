public sealed class RaceSimulateHorseResultData
{
	public int FinishOrder = -1;

	public float FinishTime;

	public float FinishTimeRaw;

	public float FinishDiffTime;

	public float RunUpTimeRaw;

	public float StartDelayTime;

	public byte GutsOrder;

	public byte WizOrder;

	public float LastSpurtStartDistance;

	public byte RunningStyle;

	public int Defeat;

	public NoActivateSkill[] NoActivateSkillArray;

	public RaceSimulateHorseResultData(float startDelayTime, int gutsOrder, int wizOrder, int finishOrder, float finishTimeScaled, float finishTimeRaw, float finishTimeDiffFromPrevHorse, float runUpTimeRaw, float lastSpurtStartDistance, RunningStyle runningStyle, DefeatType defeatType, NoActivateSkill[] noActivateSkillArray)
	{
		//IL_000f: Expected I4, but got I8
		RunUpTimeRaw = runUpTimeRaw;
		StartDelayTime = startDelayTime;
		GutsOrder = (byte)gutsOrder;
		WizOrder = (byte)wizOrder;
		FinishOrder = finishOrder;
		FinishTime = finishTimeScaled;
		FinishTimeRaw = finishTimeRaw;
		FinishDiffTime = finishTimeDiffFromPrevHorse;
		LastSpurtStartDistance = lastSpurtStartDistance;
		RunningStyle = (byte)runningStyle;
		Defeat = (int)defeatType;
		NoActivateSkillArray = noActivateSkillArray;
	}

	public RaceSimulateHorseResultData(byte[] byteArray, int version)
	{
		//IL_000f: Expected I4, but got I8
		Deserialize(byteArray, version);
	}

	public void GetResult(out int finishOrder, out float finishTime, out float finishTimeRaw, out float finishDiffTime)
	{
		int finishOrder2 = FinishOrder;
		finishOrder.m_value = finishOrder2;
		float finishTime2 = FinishTime;
		finishTime.m_value = finishTime2;
		float finishTimeRaw2 = FinishTimeRaw;
		finishTimeRaw.m_value = finishTimeRaw2;
		float finishDiffTime2 = FinishDiffTime;
		finishDiffTime.m_value = finishDiffTime2;
	}

	public void SetLastSpurtStartDistance(float lastSpurtStartDistance)
	{
		LastSpurtStartDistance = lastSpurtStartDistance;
	}

	public float GetLastSpurtStartDistance()
	{
		return LastSpurtStartDistance;
	}

	public void SetRunningStyle(RunningStyle runningStyle)
	{
		RunningStyle = (byte)runningStyle;
	}

	public RunningStyle GetRunningStyle()
	{
		return (RunningStyle)RunningStyle;
	}

	public void SetDefeat(DefeatType defeatType)
	{
		Defeat = (int)defeatType;
	}

	public DefeatType GetDefeat()
	{
		return (DefeatType)Defeat;
	}

	public float GetStartDelayTime()
	{
		return StartDelayTime;
	}

	public byte GetGutsOrder()
	{
		return GutsOrder;
	}

	public byte GetWizOrder()
	{
		return WizOrder;
	}

	private int CalcSize()
	{
		NoActivateSkill[] noActivateSkillArray = NoActivateSkillArray;
		int num = noActivateSkillArray.Length;
		int num2 = num << 2;
		int num3 = num + num2;
		return num3 + 39;
	}

	public void Deserialize(byte[] bytes, int version)
	{
		int num = 100000003 + 1;
		int offset = default;
		offset.m_value = 0;
		if (version < num)
		{
			if (version == 100000003)
			{
				Deserialize_Ver20200406_OrNewer(bytes, ref offset);
				float runUpTimeRaw = BitConverter.ToSingle(bytes, offset);
				RunUpTimeRaw = runUpTimeRaw;
			}
			else if (version >= 20200406)
			{
				Deserialize_Ver20200406_OrNewer(bytes, ref offset);
			}
		}
		else
		{
			Deserialize_Ver100000004_OrNewer(bytes, ref offset);
		}
	}

	private void Deserialize_Ver100000004_OrNewer(byte[] bytes, ref int offset)
	{
		Deserialize_Ver20200406_OrNewer(bytes, ref offset);
		int value = offset.m_value;
		float runUpTimeRaw = BitConverter.ToSingle(bytes, value);
		RunUpTimeRaw = runUpTimeRaw;
		int value2 = offset.m_value;
		int num = BitConverter.ToInt32(bytes, offset.m_value = value2 + 4);
		int value3 = offset.m_value;
		int value4 = value3 + 4;
		offset.m_value = value4;
		NoActivateSkill[] noActivateSkillArray = new NoActivateSkill[num];
		NoActivateSkillArray = noActivateSkillArray;
		if (num >= 1)
		{
			byte b = default;
			b.m_value = b.m_value;
			int num2 = 0;
			bool flag;
			do
			{
				int value5 = offset.m_value;
				int num3 = BitConverter.ToInt32(bytes, value5);
				int value6 = offset.m_value;
				int value7 = value6 + 4;
				offset.m_value = value7;
				b = 0;
				RaceUtil.BytesToByteAddOffset(bytes, ref b, ref offset);
				NoActivateSkill[] noActivateSkillArray2 = NoActivateSkillArray;
				NoActivateSkill noActivateSkill = new NoActivateSkill();
				noActivateSkill..ctor();
				noActivateSkill.<SkillId>k__BackingField = num3;
				noActivateSkill.<ReasonByte>k__BackingField = 0;
				num2++;
				noActivateSkillArray2[num2] = noActivateSkill;
				flag = num != num2;
				b.m_value = 0;
			}
			while (flag);
		}
	}

	private void Deserialize_Ver100000003_OrNewer(byte[] bytes, ref int offset)
	{
		Deserialize_Ver20200406_OrNewer(bytes, ref offset);
		int value = offset.m_value;
		float runUpTimeRaw = BitConverter.ToSingle(bytes, value);
		RunUpTimeRaw = runUpTimeRaw;
		int value2 = offset.m_value;
		int value3 = value2 + 4;
		offset.m_value = value3;
	}

	private unsafe void Deserialize_Ver20200406_OrNewer(byte[] bytes, ref int offset)
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected Ref, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected Ref, but got Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected Ref, but got Unknown
		int value = offset.m_value;
		int finishOrder = BitConverter.ToInt32(bytes, value);
		FinishOrder = finishOrder;
		int value2 = offset.m_value;
		float finishTime = BitConverter.ToSingle(bytes, offset.m_value = value2 + 4);
		FinishTime = finishTime;
		int value3 = offset.m_value;
		float finishDiffTime = BitConverter.ToSingle(bytes, offset.m_value = value3 + 4);
		FinishDiffTime = finishDiffTime;
		int value4 = offset.m_value;
		float startDelayTime = BitConverter.ToSingle(bytes, offset.m_value = value4 + 4);
		StartDelayTime = startDelayTime;
		int value5 = offset.m_value;
		ref byte retVal = ref *(byte*)(this + 40);
		int value6 = value5 + 4;
		offset.m_value = value6;
		RaceUtil.BytesToByteAddOffset(bytes, ref retVal, ref offset);
		RaceUtil.BytesToByteAddOffset(bytes, ref *(byte*)(this + 41), ref offset);
		int value7 = offset.m_value;
		float lastSpurtStartDistance = BitConverter.ToSingle(bytes, value7);
		LastSpurtStartDistance = lastSpurtStartDistance;
		int value8 = offset.m_value;
		ref byte retVal2 = ref *(byte*)(this + 48);
		int value9 = value8 + 4;
		offset.m_value = value9;
		RaceUtil.BytesToByteAddOffset(bytes, ref retVal2, ref offset);
		int value10 = offset.m_value;
		int defeat = BitConverter.ToInt32(bytes, value10);
		Defeat = defeat;
		int value11 = offset.m_value;
		float finishTimeRaw = BitConverter.ToSingle(bytes, offset.m_value = value11 + 4);
		FinishTimeRaw = finishTimeRaw;
		int value12 = offset.m_value;
		int value13 = value12 + 4;
		offset.m_value = value13;
	}
}

