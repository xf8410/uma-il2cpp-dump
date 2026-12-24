public sealed class RaceSimulateData
{
	private const int FRAME_START_INDEX = 1;

	private const int FRAME_NEXT_OFFSET = 1;

	private RaceSimulateDataHeader <Header>k__BackingField;

	private List<RaceSimulateFrameData> _frameDataList;

	private RaceSimulateHorseResultData[] _horseResultDataArray;

	private List<RaceSimulateEventData> _simEvDataList;

	private int _horseNum;

	private float _distanceDiffMax;

	private int _lastFrameIdx;

	private int _lastDistanceIndex;

	private int _lastLaneIndex;

	private float _lastCalcFrameTime;

	[SpecialName]
	public RaceSimulateDataHeader get_Header()
	{
		return <Header>k__BackingField;
	}

	[SpecialName]
	private void set_Header(RaceSimulateDataHeader value)
	{
		<Header>k__BackingField = value;
	}

	[SpecialName]
	public List<RaceSimulateFrameData> get_FrameDataList()
	{
		return _frameDataList;
	}

	public RaceSimulateData(byte[] byteArrray)
	{
		List<RaceSimulateFrameData> frameDataList = new List<RaceSimulateFrameData>(100);
		_frameDataList = frameDataList;
		List<RaceSimulateEventData> list = new List<RaceSimulateEventData>(32);
		list..ctor(32);
		_simEvDataList = list;
		_lastFrameIdx = 1;
		_lastLaneIndex = 1;
		base..ctor();
		Deserialize(byteArrray);
	}

	public int GetHorseDataNum()
	{
		RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
		return horseResultDataArray.Length;
	}

	public RaceSimulateHorseResultData[] GetHorseResultDataArray()
	{
		return _horseResultDataArray;
	}

	public RaceSimulateHorseResultData GetHorseResultData(int horseIndex)
	{
		//IL_0012: Expected I4, but got I8
		if ((int)(horseIndex & 0x80000000L) == 0)
		{
			RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
			int num = horseResultDataArray.Length;
			if (num > horseIndex)
			{
				return horseResultDataArray[horseIndex];
			}
		}
		return null;
	}

	public float GetDistanceDiffMax()
	{
		return _distanceDiffMax;
	}

	public float GetStartDelayTime(int horseIndex)
	{
		RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
		RaceSimulateHorseResultData raceSimulateHorseResultData = horseResultDataArray[horseIndex];
		return raceSimulateHorseResultData.StartDelayTime;
	}

	public byte GetGutsOrder(int horseIndex)
	{
		RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
		RaceSimulateHorseResultData raceSimulateHorseResultData = horseResultDataArray[horseIndex];
		return raceSimulateHorseResultData.GutsOrder;
	}

	public byte GetWizOrder(int horseIndex)
	{
		RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
		RaceSimulateHorseResultData raceSimulateHorseResultData = horseResultDataArray[horseIndex];
		return raceSimulateHorseResultData.WizOrder;
	}

	public void GetResult(int horseIndex, out int finishOrder, out float finishTime)
	{
		//IL_0009: Expected F4, but got I4
		float finishDiffTime = 0f;
		RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
		RaceSimulateHorseResultData raceSimulateHorseResultData = horseResultDataArray[horseIndex];
		raceSimulateHorseResultData.GetResult(out finishOrder, out finishTime, out var _, out finishDiffTime);
	}

	public void GetResult(int horseIndex, out int finishOrder, out float finishTime, out float finishTimeRaw, out float finishDiffTime)
	{
		RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
		RaceSimulateHorseResultData raceSimulateHorseResultData = horseResultDataArray[horseIndex];
		raceSimulateHorseResultData.GetResult(out finishOrder, out finishTime, out finishTimeRaw, out finishDiffTime);
	}

	public float GetLastSpurtStartDistance(int horseIndex)
	{
		RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
		RaceSimulateHorseResultData raceSimulateHorseResultData = horseResultDataArray[horseIndex];
		return raceSimulateHorseResultData.LastSpurtStartDistance;
	}

	public DefeatType GetDefeat(int horseIndex)
	{
		RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
		RaceSimulateHorseResultData raceSimulateHorseResultData = horseResultDataArray[horseIndex];
		return (DefeatType)raceSimulateHorseResultData.Defeat;
	}

	public float GetLastFrameTime()
	{
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int size = frameDataList._size;
		int index = size - 1;
		RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
		return raceSimulateFrameData.Time;
	}

	public float GetLastFrameDistance(int horseIndex)
	{
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int size = frameDataList._size;
		int index = size - 1;
		RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
		RaceSimulateHorseFrameData[] horseDataArray = raceSimulateFrameData.HorseDataArray;
		RaceSimulateHorseFrameData raceSimulateHorseFrameData = horseDataArray[horseIndex];
		return raceSimulateHorseFrameData.Distance;
	}

	public RaceSimulateFrameData GetFrameData(float targetTime)
	{
		int frameDataIndex = GetFrameDataIndex(targetTime, 1);
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		return frameDataList.get_Item(frameDataIndex);
	}

	public float GetTimeByDistance(int horseIndex, float targetDistance)
	{
		//IL_002a: Expected F4, but got I4
		//IL_00e5: Invalid comparison between F4 and I4
		//IL_0103: Expected Obj, but got I4
		//IL_017a: Expected F4, but got I4
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int size = frameDataList._size;
		bool flag = size < 2;
		float result = 0f;
		if (!flag)
		{
			int num = 1;
			while (true)
			{
				int index = num - 1;
				RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
				List<RaceSimulateFrameData> frameDataList2 = _frameDataList;
				RaceSimulateFrameData raceSimulateFrameData2 = frameDataList2.get_Item(num);
				RaceSimulateHorseFrameData[] horseDataArray = raceSimulateFrameData.HorseDataArray;
				RaceSimulateHorseFrameData[] horseDataArray2 = raceSimulateFrameData2.HorseDataArray;
				RaceSimulateHorseFrameData raceSimulateHorseFrameData = horseDataArray[horseIndex];
				float distance = raceSimulateHorseFrameData.Distance;
				bool flag2 = distance < targetDistance;
				bool flag3 = !flag2;
				float num2 = distance - targetDistance;
				bool flag4 = num2 == 0f;
				bool flag5 = !flag4;
				object obj = flag3 & flag5;
				if (obj == null)
				{
					RaceSimulateHorseFrameData raceSimulateHorseFrameData2 = horseDataArray2[horseIndex];
					float distance2 = raceSimulateHorseFrameData2.Distance;
					if (distance2 > targetDistance)
					{
						float time = raceSimulateFrameData2.Time;
						float time2 = raceSimulateFrameData.Time;
						float num3 = distance2 - distance;
						float num4 = targetDistance - distance;
						float num5 = time - time2;
						float num6 = num4 * num5;
						float num7 = num6 / num3;
						result = time2 + num7;
						break;
					}
				}
				num++;
				bool flag6 = size == num;
				result = 0f;
				if (flag6)
				{
					break;
				}
				frameDataList = _frameDataList;
			}
		}
		return result;
	}

	private int GetTopHorseIndexByFrame(int frame)
	{
		//IL_009e: Expected I8, but got F4
		//IL_0125: Expected Obj, but got I4
		//IL_01ac: Expected Obj, but got I4
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(frame);
		RaceSimulateHorseFrameData[] horseDataArray = raceSimulateFrameData.HorseDataArray;
		int num = horseDataArray.Length;
		int result;
		if (num >= 1)
		{
			long num2 = 4286578687L;
			int num3 = 0;
			result = 0;
			do
			{
				RaceSimulateHorseFrameData raceSimulateHorseFrameData = horseDataArray[num3];
				long num4 = (long)raceSimulateHorseFrameData.Distance;
				long num5 = num4 - num2;
				bool flag = num5 < 0;
				bool flag2 = num5 == 0;
				long num6 = num4 ^ num2;
				long num7 = num4 ^ num5;
				long num8 = num6 & num7;
				bool flag3 = num8 < 0;
				bool flag4 = flag == flag3;
				bool flag5 = !flag2;
				object obj = flag4 & flag5;
				object obj2 = ~obj;
				if (obj2 == null)
				{
					result = num3;
				}
				num3++;
				bool flag6 = flag == flag3;
				bool flag7 = !flag2;
				object obj3 = flag6 & flag7;
				object obj4 = ~obj3;
				if (obj4 == null)
				{
					num2 = num4;
				}
			}
			while (num3 < num);
		}
		else
		{
			result = 0;
		}
		return result;
	}

	public float GetFirstReachedTimeByDistance(float targetDistance)
	{
		//IL_0038: Expected F4, but got I4
		//IL_0106: Invalid comparison between F4 and I4
		//IL_0124: Expected Obj, but got I4
		//IL_018e: Expected F4, but got I4
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int num = frameDataList._size;
		int num2 = num - 1;
		bool flag = num2 < 1;
		float result = 0f;
		if (!flag)
		{
			while (true)
			{
				int index = num - 2;
				RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
				List<RaceSimulateFrameData> frameDataList2 = _frameDataList;
				num--;
				RaceSimulateFrameData raceSimulateFrameData2 = frameDataList2.get_Item(num);
				int topHorseIndexByFrame = GetTopHorseIndexByFrame(num);
				RaceSimulateHorseFrameData[] horseDataArray = raceSimulateFrameData.HorseDataArray;
				RaceSimulateHorseFrameData[] horseDataArray2 = raceSimulateFrameData2.HorseDataArray;
				RaceSimulateHorseFrameData raceSimulateHorseFrameData = horseDataArray[topHorseIndexByFrame];
				float distance = raceSimulateHorseFrameData.Distance;
				bool flag2 = distance < targetDistance;
				bool flag3 = !flag2;
				float num3 = distance - targetDistance;
				bool flag4 = num3 == 0f;
				bool flag5 = !flag4;
				object obj = flag3 & flag5;
				if (obj == null)
				{
					RaceSimulateHorseFrameData raceSimulateHorseFrameData2 = horseDataArray2[topHorseIndexByFrame];
					float distance2 = raceSimulateHorseFrameData2.Distance;
					if (distance2 > targetDistance)
					{
						float time = raceSimulateFrameData2.Time;
						float time2 = raceSimulateFrameData.Time;
						float num4 = distance2 - distance;
						float num5 = targetDistance - distance;
						float num6 = time - time2;
						float num7 = num5 * num6;
						float num8 = num7 / num4;
						result = time2 + num8;
						break;
					}
				}
				bool flag6 = num < 2;
				result = 0f;
				if (flag6)
				{
					break;
				}
				frameDataList = _frameDataList;
			}
		}
		return result;
	}

	public float GetDistance(int horseIndex, float targetTime)
	{
		int frameDataIndex = GetFrameDataIndex(targetTime, 1);
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int index = frameDataIndex - 1;
		RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
		List<RaceSimulateFrameData> frameDataList2 = _frameDataList;
		RaceSimulateFrameData raceSimulateFrameData2 = frameDataList2.get_Item(frameDataIndex);
		RaceSimulateHorseFrameData[] horseDataArray = raceSimulateFrameData.HorseDataArray;
		RaceSimulateHorseFrameData[] horseDataArray2 = raceSimulateFrameData2.HorseDataArray;
		RaceSimulateHorseFrameData raceSimulateHorseFrameData = horseDataArray2[horseIndex];
		RaceSimulateHorseFrameData raceSimulateHorseFrameData2 = horseDataArray[horseIndex];
		float time = raceSimulateFrameData2.Time;
		float time2 = raceSimulateFrameData.Time;
		float distance = raceSimulateHorseFrameData.Distance;
		float distance2 = raceSimulateHorseFrameData2.Distance;
		float num = time - time2;
		float num2 = targetTime - time2;
		float num3 = distance - distance2;
		float num4 = num2 * num3;
		float num5 = num4 / num;
		return distance2 + num5;
	}

	public float GetFirstReachedDistance(float targetTime)
	{
		//IL_0141: Expected F4, but got I4
		//IL_00b2: Invalid comparison between F4 and I4
		//IL_00d0: Expected Obj, but got I4
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int num = frameDataList._size;
		int num2 = num - 1;
		if (num2 >= 1)
		{
			while (true)
			{
				int index = num - 2;
				RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
				List<RaceSimulateFrameData> frameDataList2 = _frameDataList;
				num--;
				RaceSimulateFrameData raceSimulateFrameData2 = frameDataList2.get_Item(num);
				int topHorseIndexByFrame = GetTopHorseIndexByFrame(num);
				float time = raceSimulateFrameData.Time;
				bool flag = time < targetTime;
				bool flag2 = !flag;
				float num3 = time - targetTime;
				bool flag3 = num3 == 0f;
				bool flag4 = !flag3;
				object obj = flag2 & flag4;
				if (obj == null)
				{
					float time2 = raceSimulateFrameData2.Time;
					if (time2 > targetTime)
					{
						return GetDistance(topHorseIndexByFrame, targetTime);
					}
				}
				if (num < 2)
				{
					break;
				}
				frameDataList = _frameDataList;
			}
		}
		return 0f;
	}

	public void CalcFrameDataCache(float targetTime)
	{
		float lastCalcFrameTime = _lastCalcFrameTime;
		int startIndex;
		if (lastCalcFrameTime > targetTime)
		{
			_lastLaneIndex = 1;
			_lastFrameIdx = 1;
			startIndex = 1;
		}
		else
		{
			startIndex = _lastFrameIdx;
		}
		_lastFrameIdx = (_lastLaneIndex = (_lastDistanceIndex = GetFrameDataIndex(targetTime, startIndex)));
		_lastCalcFrameTime = targetTime;
	}

	public RaceSimulateHorseFrameData GetHorseFrameDataFromCache(int horseIndex)
	{
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int lastFrameIdx = _lastFrameIdx;
		int index = lastFrameIdx - 1;
		RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
		RaceSimulateHorseFrameData[] horseDataArray = raceSimulateFrameData.HorseDataArray;
		return horseDataArray[horseIndex];
	}

	public float GetCurrentTimeDataFromCache()
	{
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int lastFrameIdx = _lastFrameIdx;
		int index = lastFrameIdx - 1;
		RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
		return raceSimulateFrameData.Time;
	}

	public float GetDistanceFormCache(int horseIndex)
	{
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int lastDistanceIndex = _lastDistanceIndex;
		int index = lastDistanceIndex - 1;
		RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
		List<RaceSimulateFrameData> frameDataList2 = _frameDataList;
		int lastDistanceIndex2 = _lastDistanceIndex;
		RaceSimulateFrameData raceSimulateFrameData2 = frameDataList2.get_Item(lastDistanceIndex2);
		RaceSimulateHorseFrameData[] horseDataArray = raceSimulateFrameData.HorseDataArray;
		RaceSimulateHorseFrameData[] horseDataArray2 = raceSimulateFrameData2.HorseDataArray;
		RaceSimulateHorseFrameData raceSimulateHorseFrameData = horseDataArray2[horseIndex];
		RaceSimulateHorseFrameData raceSimulateHorseFrameData2 = horseDataArray[horseIndex];
		float time = raceSimulateFrameData2.Time;
		float time2 = raceSimulateFrameData.Time;
		float distance = raceSimulateHorseFrameData.Distance;
		float distance2 = raceSimulateHorseFrameData2.Distance;
		float lastCalcFrameTime = _lastCalcFrameTime;
		float num = time - time2;
		float num2 = distance - distance2;
		float num3 = lastCalcFrameTime - time2;
		float num4 = num2 * num3;
		float num5 = num4 / num;
		return distance2 + num5;
	}

	public float GetLanePositionFromCache(int horseIndex)
	{
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int lastLaneIndex = _lastLaneIndex;
		int index = lastLaneIndex - 1;
		RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(index);
		List<RaceSimulateFrameData> frameDataList2 = _frameDataList;
		int lastLaneIndex2 = _lastLaneIndex;
		RaceSimulateFrameData raceSimulateFrameData2 = frameDataList2.get_Item(lastLaneIndex2);
		RaceSimulateHorseFrameData[] horseDataArray = raceSimulateFrameData.HorseDataArray;
		RaceSimulateHorseFrameData[] horseDataArray2 = raceSimulateFrameData2.HorseDataArray;
		RaceSimulateHorseFrameData raceSimulateHorseFrameData = horseDataArray2[horseIndex];
		RaceSimulateHorseFrameData raceSimulateHorseFrameData2 = horseDataArray[horseIndex];
		float time = raceSimulateFrameData2.Time;
		float time2 = raceSimulateFrameData.Time;
		float lanePosition = raceSimulateHorseFrameData.LanePosition;
		float lanePosition2 = raceSimulateHorseFrameData2.LanePosition;
		float lastCalcFrameTime = _lastCalcFrameTime;
		float num = time - time2;
		float num2 = lanePosition - lanePosition2;
		float num3 = lastCalcFrameTime - time2;
		float num4 = num2 * num3;
		float num5 = num4 / num;
		return lanePosition2 + num5;
	}

	private int GetFrameDataIndex(float targetTime, int startIndex)
	{
		//IL_015c: Invalid comparison between F4 and I4
		//IL_020a: Expected Obj, but got I4
		//IL_00af: Invalid comparison between F4 and I4
		//IL_00cd: Expected Obj, but got I4
		List<RaceSimulateFrameData> frameDataList = _frameDataList;
		int size = frameDataList._size;
		if (size <= startIndex || startIndex < 1)
		{
			goto IL_0153;
		}
		int num = startIndex;
		while (true)
		{
			int num2 = num - 1;
			RaceSimulateFrameData raceSimulateFrameData = frameDataList.get_Item(num2);
			List<RaceSimulateFrameData> frameDataList2 = _frameDataList;
			RaceSimulateFrameData raceSimulateFrameData2 = frameDataList2.get_Item(num);
			float time = raceSimulateFrameData.Time;
			bool flag = time < targetTime;
			bool flag2 = !flag;
			float num3 = time - targetTime;
			bool flag3 = num3 == 0f;
			bool flag4 = !flag3;
			object obj = flag2 & flag4;
			if (obj == null)
			{
				float time2 = raceSimulateFrameData2.Time;
				if (time2 > targetTime)
				{
					break;
				}
				num2 = num + 1;
			}
			if (num2 < size && num2 >= 1)
			{
				frameDataList = _frameDataList;
				num = num2;
				continue;
			}
			goto IL_0153;
		}
		goto IL_0278;
		IL_0153:
		if (targetTime > 0f)
		{
			List<RaceSimulateFrameData> frameDataList3 = _frameDataList;
			int size2 = frameDataList3._size;
			int result = size2 - 1;
			bool flag5 = size2 < 0;
			bool flag6 = size2 == 0;
			int num4 = size2 ^ size2;
			int num5 = size2 & num4;
			bool flag7 = num5 < 0;
			bool flag8 = flag5 == flag7;
			bool flag9 = !flag6;
			object obj2 = flag8 & flag9;
			object obj3 = ~obj2;
			if (obj3 == null)
			{
				return result;
			}
			return 0;
		}
		num = 0;
		goto IL_0278;
		IL_0278:
		return num;
	}

	public void ResetDistanceIndex()
	{
		_lastLaneIndex = 1;
		_lastFrameIdx = 1;
	}

	public unsafe void CopyEventData(ref List<RaceSimulateEventData> copyTo)
	{
		IEnumerable<RaceSimulateEventData> simEvDataList = (IEnumerable<RaceSimulateEventData>)_simEvDataList;
		List<RaceSimulateEventData> list = new List<RaceSimulateEventData>(simEvDataList);
		ref List<RaceSimulateEventData> reference = ref *(List<RaceSimulateEventData>*)list;
	}

	public List<RaceSimulateEventData> GetEventOriginal()
	{
		return _simEvDataList;
	}

	public void AddEvent(float curTime, float curDistance, SimulateEventType type, int[] _params)
	{
		//IL_0146: Expected I4, but got I8
		RaceSimulateEventData item = default;
		while (true)
		{
			<>c__DisplayClass46_0 CS$<>8__locals6 = new <>c__DisplayClass46_0();
			RaceSimulateEventData raceSimulateEventData = new RaceSimulateEventData();
			raceSimulateEventData..ctor();
			CS$<>8__locals6.simEvent = raceSimulateEventData;
			raceSimulateEventData.frameTime = curTime;
			DistanceData distanceData = new DistanceData(curDistance, 0f);
			raceSimulateEventData.distanceData = distanceData;
			RaceSimulateEventData simEvent = CS$<>8__locals6.simEvent;
			simEvent.type = type;
			int num = _params.Length;
			int[] param = new int[num];
			simEvent.param = param;
			RaceSimulateEventData simEvent2 = CS$<>8__locals6.simEvent;
			Array param2 = simEvent2.param;
			int length = _params.Length;
			Array.Copy(_params, param2, length);
			RaceSimulateEventData simEvent3 = CS$<>8__locals6.simEvent;
			simEvent3.activate_count = 1;
			List<RaceSimulateEventData> simEvDataList = _simEvDataList;
			Predicate<RaceSimulateEventData> match = (RaceSimulateEventData x) =>
			{
				RaceSimulateEventData simEvent5 = CS$<>8__locals6.simEvent;
				return x.IsSameType(simEvent5);
			};
			int num2 = simEvDataList.FindLastIndex(match);
			if ((int)(num2 & 0x80000000L) == 0)
			{
				List<RaceSimulateEventData> simEvDataList2 = _simEvDataList;
				RaceSimulateEventData raceSimulateEventData2 = simEvDataList2.get_Item(num2);
				RaceSimulateEventData simEvent4 = CS$<>8__locals6.simEvent;
				int activate_count = raceSimulateEventData2.activate_count;
				int activate_count2 = activate_count + 1;
				simEvent4.activate_count = activate_count2;
			}
			List<RaceSimulateEventData> simEvDataList3 = _simEvDataList;
			simEvDataList3.Add(item);
		}
	}

	public void UpdateLatestEvent(float curDistance, SimulateEventType type, bool isUpdateFinishDistance, int[] _params)
	{
		//IL_003c: Expected Obj, but got I4
		//IL_00ee: Expected Obj, but got I
		//IL_0166: Expected Obj, but got I
		<>c__DisplayClass47_0 CS$<>8__locals4 = new <>c__DisplayClass47_0();
		CS$<>8__locals4.type = type;
		int horseIdx = _params[0];
		object obj = type & (SimulateEventType)0xFF;
		CS$<>8__locals4.horseIdx = horseIdx;
		object obj2;
		if ((nint)obj == 3)
		{
			RaceSimulateEventData raceSimulateEventData = FindLatestSkillEvent(horseIdx, _params);
			obj2 = raceSimulateEventData;
		}
		else
		{
			IEnumerable<RaceSimulateEventData> simEvDataList = (IEnumerable<RaceSimulateEventData>)_simEvDataList;
			Func<RaceSimulateEventData, bool> predicate = (RaceSimulateEventData x) =>
			{
				SimulateEventType type2 = x.type;
				SimulateEventType type3 = CS$<>8__locals4.type;
				if (type2 == type3)
				{
					int[] param = x.param;
					int num = param[0];
					int horseIdx2 = CS$<>8__locals4.horseIdx;
					int num2 = num - horseIdx2;
					return num2 == 0;
				}
				return false;
			};
			obj2 = Enumerable.LastOrDefault(simEvDataList, (Func<, >)(object)predicate);
		}
		if (obj2 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ X0_v8 (System.Object)+28]");
			Array destinationArray = (Array)0;
			int val = _params.Length;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ X22_v7 (System.Array)+18]");
			int val2 = 0;
			int length = Math.Min(val, val2);
			Array.Copy(_params, destinationArray, length);
			if (isUpdateFinishDistance)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ X0_v8 (System.Object)+18]");
				DistanceData distanceData = (DistanceData)0;
				distanceData.UpdateFinishDistance(curDistance);
			}
		}
	}

	private RaceSimulateEventData FindLatestSkillEvent(int horseIdx, int[] parameters)
	{
		<>c__DisplayClass48_0 CS$<>8__locals8 = new <>c__DisplayClass48_0();
		CS$<>8__locals8.horseIdx = horseIdx;
		int num = parameters.Length;
		int skillId = parameters[1];
		int num2 = num - 3;
		bool flag = num2 < 0;
		bool flag2 = num2 == 0;
		int num3 = num ^ 3;
		int num4 = num ^ num2;
		int num5 = num3 & num4;
		bool flag3 = num5 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		bool hasSkillDetailIndexInParams = flag4 & flag5;
		CS$<>8__locals8.skillId = skillId;
		CS$<>8__locals8.hasSkillDetailIndexInParams = hasSkillDetailIndexInParams;
		int skillDetailIndex = ((num >= 4) ? parameters[3] : 0);
		CS$<>8__locals8.skillDetailIndex = skillDetailIndex;
		IEnumerable<RaceSimulateEventData> simEvDataList = (IEnumerable<RaceSimulateEventData>)_simEvDataList;
		Func<RaceSimulateEventData, bool> predicate = (RaceSimulateEventData x) =>
		{
			SimulateEventType type = x.type;
			if (type == (SimulateEventType)3)
			{
				int[] param = x.param;
				int num6 = param.Length;
				int num7 = param[0];
				int horseIdx2 = CS$<>8__locals8.horseIdx;
				if (num7 == horseIdx2)
				{
					int num8 = param[1];
					int skillId2 = CS$<>8__locals8.skillId;
					if (num8 == skillId2)
					{
						if (!CS$<>8__locals8.hasSkillDetailIndexInParams)
						{
							return true;
						}
						if (num6 >= 4)
						{
							int num9 = param[3];
							int skillDetailIndex2 = CS$<>8__locals8.skillDetailIndex;
							int num10 = num9 - skillDetailIndex2;
							return num10 == 0;
						}
					}
				}
			}
			return false;
		};
		return (RaceSimulateEventData)Enumerable.LastOrDefault(simEvDataList, (Func<, >)(object)predicate);
	}

	public List<RaceSimulateEventData> GetEventList(SimulateEventType type, int horseIdx)
	{
		<>c__DisplayClass49_0 CS$<>8__locals4 = new <>c__DisplayClass49_0();
		CS$<>8__locals4.type = type;
		CS$<>8__locals4.horseIdx = horseIdx;
		IEnumerable<RaceSimulateEventData> simEvDataList = (IEnumerable<RaceSimulateEventData>)_simEvDataList;
		Func<RaceSimulateEventData, bool> predicate = (RaceSimulateEventData item) =>
		{
			SimulateEventType type2 = item.type;
			SimulateEventType type3 = CS$<>8__locals4.type;
			if (type2 == type3)
			{
				int[] param = item.param;
				int num = param[0];
				int horseIdx2 = CS$<>8__locals4.horseIdx;
				int num2 = num - horseIdx2;
				return num2 == 0;
			}
			return false;
		};
		IEnumerable<RaceSimulateEventData> source = Enumerable.Where(simEvDataList, (Func<, >)(object)predicate);
		return Enumerable.ToList(source);
	}

	private void Deserialize(byte[] bytes)
	{
		if (bytes != null)
		{
			int offset = default;
			int version = (<Header>k__BackingField = DeserializeHeader(bytes, ref offset)).Version;
			if (version >= 100000004 || version >= 20200406)
			{
				Deserialize_Ver20200303_OrNewer(bytes, 0, version);
			}
		}
	}

	public static RaceSimulateDataHeader DeserializeHeader(byte[] bytes)
	{
		int offset = default;
		return DeserializeHeader(bytes, ref offset);
	}

	public static RaceSimulateDataHeader DeserializeHeader(byte[] bytes, ref int offset)
	{
		int num = RaceUtil.BytesToInt32AddOffset(bytes, ref offset);
		byte[] array = new byte[num];
		int value = offset.m_value;
		Array.Copy(bytes, value, array, 0, num);
		int value2 = offset.m_value;
		int value3 = value2 + num;
		offset.m_value = value3;
		return new RaceSimulateDataHeader(array);
	}

	private void DeserializeVer100000004Newer(byte[] bytes, int offset, int version)
	{
		Deserialize_Ver20200303_OrNewer(bytes, offset, version);
	}

	private unsafe void Deserialize_Ver20200303_OrNewer(byte[] bytes, int offset, int version)
	{
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Expected Ref, but got Unknown
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Expected Ref, but got Unknown
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected I4, but got Unknown
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Expected I4, but got Unknown
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Expected I4, but got Unknown
		int retOffset = default;
		RaceUtil.BytesToFloatAddOffset(bytes, ref *(float*)(this + 52), ref retOffset);
		ref int reference = ref *(int*)(this + 48);
		RaceUtil.BytesToInt32AddOffset(bytes, ref reference, ref retOffset);
		int charaSize = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
		RaceSimulateDataHeader raceSimulateDataHeader = <Header>k__BackingField;
		int version2 = raceSimulateDataHeader.Version;
		int num;
		if (version2 > 100000003)
		{
			num = 0;
		}
		else
		{
			int num2 = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
			num = num2;
		}
		int num3 = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
		int num4 = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
		int num5 = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
		List<RaceSimulateFrameData> frameDataList = new List<RaceSimulateFrameData>(num4);
		_frameDataList = frameDataList;
		if (num4 >= 1)
		{
			int num7 = default;
			int num6 = num7;
			int num8 = num4;
			retOffset = retOffset.m_value;
			bool flag;
			do
			{
				byte[] array = new byte[num5];
				Array.Copy(bytes, retOffset, array, 0, num5);
				int num9 = retOffset + num5;
				int horseNum = _horseNum;
				RaceSimulateFrameData raceSimulateFrameData = new RaceSimulateFrameData(array, version, horseNum, charaSize);
				raceSimulateFrameData..ctor(array, version, horseNum, charaSize);
				List<RaceSimulateFrameData> frameDataList2 = _frameDataList;
				int version3 = frameDataList2._version;
				RaceSimulateFrameData[] items = frameDataList2._items;
				int version4 = version3 + 1;
				frameDataList2._version = version4;
				int size = frameDataList2._size;
				int num10 = items.Length;
				if (size < num10)
				{
					int size2 = size + 1;
					num6 = size << 3;
					int num11 = items + num6;
					frameDataList2._size = size2;
				}
				else
				{
					frameDataList2.AddWithResize(raceSimulateFrameData);
				}
				num8--;
				flag = num8 != 1;
				num7 = num6;
				retOffset = num9;
			}
			while (flag);
		}
		int num12 = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
		int value = retOffset + num12;
		int horseNum2 = _horseNum;
		int[] array2 = new int[horseNum2];
		RaceSimulateDataHeader raceSimulateDataHeader2 = <Header>k__BackingField;
		int version5 = raceSimulateDataHeader2.Version;
		int value2 = reference.m_value;
		bool flag2 = version5 <= 100000003;
		retOffset.m_value = value;
		if (!flag2)
		{
			bool flag3 = value2 < 1;
			retOffset.m_value = value;
			if (!flag3)
			{
				int num13 = 0;
				bool flag4;
				do
				{
					int num14 = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
					array2[num13] = num14;
					value2 = reference.m_value;
					num13++;
					flag4 = num13 < value2;
					retOffset.m_value = retOffset.m_value;
				}
				while (flag4);
			}
		}
		RaceSimulateHorseResultData[] array3 = (_horseResultDataArray = new RaceSimulateHorseResultData[value2]);
		int num15 = 0;
		RaceSimulateHorseResultData[] array4 = array3;
		retOffset = retOffset.m_value;
		while (true)
		{
			int num16 = array4.Length;
			if (num15 >= num16)
			{
				break;
			}
			RaceSimulateDataHeader raceSimulateDataHeader3 = <Header>k__BackingField;
			int version6 = raceSimulateDataHeader3.Version;
			int num17 = 100000003 + 1;
			int num18;
			Array byteArray;
			if (version6 < num17)
			{
				byte[] array5 = new byte[num];
				Array.Copy(bytes, retOffset, array5, 0, num);
				num18 = retOffset + num;
				byteArray = array5;
			}
			else
			{
				int num19 = array2[num15];
				byte[] array6 = new byte[num19];
				Array.Copy(bytes, retOffset, array6, 0, num19);
				num18 = retOffset + num19;
				byteArray = array6;
			}
			RaceSimulateHorseResultData[] horseResultDataArray = _horseResultDataArray;
			RaceSimulateHorseResultData raceSimulateHorseResultData = new RaceSimulateHorseResultData((byte[])byteArray, version);
			int num7 = num15 << 3;
			int num20 = horseResultDataArray + num7;
			RaceSimulateHorseResultData[] horseResultDataArray2 = _horseResultDataArray;
			num15++;
			array4 = horseResultDataArray2;
			retOffset = num18;
		}
		int num21 = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
		int num22 = RaceUtil.BytesToInt32AddOffset(bytes, ref retOffset);
		List<RaceSimulateEventData> simEvDataList = new List<RaceSimulateEventData>(num22);
		_simEvDataList = simEvDataList;
		bool flag5 = num22 < 1;
		int num23 = num22;
		if (flag5)
		{
			return;
		}
		do
		{
			short num24 = RaceUtil.BytesToInt16AddOffset(bytes, ref retOffset);
			byte[] array7 = new byte[num24];
			Array.Copy(bytes, retOffset, array7, 0, num24);
			RaceSimulateEventData raceSimulateEventData = new RaceSimulateEventData();
			raceSimulateEventData.Deserialize(array7, version);
			List<RaceSimulateEventData> simEvDataList2 = _simEvDataList;
			int version7 = simEvDataList2._version;
			RaceSimulateEventData[] items2 = simEvDataList2._items;
			int version8 = version7 + 1;
			simEvDataList2._version = version8;
			int size3 = simEvDataList2._size;
			int num25 = items2.Length;
			if (size3 < num25)
			{
				int size4 = size3 + 1;
				int num7 = size3 << 3;
				int num26 = items2 + num7;
				simEvDataList2._size = size4;
			}
			else
			{
				simEvDataList2.AddWithResize(raceSimulateEventData);
			}
			num23--;
		}
		while (num23 != 1);
	}
}

