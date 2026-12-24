public abstract class RaceUtil
{
	private const int FINISHTIME_ACCURACY_FIRST_DECIMAL = 10;

	private const int FINISHTIME_ACCURACY_SECOND_DECIMAL = 100;

	private const int FAVORITE_HORSE_PLAYER_RESERVE = 2;

	private const string WeatherSpriteName = "utx_ico_weather_{0}";

	private const string SEASON_SPRITE_NAME = "utx_txt_season_{0}";

	private const string TIME_ZONE_SPRITE_NAME = "utx_ico_timezone_{0}";

	private const float RACE_NAME_MAX_LENGTH_SCALEX = 0.77f;

	public const int RACE_NAME_SCALE_START_LENGTH = 24;

	public static int GetRaceHorseMaxNum(RaceType raceType)
	{
		if (raceType == (RaceType)3)
		{
			return 18;
		}
		return 20;
	}

	public static bool IsRaceSceneLandscape()
	{
		if (MonoSingleton<SceneManager>.HasInstance())
		{
			SceneManager instance = MonoSingleton<SceneManager>.get_Instance();
			SceneId currentSceneId = instance.GetCurrentSceneId();
			if (currentSceneId == SceneId.Race)
			{
				TempData instance2 = Singleton<TempData>._instance;
				RaceTempData raceData = instance2.RaceData;
				bool flag = raceData.<IsRaceLandscape>k__BackingField;
				bool flag2 = !flag;
				return !flag2;
			}
		}
		return false;
	}

	public static bool GetRaceLandScapeSettingData(Mode? bootMode)
	{
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected Obj, but got Unknown
		//IL_0264: Expected Obj, but got VT
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Expected Obj, but got Unknown
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Expected Obj, but got Unknown
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Expected Obj, but got Unknown
		//IL_00c1: Expected Obj, but got I4
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected Obj, but got Unknown
		//IL_01ed: Expected I4, but got VT
		object obj = (Nullable)bootMode & 0xFF;
		Mode? mode;
		Mode? mode2;
		Mode? mode3;
		if (obj != null)
		{
			mode = bootMode;
			mode2 = bootMode;
			mode3 = bootMode;
		}
		else if (MonoSingleton<RaceManager>.HasInstance())
		{
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			Mode raceBootMode = instance.get_RaceBootMode();
			Mode? mode4 = (Mode)raceBootMode;
			mode = mode4;
			mode2 = mode4;
			mode3 = mode4;
		}
		else
		{
			mode = bootMode;
			mode2 = bootMode;
			mode3 = null;
		}
		object obj2 = (Nullable)mode2 >> 32;
		object obj3 = obj2 - 2;
		bool flag = obj3 == null;
		object obj4 = (Nullable)mode3 & 0xFF;
		object obj5 = obj2 - 5;
		bool flag2 = obj5 == null;
		if (obj4 != null)
		{
			object obj6 = flag | flag2;
			object obj7 = obj6 & 1;
			if (obj7 != null)
			{
				goto IL_021d;
			}
		}
		TempData instance2 = Singleton<TempData>._instance;
		RaceTempData raceData = instance2.RaceData;
		bool isSpecialUnlockRace = raceData.get_IsSpecialUnlockRace();
		SaveDataManager instance3 = MonoSingleton<SaveDataManager>.get_Instance();
		ApplicationSettingSaveLoader applicationSettingSaveLoder = instance3._applicationSettingSaveLoder;
		bool flag3 = ((!isSpecialUnlockRace) ? applicationSettingSaveLoder.get_IsRaceLandscape() : applicationSettingSaveLoder.get_IsSpecialUnlockRaceLandscape());
		object obj8 = (Nullable)mode & 0xFF;
		Mode bootMode2;
		if (obj8 != null)
		{
			if (!flag3)
			{
				goto IL_021d;
			}
			bootMode2 = (Mode)((Nullable)mode >> 32);
		}
		else
		{
			if (!flag3)
			{
				goto IL_021d;
			}
			bootMode2 = (Mode)1;
		}
		bool raceDynamicCameraSettingData = GetRaceDynamicCameraSettingData(bootMode2);
		int num = (raceDynamicCameraSettingData ? 1 : 0) ^ 1;
		goto IL_02e9;
		IL_021d:
		num = 0;
		goto IL_02e9;
		IL_02e9:
		return (byte)(num & 1) != 0;
	}

	public static bool IsEnableDynamicRaceType(RaceType raceType)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0041: Expected Obj, but got I4
		object obj = raceType - 5;
		bool flag = (nint)obj < 3;
		bool flag2 = !flag;
		bool flag3 = !flag2;
		object obj2 = raceType - 16;
		bool flag4 = obj2 == null;
		return flag4 | flag3;
	}

	public static bool GetRaceDynamicCameraSettingData(Mode bootMode)
	{
		//IL_0028: Expected Obj, but got I4
		//IL_004f: Expected Obj, but got I4
		//IL_00d6: Expected Obj, but got I4
		//IL_00fd: Expected Obj, but got I4
		Mode mode = default;
		bool flag = mode < (Mode)5;
		bool flag2 = !flag;
		object obj = mode - 5;
		bool flag3 = obj == null;
		bool flag4 = !flag3;
		object obj2 = flag2 & flag4;
		if (obj2 == null)
		{
			int num = 1 << (int)mode;
			if ((num & 0x2C) != 0)
			{
				goto IL_0096;
			}
		}
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		if (raceInfo != null)
		{
			RaceType raceType = raceInfo.<RaceType>k__BackingField;
			bool flag5 = raceType < (RaceType)16;
			bool flag6 = !flag5;
			object obj3 = raceType - 16;
			bool flag7 = obj3 == null;
			bool flag8 = !flag7;
			object obj4 = flag6 & flag8;
			if (obj4 == null)
			{
				int num2 = 1 << (int)raceType;
				if ((num2 & 0x100E0) != 0)
				{
					return GetRaceDynamicCameraSaveDataSetting();
				}
			}
		}
		goto IL_0096;
		IL_0096:
		return false;
	}

	public static bool GetRaceDynamicCameraSaveDataSetting()
	{
		TempData instance = Singleton<TempData>._instance;
		RaceTempData raceData = instance.RaceData;
		if (raceData.get_IsSpecialUnlockRace())
		{
			return false;
		}
		SaveDataManager instance2 = MonoSingleton<SaveDataManager>.get_Instance();
		ApplicationSettingSaveLoader applicationSettingSaveLoder = instance2._applicationSettingSaveLoder;
		return applicationSettingSaveLoder.get_IsTryRaceDynamicCamera();
	}

	public static bool IsPlayingDynamicCamera()
	{
		if (MonoSingleton<RaceCameraManager>.HasInstance())
		{
			RaceCameraManager instance = MonoSingleton<RaceCameraManager>.get_Instance();
			return instance.IsPlayingDynamicCamera();
		}
		return false;
	}

	public static bool IsDynamicCameraSetting()
	{
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		if (raceInfo != null)
		{
			int bootMode;
			if (MonoSingleton<RaceManager>.HasInstance())
			{
				RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
				Mode raceBootMode = instance.get_RaceBootMode();
				bootMode = (int)raceBootMode;
			}
			else
			{
				bootMode = 1;
			}
			TempData instance2 = Singleton<TempData>._instance;
			RaceTempData raceData = instance2.RaceData;
			if (raceData.<IsRaceDynamicCamera>k__BackingField || GetRaceDynamicCameraSettingData((Mode)bootMode))
			{
				int num = raceInfo.<OverridePlayerHorseIndex>k__BackingField;
				int num2 = num + 1;
				bool flag = num2 == 0;
				return !flag;
			}
		}
		return false;
	}

	public static bool IsNotPlayerHorseDynamicCameraSetting()
	{
		int num;
		if (!IsDynamicCameraSetting())
		{
			num = 0;
		}
		else
		{
			RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
			int num2 = raceInfo.<OverridePlayerHorseIndex>k__BackingField;
			if (num2 + 1 == 0)
			{
				int playerHorseIndex = raceInfo.get_PlayerHorseIndex();
				num2 = playerHorseIndex;
			}
			HorseData[] array = raceInfo.<RaceHorse>k__BackingField;
			HorseData horseData = array[num2];
			bool isMyData = horseData.get_IsMyData();
			RaceType raceType = raceInfo.<RaceType>k__BackingField;
			bool flag = raceType != (RaceType)7;
			bool flag2 = isMyData;
			if (!flag)
			{
				HorseData[] array2 = raceInfo.<RaceHorse>k__BackingField;
				HorseData horseData2 = array2[num2];
				bool isTeamAce = horseData2.get_IsTeamAce();
				flag2 = isMyData & isTeamAce;
			}
			num = (flag2 ? 1 : 0) ^ 1;
		}
		return (byte)(num & 1) != 0;
	}

	public static bool IsNotPlayerTeamHorseDynamicCameraSetting()
	{
		int num;
		if (!IsDynamicCameraSetting())
		{
			num = 0;
		}
		else
		{
			RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
			HorseData[] array = raceInfo.<RaceHorse>k__BackingField;
			int num2 = raceInfo.<OverridePlayerHorseIndex>k__BackingField;
			HorseData horseData = array[num2];
			bool isMyData = horseData.get_IsMyData();
			num = (isMyData ? 1 : 0) ^ 1;
		}
		return (byte)(num & 1) != 0;
	}

	public static void SortRaceHorseDataAsc(RaceHorseData[] raceHorseDataArray)
	{
		Comparison<RaceHorseData> comparison = <>c.static_8;
		if (comparison == null)
		{
			object obj = <>c.<>9;
			comparison = (<>c.static_8 = ((<>c)obj).<SortRaceHorseDataAsc>b__10_0);
		}
		Array.Sort(raceHorseDataArray, comparison);
	}

	public static BgSeason GetSeason(int raceInstanceId)
	{
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterRaceInstance masterRaceInstance = instance.<masterRaceInstance>k__BackingField;
		RaceInstance raceInstance = masterRaceInstance.Get(raceInstanceId);
		if (raceInstance != null && raceInstance.Date != 0)
		{
			System.DateTime date = raceInstance.GetDate();
			return TimeUtil.GetSeasonForRace(date);
		}
		return BgSeason.Spring;
	}

	public static HorseLength GetHorseLengthByOrder(int order)
	{
		if (order != 0 && MonoSingleton<RaceManager>.HasInstance())
		{
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			int horseIndexByFinishOrder = instance.GetHorseIndexByFinishOrder(order);
			RaceManager instance2 = MonoSingleton<RaceManager>.get_Instance();
			IHorseRaceInfo horseInfo = instance2.GetHorseInfo(horseIndexByFinishOrder);
			float finishTimeDiffFromPrevHorse = horseInfo.get_FinishTimeDiffFromPrevHorse();
			float diffTime = default;
			return StandaloneSimulator.RaceUtil.GetHorseLengthByDiffTime(diffTime);
		}
		return HorseLength.Nose;
	}

	public static int HorseIndex2CharaId(int horseIndex)
	{
		//IL_00d0: Expected I4, but got I8
		int num = (int)(horseIndex & 0x80000000L);
		bool flag = num == 0;
		bool flag2 = !flag;
		int result = 0;
		if (!flag2)
		{
			RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
			bool flag3 = raceInfo == null;
			result = 0;
			if (!flag3)
			{
				HorseData[] array = raceInfo.<RaceHorse>k__BackingField;
				int num2 = array.Length;
				if (num2 > horseIndex)
				{
					HorseData[] array2 = raceInfo.<RaceHorse>k__BackingField;
					HorseData horseData = array2[horseIndex];
					result = horseData.charaId;
				}
				else
				{
					result = 0;
				}
			}
		}
		return result;
	}

	private static int GetFinishTimeAccuracy(int decimalPlace)
	{
		if (decimalPlace == 2)
		{
			return 100;
		}
		return 10;
	}

	private static void CalcFinishTimeForUI(float finishTime, int decimalPlace, out int retMinute, out int retSecond, out int retMiliSecond)
	{
		//IL_006c: Expected I4, but got I8
		int num = ScaleAndRoundFinishTime(finishTime, decimalPlace);
		int num2 = ((decimalPlace != 2) ? 10 : 100);
		int num3 = num / num2;
		int num4 = (int)(num3 * 2290649225L);
		int num5 = num4 >> 32;
		int num6 = num5 + num3;
		int num7 = num6 >> 5;
		int num8 = num6 >> 31;
		int num9 = num7 + num8;
		int num10 = num3 * num2;
		int value = num - num10;
		int num11 = num9 * 60;
		int value2 = num3 - num11;
		retMinute.m_value = num9;
		retSecond.m_value = value2;
		retMiliSecond.m_value = value;
	}

	public static int ScaleAndRoundFinishTime(float finishTime, int decimalPlace)
	{
		//IL_005b: Expected I4, but got F4
		//IL_004e: Expected I4, but got I8
		int num = ((decimalPlace != 2) ? 10 : 100);
		float num2 = (float)num * finishTime;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FRINTM not yet implemented.\"");
		object obj = default;
		if ((nint)obj == 2139095040)
		{
			return int.MinValue;
		}
		return (int)num2;
	}

	public static string GetFinishTimeString(float finishTime, string format, int decimalPlace)
	{
		int num = ScaleAndRoundFinishTime(finishTime, decimalPlace);
		if (decimalPlace == 2)
		{
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		object arg = default;
		object arg2 = default;
		object arg3 = default;
		return TextUtil.Format(format, arg, arg2, arg3);
	}

	public static bool IsGateInFocusTarget(int popularity, bool isPlayer, bool isBoss)
	{
		//IL_01cc: Expected Obj, but got I4
		bool flag = !isPlayer;
		bool flag2 = !flag;
		bool result = true;
		if (!flag2)
		{
			bool flag3 = !isBoss;
			bool flag4 = !flag3;
			result = true;
			if (!flag4)
			{
				RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
				if (raceInfo.<IsExistPlayerRace>k__BackingField)
				{
					RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
					IHorseRaceInfo playerHorseInfo = instance.GetPlayerHorseInfo();
					int popularity2 = playerHorseInfo.get_Popularity();
					int num = popularity2 - 1;
					bool flag5 = num < 0;
					bool flag6 = num == 0;
					int num2 = popularity2 ^ 1;
					int num3 = popularity2 ^ num;
					int num4 = num2 & num3;
					bool flag7 = num4 < 0;
					bool flag8 = flag5 == flag7;
					bool flag9 = !flag8;
					object obj = flag9 | flag6;
					object obj2 = ~obj;
					int num5 = ((obj2 != null) ? 1 : (1 + 1));
					int num6 = num5 - popularity;
					bool flag10 = num6 < 0;
					int num7 = num5 ^ popularity;
					int num8 = num5 ^ num6;
					int num9 = num7 & num8;
					bool flag11 = num9 < 0;
					bool flag12 = flag10 == flag11;
					result = flag12;
				}
				else
				{
					int num10 = popularity - 3;
					bool flag13 = num10 < 0;
					int num11 = popularity ^ 3;
					int num12 = popularity ^ num10;
					int num13 = num11 & num12;
					bool flag14 = num13 < 0;
					bool flag15 = flag13 == flag14;
					bool flag16 = !flag15;
					result = flag16;
				}
			}
		}
		return result;
	}

	private static int _GetPopularityHorseOrReserveHorse(int popurality, int reservePopurality)
	{
		//IL_0017: Expected I4, but got I8
		//IL_00d0: Expected I4, but got I8
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		int num2;
		if ((int)(popurality & 0x80000000L) == 0)
		{
			int[] array = raceInfo.<HorseIndexByPopularity>k__BackingField;
			int num = array.Length;
			if (num > popurality)
			{
				num2 = array[popurality];
				int playerHorseIndex = raceInfo.get_PlayerHorseIndex();
				if (num2 != playerHorseIndex)
				{
					goto IL_015a;
				}
				if ((int)(reservePopurality & 0x80000000L) == 0)
				{
					int num3 = array.Length;
					if (num3 > reservePopurality)
					{
						num2 = array[reservePopurality];
						goto IL_015a;
					}
				}
			}
		}
		num2 = 0;
		goto IL_015a;
		IL_015a:
		return num2;
	}

	public static int GetGateCamera1stFocusHorseIndex()
	{
		//IL_01ef: Expected I4, but got Obj
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		RaceType raceType = raceInfo.<RaceType>k__BackingField;
		int result;
		if (raceType != (RaceType)12)
		{
			RaceType raceType2 = raceInfo.<RaceType>k__BackingField;
			if (raceType2 != (RaceType)13)
			{
				if (raceInfo.<IsExistPlayerRace>k__BackingField)
				{
					return _GetPopularityHorseOrReserveHorse(0, 2);
				}
				int[] array = raceInfo.<HorseIndexByPopularity>k__BackingField;
				int num = array.Length;
				if (num >= 3)
				{
					int[] array2 = raceInfo.<HorseIndexByPopularity>k__BackingField;
					result = array2[2];
				}
				else
				{
					result = 0;
				}
				goto IL_01b4;
			}
		}
		RaceInfo raceInfo2 = RaceManager.<RaceInfo>k__BackingField;
		IEnumerable<HorseData> source = raceInfo2.<RaceHorse>k__BackingField;
		Func<, > func = <>c.static_10;
		if (func == null)
		{
			object obj = <>c.<>9;
			func = (Func<, >)(object)(<>c.static_10 = ((<>c)obj).<GetGateCamera1stFocusHorseIndex>b__23_0);
		}
		object obj2 = Enumerable.FirstOrDefault(source, func);
		bool flag = obj2 == null;
		result = (int)obj2;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ X0_v11 (System.Object)+10]");
			result = 0;
		}
		goto IL_01b4;
		IL_01b4:
		return result;
	}

	public static int GetGateCamera2ndFocusHorseIndex()
	{
		//IL_01ed: Expected I4, but got Obj
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		RaceType raceType = raceInfo.<RaceType>k__BackingField;
		int result;
		if (raceType != (RaceType)12)
		{
			RaceType raceType2 = raceInfo.<RaceType>k__BackingField;
			if (raceType2 != (RaceType)13)
			{
				if (raceInfo.<IsExistPlayerRace>k__BackingField)
				{
					return _GetPopularityHorseOrReserveHorse(1, 2);
				}
				int[] array = raceInfo.<HorseIndexByPopularity>k__BackingField;
				int num = array.Length;
				if (num >= 2)
				{
					int[] array2 = raceInfo.<HorseIndexByPopularity>k__BackingField;
					result = array2[1];
				}
				else
				{
					result = 0;
				}
				goto IL_01b2;
			}
		}
		RaceInfo raceInfo2 = RaceManager.<RaceInfo>k__BackingField;
		IEnumerable<HorseData> source = raceInfo2.<RaceHorse>k__BackingField;
		Func<, > func = <>c.static_18;
		if (func == null)
		{
			object obj = <>c.<>9;
			func = (Func<, >)(object)(<>c.static_18 = ((<>c)obj).<GetGateCamera2ndFocusHorseIndex>b__24_0);
		}
		object obj2 = Enumerable.FirstOrDefault(source, func);
		bool flag = obj2 == null;
		result = (int)obj2;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ X0_v11 (System.Object)+10]");
			result = 0;
		}
		goto IL_01b2;
		IL_01b2:
		return result;
	}

	public static int GetGateCamera3rdFocusHorseIndex()
	{
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		if (raceInfo.<IsExistPlayerRace>k__BackingField)
		{
			return raceInfo.get_PlayerHorseIndex();
		}
		int[] array = raceInfo.<HorseIndexByPopularity>k__BackingField;
		return array[0];
	}

	public static int GetCullingLayer()
	{
		int cullingLayer = GraphicSettings.GetCullingLayer((LayerIndex)2);
		int cullingLayer2 = GraphicSettings.GetCullingLayer((LayerIndex)1);
		int cullingLayer3 = GraphicSettings.GetCullingLayer((LayerIndex)3);
		int num = cullingLayer2 | cullingLayer;
		return num | cullingLayer3;
	}

	public static int GetCullingLayerStoryRace()
	{
		int cullingLayer = GraphicSettings.GetCullingLayer((LayerIndex)2);
		int cullingLayer2 = GraphicSettings.GetCullingLayer((LayerIndex)1);
		int cullingLayer3 = GraphicSettings.GetCullingLayer((LayerIndex)3);
		int cullingLayer4 = GraphicSettings.GetCullingLayer((LayerIndex)13);
		int num = cullingLayer2 | cullingLayer;
		int num2 = num | cullingLayer3;
		return num2 | cullingLayer4;
	}

	public static float GetDefaultSkipToDistance()
	{
		//IL_001d: Expected F4, but got I4
		return RaceManager.<RaceInfo>k__BackingField?.get_PhaseEndStartDistance() ?? 1.128792E+09f;
	}

	public static bool CalcFinalCornerDistance(out float startDistance, out float endDistance)
	{
		startDistance.m_value = 0f;
		endDistance.m_value = 0f;
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		CourseParam[] courseEventCorner = instance.GetCourseEventCorner();
		if (courseEventCorner != null)
		{
			int num = courseEventCorner.Length;
			int num2 = num - 1;
			if (num >= 1)
			{
				do
				{
					CourseParam courseParam = courseEventCorner[num2];
					int[] values = courseParam._values;
					int num3 = values.Length;
					if (num3 >= 2)
					{
						RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
						int courseDistanceWithRunUp = raceInfo.GetCourseDistanceWithRunUp();
						int[] values2 = courseParam._values;
						float distance = courseParam._distance;
						int cornerNo = values2[0];
						float remainDistance = (float)courseDistanceWithRunUp - distance;
						if (StandaloneSimulator.RaceUtil.IsFinalCorner(remainDistance, cornerNo))
						{
							return StandaloneSimulator.RaceUtil.GetCornerDistance(courseParam, out startDistance, out endDistance);
						}
					}
					num2--;
				}
				while (num2 >= 1);
			}
		}
		return false;
	}

	public unsafe static void InitFinishInfo(RaceSimulateData simData, out int[] finishOrders, out float[] finishTimes, out float[] finishTimeRawArray, out float[] finishDiffTimes)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Ref, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Ref, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Ref, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Ref, but got Unknown
		int horseDataNum = simData.GetHorseDataNum();
		int[] array = new int[horseDataNum];
		ref int[] reference = ref *(int[]*)array;
		float[] array2 = new float[horseDataNum];
		ref float[] reference2 = ref *(float[]*)array2;
		float[] array3 = new float[horseDataNum];
		ref float[] reference3 = ref *(float[]*)array3;
		float[] array4 = new float[horseDataNum];
		ref float[] reference4 = ref *(float[]*)array4;
		if (horseDataNum >= 1)
		{
			int num = 32;
			int num2 = 0;
			do
			{
				int[] array5 = finishOrders;
				float[] array6 = finishTimes;
				float[] array7 = finishTimeRawArray;
				float[] array8 = finishDiffTimes;
				simData.GetResult(num2, out *(int*)(array5 + num), out *(float*)(array6 + num), out *(float*)(array7 + num), out *(float*)(array8 + num));
				num2++;
				num += 4;
			}
			while (horseDataNum != num2);
		}
	}

	public unsafe static void InitHorseIndexByFinishOrder(int[] finishOrderArray, out int[] horseIndexByFinishOrder)
	{
		//IL_00d4: Expected Obj, but got I4
		int num = finishOrderArray.Length;
		int[] array = new int[num];
		ref int[] reference = ref *(int[]*)array;
		int num2 = array.Length;
		if (num2 >= 1)
		{
			int num3 = 0;
			int num5;
			do
			{
				int num4 = Array.IndexOf<int>(finishOrderArray, num3);
				int[] array2 = horseIndexByFinishOrder;
				num5 = array2.Length;
				num3++;
				int num6 = ~num4;
				int num7 = num4 & num6;
				array2[num3] = num7;
			}
			while (num3 < num5);
		}
	}

	public static void CalcWorldTransform(float distance, float laneDistance, out Vector3 posLaneOrigin, out Vector3 posWorld, out Quaternion rot)
	{
		//IL_003a: Expected VT, but got F4
		//IL_006e: Expected VT, but got F4
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		instance.GetLaneTransform(distance, out posLaneOrigin, out rot);
		float num = StandaloneSimulator.RaceUtil.CalcWorldPosXFromLane(laneDistance);
		Quaternion quaternion = (Quaternion)rot.x;
		float z = rot.z;
		float x = posLaneOrigin.x;
		float z2 = posLaneOrigin.z;
		Vector3 vector = quaternion * (Vector3)num;
		float z3 = z2 + z;
		float x2 = x + (float)quaternion;
		posWorld.x = x2;
		posWorld.z = z3;
	}

	public static void RegisterCharaModelAssets(DownloadPathRegister register, List<int> cardIds)
	{
		if (cardIds == null)
		{
			List<int> distinctCardIdListFromTrainedCharaList = GetDistinctCardIdListFromTrainedCharaList();
		}
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkDressData workDressData = instance.<DressData>k__BackingField;
		Dictionary<int, DressData> dataDic = workDressData._dataDic;
		global::KeyCollection<int, DressData> keys = dataDic.get_Keys();
		object obj = Enumerable.ToArray((IEnumerable<int>)(object)keys);
		MasterDataManager instance2 = Singleton<MasterDataManager>._instance;
		MasterDressData masterDressData = instance2.<masterDressData>k__BackingField;
		Dictionary<int, DressData> dictionary = masterDressData.get_dictionary();
		global::ValueCollection<int, DressData> values = dictionary.get_Values();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @AC2662C");
	}

	public static CharacterBuildInfo CreateCharacterBuildInfo(int cardId, int charaId, int dressId, int zekkenNo)
	{
		//IL_0066: Expected I4, but got I8
		//IL_0017: Expected I4, but got F8
		EditableCharacterBuildInfo editableCharacterBuildInfo = new EditableCharacterBuildInfo(cardId, charaId, dressId, ControllerType.Race, zekkenNo, 0, -1, 0, isUseDressDataHeadModelSubId: true, isEnableModelCache: true, 0, isReuseCharaObjectEnabled: false);
		((CharacterBuildInfo)editableCharacterBuildInfo)._zekkenColor = ZekkenColor.DeepBlue;
		editableCharacterBuildInfo.Rebuild();
		return editableCharacterBuildInfo;
	}

	public static List<int> GetDistinctCardIdListFromTrainedCharaList()
	{
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkTrainedCharaData workTrainedCharaData = instance.<TrainedCharaData>k__BackingField;
		IEnumerable<TrainedCharaData> source = (IEnumerable<TrainedCharaData>)workTrainedCharaData.<List>k__BackingField;
		Func<TrainedCharaData, int> func = <>c.static_30;
		if (func == null)
		{
			object obj = <>c.<>9;
			func = (<>c.static_30 = ((<>c)obj).<GetDistinctCardIdListFromTrainedCharaList>b__35_0);
		}
		IEnumerable<TrainedCharaData> source2 = Enumerable.Select(source, func);
		IEnumerable<int> source3 = Enumerable.Distinct((IEnumerable<int>)source2);
		return Enumerable.ToList(source3);
	}

	public static RaceRewardInfoSingle GetRewardInfoSingle(CharaRaceReward responseReward, SingleModeChara afterPlayer)
	{
		//IL_0301: Expected I8, but got I4
		//IL_031b: Expected I, but got Obj
		RaceReplayCheckInfo raceReplayCheckInfo = new RaceReplayCheckInfo();
		RaceRewardSetData[] array = (raceReplayCheckInfo.RewardSetArray = new RaceRewardSetData[1]);
		RaceRewardSetData raceRewardSetData = new RaceRewardSetData();
		global::RaceRewardData[] race_reward = responseReward.race_reward;
		raceRewardSetData.reward_list = race_reward;
		array[0] = raceRewardSetData;
		RaceRewardSetData[] array2 = (raceReplayCheckInfo.RewardPlusBonusSetArray = new RaceRewardSetData[1]);
		RaceRewardSetData raceRewardSetData2 = new RaceRewardSetData();
		global::RaceRewardData[] race_reward_plus_bonus = responseReward.race_reward_plus_bonus;
		raceRewardSetData2.reward_list = race_reward_plus_bonus;
		array2[0] = raceRewardSetData2;
		RaceRewardSetData[] array3 = (raceReplayCheckInfo.BonusRewardSetArray = new RaceRewardSetData[1]);
		RaceRewardSetData raceRewardSetData3 = new RaceRewardSetData();
		global::RaceRewardData[] race_reward_bonus = responseReward.race_reward_bonus;
		raceRewardSetData3.reward_list = race_reward_bonus;
		array3[0] = raceRewardSetData3;
		RaceRewardSetData[] array4 = (raceReplayCheckInfo.BonusRewardWinSetArray = new RaceRewardSetData[1]);
		RaceRewardSetData raceRewardSetData4 = new RaceRewardSetData();
		global::RaceRewardData[] race_reward_bonus_win = responseReward.race_reward_bonus_win;
		raceRewardSetData4.reward_list = race_reward_bonus_win;
		array4[0] = raceRewardSetData4;
		int num = responseReward.race_reward_limit?.Length ?? 0;
		RaceRewardSetData[] array5 = (raceReplayCheckInfo.LimitRewardSetArray = new RaceRewardSetData[1]);
		RaceRewardSetData raceRewardSetData5 = new RaceRewardSetData();
		global::RaceRewardData[] reward_list = (global::RaceRewardData[])(object)new RaceRewardData[num];
		raceRewardSetData5.reward_list = reward_list;
		array5[0] = raceRewardSetData5;
		int[] limitRewardRestNumArray = new int[num];
		RaceRewardSetData[] limitRewardSetArray = raceReplayCheckInfo.LimitRewardSetArray;
		raceReplayCheckInfo.LimitRewardRestNumArray = limitRewardRestNumArray;
		RaceRewardSetData raceRewardSetData6 = limitRewardSetArray[0];
		bool flag = num < 1;
		int num2 = num;
		if (!flag)
		{
			global::RaceRewardData[] reward_list2 = raceRewardSetData6.reward_list;
			int num3 = 0;
			object obj = default;
			bool flag2;
			do
			{
				RaceRewardData raceRewardData = new RaceRewardData();
				RaceRewardLimitData[] race_reward_limit = responseReward.race_reward_limit;
				RaceRewardLimitData raceRewardLimitData = race_reward_limit[num3];
				int item_type = raceRewardLimitData.item_type;
				raceRewardData.item_type = item_type;
				long item_num = raceRewardLimitData.item_num;
				raceRewardData.item_num = item_num;
				nint num4 = (nint)reward_list2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v500 @ X8_v69 (Il2CppClass<RaceRewardData[]>)+40]");
				num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B70");
				if (obj != null)
				{
					reward_list2[num3] = (global::RaceRewardData)(object)raceRewardData;
					RaceRewardLimitData[] race_reward_limit2 = responseReward.race_reward_limit;
					RaceRewardLimitData raceRewardLimitData2 = race_reward_limit2[num3];
					int[] limitRewardRestNumArray2 = raceReplayCheckInfo.LimitRewardRestNumArray;
					int rest_count = raceRewardLimitData2.rest_count;
					int num5 = num3 + 1;
					limitRewardRestNumArray2[num3] = rest_count;
					flag2 = num != num5;
					num3 = num5;
					continue;
				}
				throw new ArrayTypeMismatchException();
			}
			while (flag2);
		}
		RaceRewardSetData[] rewardSetArray = raceReplayCheckInfo.RewardSetArray;
		int num6 = rewardSetArray.Length;
		if (num6 >= 1)
		{
			int num7 = 0;
			int num8;
			do
			{
				RaceRewardSetData raceRewardSetData7 = rewardSetArray[num7];
				RaceRewardData[] reward_list3 = (RaceRewardData[])(object)raceRewardSetData7.reward_list;
				if (!IsItemNumLimit(reward_list3))
				{
					num8 = rewardSetArray.Length;
					num7++;
					continue;
				}
				raceReplayCheckInfo.IsItemNumLimit = true;
				break;
			}
			while (num7 < num8);
		}
		RaceRewardSetData[] rewardPlusBonusSetArray = raceReplayCheckInfo.RewardPlusBonusSetArray;
		int num9 = rewardPlusBonusSetArray.Length;
		if (num9 >= 1)
		{
			int num10 = 0;
			int num11;
			do
			{
				RaceRewardSetData raceRewardSetData8 = rewardPlusBonusSetArray[num10];
				RaceRewardData[] reward_list4 = (RaceRewardData[])(object)raceRewardSetData8.reward_list;
				if (!IsItemNumLimit(reward_list4))
				{
					num11 = rewardPlusBonusSetArray.Length;
					num10++;
					continue;
				}
				raceReplayCheckInfo.IsItemNumLimit = true;
				break;
			}
			while (num10 < num11);
		}
		RaceRewardSetData[] bonusRewardSetArray = raceReplayCheckInfo.BonusRewardSetArray;
		int num12 = bonusRewardSetArray.Length;
		if (num12 >= 1)
		{
			int num13 = 0;
			int num14;
			do
			{
				RaceRewardSetData raceRewardSetData9 = bonusRewardSetArray[num13];
				RaceRewardData[] reward_list5 = (RaceRewardData[])(object)raceRewardSetData9.reward_list;
				if (!IsItemNumLimit(reward_list5))
				{
					num14 = bonusRewardSetArray.Length;
					num13++;
					continue;
				}
				raceReplayCheckInfo.IsItemNumLimit = true;
				break;
			}
			while (num13 < num14);
		}
		RaceRewardSetData[] bonusRewardWinSetArray = raceReplayCheckInfo.BonusRewardWinSetArray;
		int num15 = bonusRewardWinSetArray.Length;
		if (num15 >= 1)
		{
			int num16 = 0;
			int num17;
			do
			{
				RaceRewardSetData raceRewardSetData10 = bonusRewardWinSetArray[num16];
				RaceRewardData[] reward_list6 = (RaceRewardData[])(object)raceRewardSetData10.reward_list;
				if (!IsItemNumLimit(reward_list6))
				{
					num17 = bonusRewardWinSetArray.Length;
					num16++;
					continue;
				}
				raceReplayCheckInfo.IsItemNumLimit = true;
				break;
			}
			while (num16 < num17);
		}
		RaceRewardSetData[] limitRewardSetArray2 = raceReplayCheckInfo.LimitRewardSetArray;
		int num18 = limitRewardSetArray2.Length;
		if (num18 >= 1)
		{
			int num19 = 0;
			int num20;
			do
			{
				RaceRewardSetData raceRewardSetData11 = limitRewardSetArray2[num19];
				RaceRewardData[] reward_list7 = (RaceRewardData[])(object)raceRewardSetData11.reward_list;
				if (!IsItemNumLimit(reward_list7))
				{
					num20 = limitRewardSetArray2.Length;
					num19++;
					continue;
				}
				raceReplayCheckInfo.IsItemNumLimit = true;
				break;
			}
			while (num19 < num20);
		}
		RaceRewardInfoSingle raceRewardInfoSingle = new RaceRewardInfoSingle();
		raceRewardInfoSingle.reward = raceReplayCheckInfo;
		int gained_fans = responseReward.gained_fans;
		raceRewardInfoSingle.RaceAfterPlayer = afterPlayer;
		raceRewardInfoSingle.RaceGainedFanCount = gained_fans;
		return raceRewardInfoSingle;
	}

	public static SkillData[] SkillId2SkillData(int[] skillIdArray)
	{
		Func<int, SkillData> func = <>c.static_38;
		if (func == null)
		{
			object obj = <>c.<>9;
			func = (<>c.static_38 = ((<>c)obj).<SkillId2SkillData>b__37_0);
		}
		IEnumerable<int> source = Enumerable.Select(skillIdArray, func);
		return (SkillData[])Enumerable.ToArray((IEnumerable<SkillData>)source);
	}

	public static bool CheckRunningAlone(IHorseRaceInfo horse)
	{
		int curOrderDownCountDistance = horse.get_CurOrderDownCountDistance1();
		if (curOrderDownCountDistance <= 0)
		{
			int curOrderUpCountDistance = horse.get_CurOrderUpCountDistance1();
			if (curOrderUpCountDistance <= 0)
			{
				int finishOrder = horse.get_FinishOrder();
				int num = finishOrder - 1;
				bool flag = num < 0;
				int num2 = finishOrder ^ 1;
				int num3 = finishOrder ^ num;
				int num4 = num2 & num3;
				bool flag2 = num4 < 0;
				bool flag3 = flag == flag2;
				return !flag3;
			}
		}
		return false;
	}

	public static RunningStyle GetRecommendRunningStyle(int oikomi, int sashi, int senko, int nige)
	{
		int num = oikomi - sashi;
		bool flag = num < 0;
		int num2 = oikomi ^ sashi;
		int num3 = oikomi ^ num;
		int num4 = num2 & num3;
		bool flag2 = num4 < 0;
		int num5 = ((flag == flag2) ? oikomi : sashi);
		int result = ((oikomi < sashi) ? 3 : (3 + 1));
		int num6 = num5 - senko;
		bool flag3 = num6 < 0;
		int num7 = num5 ^ senko;
		int num8 = num5 ^ num6;
		int num9 = num7 & num8;
		bool flag4 = num9 < 0;
		if (flag3 != flag4)
		{
			result = 2;
		}
		int num10 = ((flag3 == flag4) ? num5 : senko);
		if (num10 >= nige)
		{
			return (RunningStyle)result;
		}
		return (RunningStyle)1;
	}

	public static RunningStyle GetRecommendRunningStyle(TrainedCharaData charaData)
	{
		//IL_0050: Expected Obj, but got I4
		//IL_006c: Expected Obj, but got I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_016f: Expected Obj, but got I4
		//IL_018b: Expected Obj, but got I4
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected Obj, but got Unknown
		ProperGrade properRunningStyleOikomi = charaData.get_ProperRunningStyleOikomi();
		ProperGrade properRunningStyleSashi = charaData.get_ProperRunningStyleSashi();
		ProperGrade properRunningStyleSenko = charaData.get_ProperRunningStyleSenko();
		ProperGrade properRunningStyleNige = charaData.get_ProperRunningStyleNige();
		object obj = properRunningStyleOikomi - properRunningStyleSashi;
		bool flag = (nint)obj < 0;
		object obj2 = properRunningStyleOikomi ^ properRunningStyleSashi;
		object obj3 = properRunningStyleOikomi ^ obj;
		object obj4 = obj2 & obj3;
		bool flag2 = (nint)obj4 < 0;
		ProperGrade properGrade = ((flag == flag2) ? properRunningStyleOikomi : properRunningStyleSashi);
		int result = ((properRunningStyleOikomi < properRunningStyleSashi) ? 3 : (3 + 1));
		object obj5 = properGrade - properRunningStyleSenko;
		bool flag3 = (nint)obj5 < 0;
		object obj6 = properGrade ^ properRunningStyleSenko;
		object obj7 = properGrade ^ obj5;
		object obj8 = obj6 & obj7;
		bool flag4 = (nint)obj8 < 0;
		if (flag3 != flag4)
		{
			result = 2;
		}
		ProperGrade properGrade2 = ((flag3 == flag4) ? properGrade : properRunningStyleSenko);
		if (properGrade2 >= properRunningStyleNige)
		{
			return (RunningStyle)result;
		}
		return (RunningStyle)1;
	}

	public static Grade GetGrade(int raceInstanceId)
	{
		//IL_0053: Expected I4, but got Obj
		//IL_00c1: Expected I4, but got Obj
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterRaceInstance masterRaceInstance = instance.<masterRaceInstance>k__BackingField;
		RaceInstance raceInstance = masterRaceInstance.Get(raceInstanceId);
		bool flag = raceInstance == null;
		Grade result = (Grade)raceInstance;
		if (!flag)
		{
			int raceId = raceInstance.RaceId;
			MasterDataManager instance2 = Singleton<MasterDataManager>._instance;
			MasterRace masterRace = instance2.<masterRace>k__BackingField;
			Race race = masterRace.Get(raceId);
			bool flag2 = race == null;
			result = (Grade)race;
			if (!flag2)
			{
				result = (Grade)race.Grade;
			}
		}
		return result;
	}

	public static bool IsExGradeRace(RaceType raceType, Grade grade, RaceGroup raceGroup)
	{
		//IL_0350: Expected VT, but got I4
		//IL_003b: Expected Obj, but got I4
		//IL_0062: Expected Obj, but got I4
		//IL_007e: Expected Obj, but got I4
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected I4, but got Unknown
		//IL_01e0: Expected Obj, but got I4
		//IL_02e9: Expected Obj, but got I4
		Grade? grade2 = grade;
		bool result;
		if (!IsNotDispGrade(raceType, (Grade?)(object)0))
		{
			bool flag = raceType < (RaceType)17;
			bool flag2 = !flag;
			object obj = raceType - 17;
			bool flag3 = obj == null;
			bool flag4 = !flag3;
			object obj2 = flag2 & flag4;
			if (obj2 == null)
			{
				object obj3 = 1 << (int)raceType;
				int num = obj3 & 0x33C20;
				bool flag5 = num == 0;
				result = true;
				if (!flag5)
				{
					goto IL_00b2;
				}
				if (raceType == (RaceType)6)
				{
					if (SingleModeUtils.IsExGradeSingleModeRace(grade, raceGroup) || RoomMatchUtil.IsTrainersCup(raceType, grade, raceGroup))
					{
						goto IL_0184;
					}
					goto IL_01fc;
				}
			}
			if (RoomMatchUtil.IsTrainersCup(raceType, grade, raceGroup))
			{
				goto IL_0184;
			}
			if (raceType == (RaceType)9)
			{
				if (raceGroup == RaceGroup.PracticeRecommend)
				{
					object obj4 = grade - 999;
					bool flag6 = obj4 == null;
					result = flag6;
				}
				else
				{
					RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
					Grade grade3 = raceInfo.get_Grade();
					object obj5 = grade3 - 100;
					bool flag7 = obj5 == null;
					bool flag8 = !flag7;
					result = flag8;
				}
				goto IL_00b2;
			}
			goto IL_01fc;
		}
		goto IL_0005;
		IL_01fc:
		if (raceGroup <= RaceGroup.Champions)
		{
			if (raceGroup == RaceGroup.StoryCondition)
			{
				goto IL_0184;
			}
			if (raceGroup != RaceGroup.Practice)
			{
				result = false;
				goto IL_00b2;
			}
		}
		else
		{
			if (raceGroup == RaceGroup.PracticeRecommend)
			{
				if (grade != Grade.Ex)
				{
					goto IL_0005;
				}
				goto IL_0184;
			}
			bool flag9 = raceGroup != RaceGroup.RoomMatch;
			result = false;
			if (flag9)
			{
				goto IL_00b2;
			}
		}
		if (grade == Grade.Grade1)
		{
			goto IL_0005;
		}
		goto IL_0184;
		IL_0005:
		result = false;
		goto IL_00b2;
		IL_00b2:
		return result;
		IL_0184:
		result = true;
		goto IL_00b2;
	}

	public static bool IsExGradeRaceWithGradeAndGroup(Grade grade, RaceGroup group)
	{
		//IL_00db: Expected Obj, but got I4
		//IL_00a8: Expected Obj, but got I4
		switch (group)
		{
		default:
			return false;
		case RaceGroup.Practice:
		case RaceGroup.RoomMatch:
		{
			object obj2 = grade - 100;
			bool flag = obj2 == null;
			return !flag;
		}
		case RaceGroup.StoryCondition:
			return true;
		case RaceGroup.PracticeRecommend:
		{
			object obj = grade - 999;
			return obj == null;
		}
		}
	}

	public static bool IsExGradeRaceType(RaceType raceType)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_005d: Expected Obj, but got I4
		object obj = raceType - 5;
		bool flag = (nint)obj < 12;
		bool flag2 = !flag;
		object obj2 = obj - 12;
		bool flag3 = obj2 == null;
		bool flag4 = !flag3;
		object obj3 = flag2 & flag4;
		if (obj3 == null)
		{
			int num = 6625 >> (int)obj;
			return (byte)(num & 1) != 0;
		}
		return false;
	}

	public static bool IsNotDispGrade(RaceType raceType, Grade? grade)
	{
		//IL_008e: Expected Obj, but got I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		Grade? grade2 = grade;
		if (raceType == (RaceType)6)
		{
			object obj = (Nullable)grade & 0xFF;
			if (obj != null)
			{
				Grade value = grade2.get_Value();
				if (!IsNotDispGradeSingle(value))
				{
					goto IL_0080;
				}
				goto IL_00ca;
			}
		}
		if (raceType != (RaceType)14)
		{
			goto IL_0080;
		}
		goto IL_00ca;
		IL_00ca:
		return true;
		IL_0080:
		object obj2 = raceType - 7;
		return obj2 == null;
	}

	public static Sprite GetTicketIcon(RaceType raceType)
	{
		//IL_005a: Expected Obj, but got I4
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_00a9: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected I4, but got Unknown
		RaceType raceType2 = default;
		object obj = raceType2 - 10;
		bool flag = (nint)obj < 6;
		bool flag2 = !flag;
		object obj2 = obj - 6;
		bool flag3 = obj2 == null;
		bool flag4 = !flag3;
		object obj3 = flag2 & flag4;
		if (obj3 == null)
		{
			int num = 37449728 + 1821;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ X9_v2 (System.Int32)+v35 @ X8_v3]");
			object obj4 = 0;
			object obj5 = obj4 << 2;
			int num2 = 149079808 + obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v55 @ X10_v2 (System.Int32) (should have been resolved before IL gen)");
		}
		return null;
	}

	public static Sprite GetTicketIcon(int ticketItemId)
	{
		AtlasReference commonAtlas;
		string text;
		switch (ticketItemId)
		{
		case 96:
			commonAtlas = UIManager.get_CommonAtlas();
			text = "utx_ico_item_s_09";
			break;
		case 168:
			commonAtlas = UIManager.get_CommonAtlas();
			text = "utx_ico_item_s_168";
			break;
		case 97:
			commonAtlas = UIManager.get_CommonAtlas();
			text = "utx_ico_item_s_13";
			break;
		default:
			return null;
		}
		string name = text;
		return commonAtlas.GetSprite(name);
	}

	public static string GetTicketName(RaceType raceType)
	{
		int itemID;
		switch (raceType)
		{
		case (RaceType)10:
			itemID = 96;
			break;
		case (RaceType)12:
			itemID = 97;
			break;
		case (RaceType)11:
			return LocalizeExtention.Text(TextId.TeamBuilding408011);
		default:
			return null;
		}
		return GallopUtil.GetItemName(ItemCategory.NONE, itemID, isBreakName: false);
	}

	public static string GetTicketName(int ticketItemId)
	{
		int itemID;
		switch (ticketItemId)
		{
		case 96:
			itemID = 96;
			break;
		case 168:
			itemID = 168;
			break;
		case 97:
			itemID = 97;
			break;
		default:
			return string.Empty;
		}
		return GallopUtil.GetItemName(ItemCategory.NONE, itemID, isBreakName: false);
	}

	public static long GetHaveTicketNum(RaceType raceType)
	{
		//IL_00fa: Expected I8, but got I4
		WorkItemData workItemData;
		int itemId;
		switch (raceType)
		{
		case (RaceType)10:
		{
			WorkDataManager instance3 = Singleton<WorkDataManager>._instance;
			workItemData = instance3.<ItemData>k__BackingField;
			itemId = 96;
			break;
		}
		case (RaceType)11:
		{
			WorkDataManager instance2 = Singleton<WorkDataManager>._instance;
			WorkTeamBuildingData workTeamBuildingData = instance2.<TeamBuildingData>k__BackingField;
			return workTeamBuildingData.GetTicketNum();
		}
		case (RaceType)12:
		{
			WorkDataManager instance = Singleton<WorkDataManager>._instance;
			workItemData = instance.<ItemData>k__BackingField;
			itemId = 97;
			break;
		}
		default:
			return 0L;
		}
		return workItemData.GetHaveItemNum(itemId);
	}

	public static long GetHaveTicketNum(int ticketItemId)
	{
		//IL_00f6: Expected I8, but got I4
		WorkItemData workItemData;
		int itemId;
		switch (ticketItemId)
		{
		case 96:
		{
			WorkDataManager instance3 = Singleton<WorkDataManager>._instance;
			workItemData = instance3.<ItemData>k__BackingField;
			itemId = 96;
			break;
		}
		case 97:
		{
			WorkDataManager instance2 = Singleton<WorkDataManager>._instance;
			workItemData = instance2.<ItemData>k__BackingField;
			itemId = 97;
			break;
		}
		case 168:
		{
			WorkDataManager instance = Singleton<WorkDataManager>._instance;
			workItemData = instance.<ItemData>k__BackingField;
			itemId = 168;
			break;
		}
		default:
			return 0L;
		}
		return workItemData.GetHaveItemNum(itemId);
	}

	public unsafe static int GetMaxTicketNum(RaceType raceType)
	{
		//IL_0073: Expected I4, but got VT
		//IL_008d: Expected VT, but got Ref
		//IL_004b: Expected I4, but got VT
		//IL_0065: Expected VT, but got Ref
		ObscuredInt value;
		switch (raceType)
		{
		case (RaceType)12:
		{
			int currentCryptoKey2 = (int)ServerDefine.get_LegendRaceTicketMax();
			ObscuredInt obscuredInt2 = default;
			obscuredInt2.currentCryptoKey = currentCryptoKey2;
			object obj2 = default;
			value = (ObscuredInt)(&obj2);
			break;
		}
		case (RaceType)10:
		{
			int currentCryptoKey = (int)ServerDefine.get_DailyRaceTicketMax();
			ObscuredInt obscuredInt = default;
			obscuredInt.currentCryptoKey = currentCryptoKey;
			object obj = default;
			value = (ObscuredInt)(&obj);
			break;
		}
		case (RaceType)11:
			return 5;
		default:
			return 0;
		}
		return ObscuredInt.op_Implicit(value);
	}

	public unsafe static int GetMaxTicketNum(int ticketItemId)
	{
		//IL_0073: Expected I4, but got VT
		//IL_008d: Expected VT, but got Ref
		//IL_009b: Expected I4, but got VT
		//IL_00b5: Expected VT, but got Ref
		//IL_004b: Expected I4, but got VT
		//IL_0065: Expected VT, but got Ref
		ObscuredInt value;
		ObscuredInt obscuredInt = default;
		switch (ticketItemId)
		{
		case 96:
		{
			int currentCryptoKey3 = (int)ServerDefine.get_DailyRaceTicketMax();
			ObscuredInt obscuredInt2 = default;
			obscuredInt2.currentCryptoKey = currentCryptoKey3;
			object obj3 = default;
			value = (ObscuredInt)(&obj3);
			break;
		}
		case 168:
		{
			int currentCryptoKey2 = (int)ServerDefine.get_DailyLegendRaceTicketMax();
			obscuredInt.currentCryptoKey = currentCryptoKey2;
			object obj2 = default;
			value = (ObscuredInt)(&obj2);
			break;
		}
		case 97:
		{
			int currentCryptoKey = (int)ServerDefine.get_LegendRaceTicketMax();
			obscuredInt.currentCryptoKey = currentCryptoKey;
			object obj = default;
			value = (ObscuredInt)(&obj);
			break;
		}
		default:
			return 0;
		}
		return ObscuredInt.op_Implicit(value);
	}

	public static int GetMaxTicketNumWithoutCampaign(RaceType raceType)
	{
		//IL_0139: Expected I4, but got Obj
		int result;
		MasterItemData masterItemData;
		int id;
		if (raceType != (RaceType)10)
		{
			if (raceType != (RaceType)12)
			{
				result = 0;
				goto IL_0147;
			}
			MasterDataManager instance = Singleton<MasterDataManager>._instance;
			masterItemData = instance.<masterItemData>k__BackingField;
			id = 97;
		}
		else
		{
			MasterDataManager instance2 = Singleton<MasterDataManager>._instance;
			masterItemData = instance2.<masterItemData>k__BackingField;
			id = 96;
		}
		ItemData itemData = masterItemData.Get(id);
		bool flag = itemData == null;
		result = (int)itemData;
		if (!flag)
		{
			result = ((!GameDefine.GetIsEnableItemLimitBreak()) ? itemData.LimitNum : itemData.PossessionLimitNum);
		}
		goto IL_0147;
		IL_0147:
		return result;
	}

	public static LoadRaceInfo DailyRaceCreateRaceInfo(int raceInstanceId, RaceHorseData[] horseDataArray, int randomSeed, BgSeason season, Weather weather, GroundCondition groundCondition, string raceScenario)
	{
		//IL_00d0: Expected I4, but got I8
		//IL_0197: Expected Obj, but got I4
		BuildParam buildParam = default;
		int num = horseDataArray.Length;
		int playerHorseIndex;
		if (num >= 1)
		{
			int num2 = 0;
			playerHorseIndex = 0;
			int num10;
			do
			{
				RaceHorseData raceHorseData = horseDataArray[num2];
				if (raceHorseData.race_dress_id == 0)
				{
					raceHorseData.race_dress_id = 1;
				}
				long viewer_id = raceHorseData.viewer_id;
				long viewerId = Certification.get_ViewerId();
				if (viewer_id == viewerId)
				{
					int frame_order = raceHorseData.frame_order;
					int num3 = frame_order - 1;
					if ((int)(num3 & 0x80000000L) == 0)
					{
						int num4 = horseDataArray.Length;
						int num5 = num4 - 1;
						int num6 = num3 - num5;
						bool flag = num6 < 0;
						bool flag2 = num6 == 0;
						int num7 = num3 ^ num5;
						int num8 = num3 ^ num6;
						int num9 = num7 & num8;
						bool flag3 = num9 < 0;
						bool flag4 = flag == flag3;
						bool flag5 = !flag2;
						object obj = flag4 & flag5;
						object obj2 = ~obj;
						playerHorseIndex = ((obj2 != null) ? num3 : num5);
					}
					else
					{
						playerHorseIndex = 0;
					}
				}
				num10 = horseDataArray.Length;
				num2++;
			}
			while (num2 < num10);
		}
		else
		{
			playerHorseIndex = 0;
		}
		buildParam = new BuildParam(raceInstanceId, horseDataArray, randomSeed, (RaceType)10, season, (Weather)weather, (GroundCondition)groundCondition, raceScenario, 0, 0, 0, null, 0, 0, Difficulty.Easy, 0, RaceGimmickType.None, isMainStoryRaceMatchGimmick: false, 0u, SubWeather.None);
		LoadRaceInfo loadRaceInfo = new LoadRaceInfo(ref buildParam);
		RaceInitializer.CreateRaceInfo(loadRaceInfo);
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		raceInfo._playerHorseIndex = playerHorseIndex;
		return loadRaceInfo;
	}

	public static void OnSuccessDailyRaceResumeAPICommon(CommonResponse serverData)
	{
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkItemData workItemData = instance.<ItemData>k__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [serverData @ X0 (CommonResponse)+3C]");
		int dailyRaceTicketPurchaseNum = 0;
		workItemData._dailyRaceTicketPurchaseNum = dailyRaceTicketPurchaseNum;
	}

	public static void OnSuccessDailyRaceReflectItemEffectAPICommon(CommonResponse serverData)
	{
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkRaceStateData workRaceStateData = instance.<RaceStateData>k__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [serverData @ X0 (CommonResponse)+28]");
		int dailyRaceState = 0;
		workRaceStateData.SetDailyRaceState(dailyRaceState);
		WorkDataManager instance2 = Singleton<WorkDataManager>._instance;
		WorkItemData workItemData = instance2.<ItemData>k__BackingField;
		UserItem[] useItemInfo = (UserItem[])(object)serverData.UseItemInfo;
		workItemData.Update(useItemInfo);
	}

	public static void OnSuccessDailyRaceStartAPICommon(CommonResponse serverData)
	{
		//IL_003c: Expected I4, but got Obj
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkRaceStateData workRaceStateData = instance.<RaceStateData>k__BackingField;
		int dailyRaceState = (int)serverData.CoinInfo;
		workRaceStateData.SetDailyRaceState(dailyRaceState);
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		IEnumerable<HorseData> source = raceInfo.<RaceHorse>k__BackingField;
		Func<, > func = <>c.static_40;
		if (func == null)
		{
			object obj = <>c.<>9;
			func = (Func<, >)(object)(<>c.static_40 = ((<>c)obj).<OnSuccessDailyRaceStartAPICommon>b__58_0);
		}
		object obj2 = Enumerable.FirstOrDefault(source, func);
		if (obj2 != null)
		{
			WorkDataManager instance2 = Singleton<WorkDataManager>._instance;
			WorkTrainedCharaData workTrainedCharaData = instance2.<TrainedCharaData>k__BackingField;
			int trainedCharaId = ((HorseData)obj2).get_TrainedCharaId();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [serverData @ X0 (CommonResponse)+1C]");
			int runningStyle = 0;
			workTrainedCharaData.UpdateRunningStyle(trainedCharaId, runningStyle);
		}
	}

	public static void SendDailyRacePreReplayCheckIfNeed(RaceType raceType, System.Action onComplete)
	{
		//IL_00e7: Expected Obj, but got I
		//IL_00f7: Expected Obj, but got I
		//IL_0107: Expected Obj, but got I
		//IL_00ad: Expected Obj, but got I
		//IL_00bd: Expected Obj, but got I
		//IL_00cd: Expected Obj, but got I
		<>c__DisplayClass59_0 obj = new <>c__DisplayClass59_0();
		obj.onComplete = (Action)(object)onComplete;
		if (raceType == (RaceType)10)
		{
			WorkDataManager instance = Singleton<WorkDataManager>._instance;
			WorkRaceStateData workRaceStateData = instance.<RaceStateData>k__BackingField;
			State dailyRaceState = workRaceStateData._dailyRaceState;
			if (dailyRaceState != (State)4)
			{
				DailyRacePreReplayCheckRequest dailyRacePreReplayCheckRequest = new DailyRacePreReplayCheckRequest();
				Action<DailyRacePreReplayCheckResponse> onSuccess = obj.<SendDailyRacePreReplayCheckIfNeed>b__0;
				((RequestBase<DailyRacePreReplayCheckResponse>)(object)dailyRacePreReplayCheckRequest).Send(onSuccess, (Action<, >)null, true, true, false, false, false);
				return;
			}
			Action onComplete2 = obj.onComplete;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ X8_v24 (Action)+18]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ X8_v24 (Action)+40]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ X8_v24 (Action)+28]");
			object obj4 = 0;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [onComplete @ X1 (System.Action)+18]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [onComplete @ X1 (System.Action)+40]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [onComplete @ X1 (System.Action)+28]");
			object obj4 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v159 @ X2_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public static void SendDailyReplayCheck(HorseData[] allHorseArray, Action<DailyRaceReplayCheckResponse> onComplete)
	{
		//IL_01b8: Expected Obj, but got I
		//IL_01c8: Expected Obj, but got I
		//IL_01d8: Expected Obj, but got I
		//IL_00bb: Expected I, but got Obj
		//IL_00cb: Expected Obj, but got I
		<>c__DisplayClass60_0 obj = new <>c__DisplayClass60_0();
		obj.onComplete = (Action<>)(object)onComplete;
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		DailyRaceReplayCheckRequest dailyRaceReplayCheckRequest;
		if (raceInfo != null)
		{
			dailyRaceReplayCheckRequest = new DailyRaceReplayCheckRequest();
			int num = allHorseArray.Length;
			RaceResultData[] array = (RaceResultData[])(dailyRaceReplayCheckRequest.race_result_array = new RaceResultData[num]);
			int num2 = allHorseArray.Length;
			if (num2 < 1)
			{
				goto IL_0153;
			}
			int num3 = 4;
			object obj2 = array;
			object obj4 = default;
			while (true)
			{
				int num4 = num3 - 4;
				HorseData horse = allHorseArray[num4];
				RaceResultData raceResultData = HorseInfo2ResultData(horse, allHorseArray);
				if (raceResultData != null)
				{
					nint num5 = (nint)obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ X8_v28 (Il2CppClass<System.Object>)+40]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B70");
					if (obj4 == null)
					{
						break;
					}
				}
				int num6 = allHorseArray.Length;
				int num7 = num3 - 3;
				if (num7 < num6)
				{
					obj2 = dailyRaceReplayCheckRequest.race_result_array;
					num3++;
					continue;
				}
				goto IL_0153;
			}
		}
		else
		{
			Action<> onComplete2 = obj.onComplete;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ X8_v12 (System.Action`1)+18]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ X8_v12 (System.Action`1)+40]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ X8_v12 (System.Action`1)+28]");
			object obj7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v166 @ X3_v1 (should have been resolved before IL gen)");
		}
		throw new ArrayTypeMismatchException();
		IL_0153:
		Action<DailyRaceReplayCheckResponse> onSuccess = obj.<SendDailyReplayCheck>b__0;
		((RequestBase<DailyRaceReplayCheckResponse>)(object)dailyRaceReplayCheckRequest).Send(onSuccess, (Action<, >)null, true, true, false, false, false);
	}

	public static bool IsItemNumLimit(RaceRewardData[] rewardDataArray)
	{
		//IL_0105: Expected I4, but got I8
		//IL_018a: Expected Obj, but got I
		if (rewardDataArray != null)
		{
			WorkDataManager instance = Singleton<WorkDataManager>._instance;
			WorkItemData workItemData = instance.<ItemData>k__BackingField;
			WorkDataManager instance2 = Singleton<WorkDataManager>._instance;
			int num = rewardDataArray.Length;
			if (num >= 1)
			{
				WorkPieceData workPieceData = instance2.<PieceData>k__BackingField;
				int num2 = 0;
				int num7;
				do
				{
					RaceRewardData raceRewardData = rewardDataArray[num2];
					int item_type = raceRewardData.item_type;
					int item_id = raceRewardData.item_id;
					if (item_type == 102)
					{
						int num3 = workPieceData.GetNum(item_id);
						long item_num = raceRewardData.item_num;
						int num4 = (int)(item_num + num3);
						if (num4 >= 10000)
						{
							goto IL_022e;
						}
					}
					else
					{
						ItemData itemData = workItemData.GetItemData(item_id);
						if (itemData != null)
						{
							long itemNum = itemData.get_ItemNum();
							long item_num2 = raceRewardData.item_num;
							nint num5 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v407 @ X8_v23 (Il2CppClass<Il2CppClass<Gallop.Singleton`1<Gallop.MasterDataManager>>>)+135]");
							instance2 = (WorkDataManager)0;
							MasterDataManager instance3 = Singleton<MasterDataManager>._instance;
							MasterItemData masterItemData = instance3.<masterItemData>k__BackingField;
							long limitNum = masterItemData.GetLimitNum(item_id);
							long num6 = item_num2 + itemNum;
							if (num6 > limitNum)
							{
								goto IL_022e;
							}
						}
					}
					num7 = rewardDataArray.Length;
					num2++;
					continue;
					IL_022e:
					return true;
				}
				while (num2 < num7);
			}
		}
		return false;
	}

	public static string GetText(Difficulty diff)
	{
		//IL_005e: Expected Obj, but got I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_00ad: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected I4, but got Unknown
		Difficulty difficulty = default;
		object obj = difficulty - 1;
		bool flag = (nint)obj < 4;
		bool flag2 = !flag;
		object obj2 = obj - 4;
		bool flag3 = obj2 == null;
		bool flag4 = !flag3;
		object obj3 = flag2 & flag4;
		if (obj3 == null)
		{
			int num = 37449728 + 337;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ X9_v2 (System.Int32)+v34 @ X8_v3]");
			object obj4 = 0;
			object obj5 = obj4 << 2;
			int num2 = 149084968 + obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v51 @ X10_v2 (System.Int32) (should have been resolved before IL gen)");
		}
		return "";
	}

	private static RaceResultData HorseInfo2ResultData(HorseData horse, HorseData[] allHorseArray)
	{
		float finishDiffTimeBehind = GetFinishDiffTimeBehind(horse, allHorseArray);
		float distance = StandaloneSimulator.RaceUtil.DiffTime2Distance(finishDiffTimeBehind);
		float bashin = StandaloneSimulator.RaceUtil.Distance2BashinFloat(distance);
		RaceResultData raceResultData = new RaceResultData();
		long viewerId = horse.get_ViewerId();
		raceResultData.viewer_id = viewerId;
		int finishOrder = horse.FinishOrder;
		int finish_order = finishOrder + 1;
		raceResultData.finish_order = finish_order;
		float finishTimeScaled = horse.FinishTimeScaled;
		int finish_time = StandaloneSimulator.RaceUtil.FinishTimeFloat2Int(finishTimeScaled);
		raceResultData.finish_time = finish_time;
		float finishTimeRaw = horse.FinishTimeRaw;
		int finish_time_raw = StandaloneSimulator.RaceUtil.FinishTimeFloat2Int(finishTimeRaw);
		raceResultData.finish_time_raw = finish_time_raw;
		int bashin_diff_from_behind = StandaloneSimulator.RaceUtil.BashinFloat2Int(bashin);
		raceResultData.bashin_diff_from_behind = bashin_diff_from_behind;
		return raceResultData;
	}

	private static float GetFinishDiffTimeBehind(HorseData horse, HorseData[] allHorseArray)
	{
		//IL_0049: Expected F4, but got I4
		//IL_00bb: Expected F4, but got I4
		//IL_00d9: Expected F4, but got I
		<>c__DisplayClass64_0 obj = new <>c__DisplayClass64_0();
		int num = allHorseArray.Length;
		int finishOrder = horse.FinishOrder;
		int num2 = num - 1;
		bool flag = finishOrder >= num2;
		float result = 0f;
		if (!flag)
		{
			int behindFinishOrder = finishOrder + 1;
			obj.behindFinishOrder = behindFinishOrder;
			Func<HorseData, bool> predicate = obj.<GetFinishDiffTimeBehind>b__0;
			object obj2 = Enumerable.FirstOrDefault(allHorseArray, (Func<, >)(object)predicate);
			bool flag2 = obj2 == null;
			result = 0f;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ X0_v9 (System.Object)+34]");
				result = 0f;
			}
		}
		return result;
	}

	public static LoadRaceInfo LegendRaceCreateRaceInfo(int raceInstanceId, RaceHorseData[] horseDataArray, int randomSeed, BgSeason season, Weather weather, GroundCondition groundCondition, string raceScenario, bool isDailyLegendRace)
	{
		BuildParam buildParam = default;
		int num = horseDataArray.Length;
		if (num >= 1)
		{
			int num2 = 0;
			do
			{
				RaceHorseData raceHorseData = horseDataArray[num2];
				if (raceHorseData.race_dress_id == 0)
				{
					raceHorseData.race_dress_id = 1;
				}
				num2++;
			}
			while (num != num2);
		}
		buildParam = new BuildParam(raceInstanceId, horseDataArray, randomSeed, (RaceType)12, season, (Weather)weather, (GroundCondition)groundCondition, raceScenario, 0, 0, 0, null, 0, 0, Difficulty.Easy, 0, RaceGimmickType.None, isMainStoryRaceMatchGimmick: false, 0u, SubWeather.None);
		LoadRaceInfo loadRaceInfo = new LoadRaceInfo(ref buildParam);
		RaceInitializer.CreateRaceInfo(loadRaceInfo);
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		raceInfo.<IsDailyLegendRace>k__BackingField = isDailyLegendRace;
		return loadRaceInfo;
	}

	public static GradeInfo OnSuccessDailyLegendRaceResumeAPICommon(CommonResponse serverData)
	{
		//IL_018d: Expected Obj, but got I4
		//IL_00be: Expected Obj, but got I
		//IL_0166: Expected I4, but got Obj
		<>c__DisplayClass66_0 obj = new <>c__DisplayClass66_0();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [serverData @ X0 (CommonResponse)+28]");
		int raceInstanceId = 0;
		obj.raceInstanceId = raceInstanceId;
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterDailyLegendRace masterDailyLegendRace = instance.<masterDailyLegendRace>k__BackingField;
		Dictionary<int, DailyLegendRace> dictionary = masterDailyLegendRace.get_dictionary();
		Func<, > predicate = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @551F154");
		IEnumerable<KeyValuePair<int, DailyLegendRace>> source = Enumerable.Where((IEnumerable<KeyValuePair<int, DailyLegendRace>>)dictionary, predicate);
		nint num = 0;
		object obj2 = Enumerable.FirstOrDefault(source);
		int num2;
		if ((nint)0 != 0)
		{
			GradeInfo gradeInfo = new GradeInfo((DailyLegendRace)0);
			WorkDataManager instance2 = Singleton<WorkDataManager>._instance;
			WorkDailyLegendRaceData workDailyLegendRaceData = instance2.<DailyLegendRaceData>k__BackingField;
			int groupId = gradeInfo.<GroupId>k__BackingField;
			workDailyLegendRaceData.Update(serverData, groupId);
			TempData instance3 = Singleton<TempData>._instance;
			DailyLegendRaceTempData dailyLegendRaceData = instance3.DailyLegendRaceData;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v184 @ X1_v6 (Il2CppMethodInfo)+10]");
			int masterId = 0;
			dailyLegendRaceData.UpdateData(masterId);
			num2 = (int)gradeInfo;
		}
		else
		{
			num2 = 0;
		}
		return (GradeInfo)num2;
	}

	public static void OnSuccessDailyLegendRaceItemEffectAPICommon(CommonResponse serverData)
	{
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkDailyLegendRaceData workDailyLegendRaceData = instance.<DailyLegendRaceData>k__BackingField;
		workDailyLegendRaceData.Update(serverData);
		WorkDataManager instance2 = Singleton<WorkDataManager>._instance;
		WorkItemData workItemData = instance2.<ItemData>k__BackingField;
		UserItem[] useItemInfo = (UserItem[])(object)serverData.UseItemInfo;
		workItemData.Update(useItemInfo);
	}

	public static void OnSuccessDailyLegendRaceStartAPICommon(CommonResponse serverData)
	{
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkDailyLegendRaceData workDailyLegendRaceData = instance.<DailyLegendRaceData>k__BackingField;
		workDailyLegendRaceData.Update(serverData);
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		IEnumerable<HorseData> source = raceInfo.<RaceHorse>k__BackingField;
		Func<, > func = <>c.static_48;
		if (func == null)
		{
			object obj = <>c.<>9;
			func = (Func<, >)(object)(<>c.static_48 = ((<>c)obj).<OnSuccessDailyLegendRaceStartAPICommon>b__68_0);
		}
		object obj2 = Enumerable.FirstOrDefault(source, func);
		if (obj2 != null)
		{
			WorkDataManager instance2 = Singleton<WorkDataManager>._instance;
			WorkTrainedCharaData workTrainedCharaData = instance2.<TrainedCharaData>k__BackingField;
			int trainedCharaId = ((HorseData)obj2).get_TrainedCharaId();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [serverData @ X0 (CommonResponse)+1C]");
			int runningStyle = 0;
			workTrainedCharaData.UpdateRunningStyle(trainedCharaId, runningStyle);
		}
	}

	public static void SendLegendReplayCheck(HorseData[] allHorseArray, System.Action onComplete)
	{
		//IL_01ee: Expected Obj, but got I
		//IL_01fe: Expected Obj, but got I
		//IL_020e: Expected Obj, but got I
		//IL_00bb: Expected I, but got Obj
		//IL_00cb: Expected Obj, but got I
		<>c__DisplayClass69_0 obj = new <>c__DisplayClass69_0();
		obj.onComplete = (Action)(object)onComplete;
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		LegendRaceReplayCheckRequest legendRaceReplayCheckRequest;
		if (raceInfo != null)
		{
			legendRaceReplayCheckRequest = new LegendRaceReplayCheckRequest();
			int num = allHorseArray.Length;
			RaceResultData[] array = (RaceResultData[])(legendRaceReplayCheckRequest.race_result_array = new RaceResultData[num]);
			int num2 = allHorseArray.Length;
			if (num2 < 1)
			{
				goto IL_015d;
			}
			int num3 = 4;
			object obj2 = array;
			object obj4 = default;
			while (true)
			{
				int num4 = num3 - 4;
				HorseData horse = allHorseArray[num4];
				RaceResultData raceResultData = HorseInfo2ResultData(horse, allHorseArray);
				if (raceResultData != null)
				{
					nint num5 = (nint)obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v176 @ X8_v34 (Il2CppClass<System.Object>)+40]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B70");
					if (obj4 == null)
					{
						break;
					}
				}
				int num6 = allHorseArray.Length;
				int num7 = num3 - 3;
				if (num7 < num6)
				{
					obj2 = legendRaceReplayCheckRequest.race_result_array;
					num3++;
					continue;
				}
				goto IL_015d;
			}
		}
		else
		{
			Action onComplete2 = obj.onComplete;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v136 @ X8_v12 (Action)+18]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v136 @ X8_v12 (Action)+40]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v136 @ X8_v12 (Action)+28]");
			object obj7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v188 @ X2_v1 (should have been resolved before IL gen)");
		}
		throw new ArrayTypeMismatchException();
		IL_015d:
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkRaceStateData workRaceStateData = instance.<RaceStateData>k__BackingField;
		workRaceStateData.ResetRaceResultAddTrophyInfo();
		Action<LegendRaceReplayCheckResponse> onSuccess = obj.<SendLegendReplayCheck>b__0;
		((RequestBase<LegendRaceReplayCheckResponse>)(object)legendRaceReplayCheckRequest).Send(onSuccess, (Action<, >)null, true, true, false, false, false);
	}

	public static void SendDailyLegendRaceReplayCheck(HorseData[] allHorseArray, System.Action onComplete)
	{
		//IL_00c5: Expected Obj, but got I
		//IL_00d5: Expected Obj, but got I
		//IL_00e5: Expected Obj, but got I
		<>c__DisplayClass70_0 obj;
		while (true)
		{
			obj = new <>c__DisplayClass70_0();
			obj.onComplete = (Action)(object)onComplete;
			RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
			if (raceInfo == null)
			{
				Action onComplete2 = obj.onComplete;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ X8_v11 (Action)+18]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ X8_v11 (Action)+40]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ X8_v11 (Action)+28]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v126 @ X2_v2 (should have been resolved before IL gen)");
				continue;
			}
			break;
		}
		DailyLegendRaceReplayCheckRequest dailyLegendRaceReplayCheckRequest = new DailyLegendRaceReplayCheckRequest();
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkRaceStateData workRaceStateData = instance.<RaceStateData>k__BackingField;
		workRaceStateData.ResetRaceResultAddTrophyInfo();
		Action<DailyLegendRaceReplayCheckResponse> onSuccess = obj.<SendDailyLegendRaceReplayCheck>b__0;
		((RequestBase<DailyLegendRaceReplayCheckResponse>)(object)dailyLegendRaceReplayCheckRequest).Send(onSuccess, (Action<, >)null, true, true, false, false, false);
	}

	public static void OnSuccessDailyLegendRaceReplayCheck(DailyLegendRaceReplayCheckResponse res)
	{
		//IL_0095: Expected Obj, but got I
		//IL_00a5: Expected Obj, but got I
		//IL_0102: Expected Obj, but got I
		//IL_014b: Expected Obj, but got I
		//IL_015b: Expected Obj, but got I
		//IL_01bc: Expected Obj, but got I
		//IL_029d: Expected Obj, but got I
		//IL_02f6: Expected Obj, but got I
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkDailyLegendRaceData workDailyLegendRaceData = instance.<DailyLegendRaceData>k__BackingField;
		CommonResponse data = res.data;
		workDailyLegendRaceData.Update(data);
		WorkDataManager instance2 = Singleton<WorkDataManager>._instance;
		CommonResponse data2 = res.data;
		WorkRaceStateData workRaceStateData = instance2.<RaceStateData>k__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v162 @ X8_v15 (CommonResponse)+40]");
		LoginUserTrophyInfo trophyInfo = (LoginUserTrophyInfo)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v162 @ X8_v15 (CommonResponse)+48]");
		RaceRewardData trophyRewardData = (RaceRewardData)0;
		workRaceStateData.SetRaceResultAddTrophyInfo(trophyInfo, trophyRewardData);
		WorkDataManager instance3 = Singleton<WorkDataManager>._instance;
		CommonResponse data3 = res.data;
		WorkTrophyData workTrophyData = instance3.<Trophy>k__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v164 @ X8_v21 (CommonResponse)+40]");
		LoginUserTrophyInfo trophyInfo2 = (LoginUserTrophyInfo)0;
		workTrophyData.UpdateLoginInfo(trophyInfo2);
		CommonResponse data4 = res.data;
		DataHeader data_headers = res.data_headers;
		global::RaceRewardData[] coinInfo = (global::RaceRewardData[])(object)data4.CoinInfo;
		global::RaceRewardData[] useItemInfo = (global::RaceRewardData[])(object)data4.UseItemInfo;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v165 @ X8_v24 (CommonResponse)+28]");
		global::RaceRewardData[] victoryRewardArray = (global::RaceRewardData[])0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v165 @ X8_v24 (CommonResponse)+30]");
		RewardSummaryInfo rewardSummaryInfo = (RewardSummaryInfo)0;
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		RaceReplayCheckInfoLegend raceReplayCheckInfoLegend = new RaceReplayCheckInfoLegend(data_headers, coinInfo, victoryRewardArray, useItemInfo, null, rewardSummaryInfo);
		raceInfo.<ReplayCheckInfoLegend>k__BackingField = raceReplayCheckInfoLegend;
		CommonResponse data5 = res.data;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v166 @ X8_v25 (CommonResponse)+30]");
		RewardSummaryInfo rewardSummaryInfo2 = (RewardSummaryInfo)0;
		List<RewardItemInfo> list = WorkDataUtil.SetRewardSummaryInfo(rewardSummaryInfo2);
		WorkDataManager instance4 = Singleton<WorkDataManager>._instance;
		WorkCampaignWalkingData workCampaignWalkingData = instance4.<CampaignWalkingData>k__BackingField;
		CommonResponse data6 = res.data;
		workCampaignWalkingData.Apply(data6);
		WorkDataManager instance5 = Singleton<WorkDataManager>._instance;
		WorkFactorResearchData workFactorResearchData = instance5.<FactorResearchData>k__BackingField;
		CommonResponse data7 = res.data;
		workFactorResearchData.Apply(data7);
		WorkDataManager instance6 = Singleton<WorkDataManager>._instance;
		CommonResponse data8 = res.data;
		WorkLimitedSalesData workLimitedSalesData = instance6.<LimitedSalesData>k__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ X8_v43 (CommonResponse)+50]");
		LimitedShopInfo info = (LimitedShopInfo)0;
		workLimitedSalesData.Update(info);
		WorkDataManager instance7 = Singleton<WorkDataManager>._instance;
		CommonResponse data9 = res.data;
		WorkScheduleBookData workScheduleBookData = instance7.<ScheduleBookData>k__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ X8_v49 (CommonResponse)+50]");
		LimitedShopInfo limitedShopInfo = (LimitedShopInfo)0;
		workScheduleBookData.AddLimitedShopInfoList(limitedShopInfo);
	}

	public static bool IsDailyLegendRace(RaceGroupGradeInfo gradeInfo)
	{
		int costItemId = gradeInfo.get_CostItemId();
		int num = costItemId - 168;
		return num == 0;
	}

	private static RaceInfo CreateDummyRaceInfoForCourseDetail(int raceInstanceId, BgSeason season, Weather weather, GroundCondition ground, RaceType raceType)
	{
		BuildParam buildParam = default;
		RaceHorseData[] value = System.EmptyArray<RaceHorseData>.Value;
		string empty = string.Empty;
		buildParam = new BuildParam(raceInstanceId, value, 0, (RaceType)raceType, season, (Weather)weather, (GroundCondition)ground, empty, 0, 0, 0, null, 0, 0, Difficulty.Easy, 0, RaceGimmickType.None, isMainStoryRaceMatchGimmick: false, 0u, SubWeather.None);
		LoadRaceInfo loadRaceInfo = new LoadRaceInfo(ref buildParam);
		return new RaceInfo(loadRaceInfo);
	}

	public static RaceInfo CreateDummyRaceInfoForCourseDetail(RaceInstance raceInstance, RaceCondition raceCondition, RaceType raceType)
	{
		//IL_00a0: Expected I4, but got Obj
		BgSeason season;
		Weather weather;
		GroundCondition ground;
		if (raceCondition != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [raceCondition @ X1 (RaceCondition)+18]");
			season = BgSeason.None;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [raceCondition @ X1 (RaceCondition)+1C]");
			weather = Weather.None;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [raceCondition @ X1 (RaceCondition)+28]");
			ground = (GroundCondition)0;
		}
		else
		{
			ground = default;
			weather = default;
			season = (BgSeason)raceCondition;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [raceInstance @ X0 (RaceInstance)+10]");
		int raceInstanceId = 0;
		return CreateDummyRaceInfoForCourseDetail(raceInstanceId, season, weather, ground, raceType);
	}

	public static RaceInfo CreateDummyRaceInfoForCourseDetail(RaceInstance raceInstance, RaceCondition raceCondition)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [raceInstance @ X0 (RaceInstance)+10]");
		int raceInstanceId = 0;
		BgSeason season = GetSeason(raceInstanceId);
		GroundCondition ground;
		int weather2;
		if (raceCondition != null)
		{
			Weather weather = raceCondition.get_Weather();
			GroundCondition groundCondition = raceCondition.get_GroundCondition();
			ground = (GroundCondition)groundCondition;
			weather2 = (int)weather;
		}
		else
		{
			ground = default;
			weather2 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [raceInstance @ X0 (RaceInstance)+10]");
		int raceInstanceId2 = 0;
		return CreateDummyRaceInfoForCourseDetail(raceInstanceId2, season, (Weather)weather2, ground, (RaceType)0);
	}

	public static RaceInfo CreateDummyRaceInfoForCourseDetail(RaceInstance raceInstance, SingleModeRaceCondition raceCondition, BgSeason season)
	{
		int weather = raceCondition.weather;
		GroundCondition ground_condition = (GroundCondition)raceCondition.ground_condition;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [raceInstance @ X0 (RaceInstance)+10]");
		int raceInstanceId = 0;
		return CreateDummyRaceInfoForCourseDetail(raceInstanceId, season, (Weather)weather, ground_condition, (RaceType)0);
	}

	public static RaceInfo CreateDummyRaceInfoForCourseDetail(ChampionsRoundDetail championsRoundDetail)
	{
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterChampionsRaceCondition masterChampionsRaceCondition = instance.<masterChampionsRaceCondition>k__BackingField;
		int roundId = championsRoundDetail.RoundId;
		int championsId = championsRoundDetail.ChampionsId;
		ChampionsRaceCondition championsRaceCondition = masterChampionsRaceCondition.Get(championsId, roundId);
		RaceInstance raceInstance = championsRaceCondition.GetRaceInstance();
		int id = raceInstance.Id;
		RaceCondition condition = championsRaceCondition.GetCondition();
		BgSeason season = (BgSeason)condition.Season;
		Weather weather = (Weather)condition.Weather;
		GroundCondition ground = (GroundCondition)condition.Ground;
		return CreateDummyRaceInfoForCourseDetail(id, season, weather, ground, (RaceType)0);
	}

	public static RaceInfo CreateDummyRaceInfoForCourseDetail(RaceInstance raceInstance, HeroesRaceCondition raceCondition)
	{
		//IL_00a0: Expected I4, but got Obj
		Weather weather;
		GroundCondition ground;
		BgSeason season2;
		if (raceCondition != null)
		{
			int season = raceCondition.Season;
			weather = (Weather)raceCondition.Weather;
			ground = (GroundCondition)raceCondition.Ground;
			season2 = (BgSeason)season;
		}
		else
		{
			ground = default;
			weather = default;
			season2 = (BgSeason)raceCondition;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [raceInstance @ X0 (RaceInstance)+10]");
		int raceInstanceId = 0;
		return CreateDummyRaceInfoForCourseDetail(raceInstanceId, season2, weather, ground, (RaceType)0);
	}

	public static RaceInfo CreateDummyRaceInfoForCourseDetail(UltimateRaceRaceEntryEntity ultimateRaceRaceEntryEntity, BgSeason season, Weather weather, GroundCondition ground)
	{
		RaceInstance raceInstance = ultimateRaceRaceEntryEntity.<MasterRaceInstance>k__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ X8_v2 (RaceInstance)+10]");
		int raceInstanceId = 0;
		return CreateDummyRaceInfoForCourseDetail(raceInstanceId, season, weather, ground, (RaceType)0);
	}

	public static RaceInfo CreateDummyRaceInfoForCourseDetail(PracticeRaceRaceSettingInfo raceSettingInfo)
	{
		ExhibitionRaceRaceCourseSetting exhibitionRaceRaceCourseSetting = ((ExhibitionRaceRaceSettingInfo)raceSettingInfo).<CourseSetting>k__BackingField;
		RaceInstance raceInstance = exhibitionRaceRaceCourseSetting.FindRaceInstance();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ X0_v4 (RaceInstance)+10]");
		int raceInstanceId = 0;
		BgSeason season = (BgSeason)((ExhibitionRaceRaceSettingInfo)raceSettingInfo).<Season>k__BackingField;
		Weather weather = (Weather)((ExhibitionRaceRaceSettingInfo)raceSettingInfo).<Weather>k__BackingField;
		GroundCondition ground = (GroundCondition)((ExhibitionRaceRaceSettingInfo)raceSettingInfo).<GroundCondition>k__BackingField;
		return CreateDummyRaceInfoForCourseDetail(raceInstanceId, season, weather, ground, (RaceType)0);
	}

	public static RaceInfo CreateDummyRaceInfoForCourseDetail(RoomData roomData)
	{
		int raceInstanceId = roomData.get_RaceInstanceId();
		Season season = roomData.get_Season();
		Weather weather = roomData.get_Weather();
		GroundCondition groundCondition = roomData.get_GroundCondition();
		return CreateDummyRaceInfoForCourseDetail(raceInstanceId, (BgSeason)season, (Weather)weather, (GroundCondition)groundCondition, (RaceType)0);
	}

	public static RaceInfo CreateDummyRaceInfoForCourseDetail(TargetRaceFitAssistanceEventInfo assistanceEventInfo)
	{
		RaceFitAssistanceInfo raceFitAssistanceInfo = assistanceEventInfo.<RaceFitAssistInfo>k__BackingField;
		TargetEventType eventType = ((RaceFitAssistanceEventInfoBase)assistanceEventInfo).<EventType>k__BackingField;
		int eventId = ((RaceFitAssistanceEventInfoBase)assistanceEventInfo).<EventId>k__BackingField;
		int eventSubId = raceFitAssistanceInfo.<EventSubId>k__BackingField;
		int raceCourseSetId = raceFitAssistanceInfo.<RaceCourseSetId>k__BackingField;
		int raceInstanceId = <CreateDummyRaceInfoForCourseDetail>g__GetRaceInstanceId|82_0(eventId, eventSubId, eventType, raceCourseSetId);
		BgSeason season = (BgSeason)raceFitAssistanceInfo.<Season>k__BackingField;
		Weather weather = (Weather)raceFitAssistanceInfo.<Weather>k__BackingField;
		GroundCondition ground = (GroundCondition)raceFitAssistanceInfo.<GroundCondition>k__BackingField;
		return CreateDummyRaceInfoForCourseDetail(raceInstanceId, season, weather, ground, (RaceType)0);
	}

	public static RaceInfo CreateDummyRaceInfoForCourseDetail(RaceGroupGradeInfo raceGroupGradeInfo)
	{
		RaceInstance raceInstance = raceGroupGradeInfo.<RaceInstance>k__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ X8_v4 (RaceInstance)+10]");
		int raceInstanceId = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [raceGroupGradeInfo @ X0 (Gallop.RaceGroupGradeInfo)+4C]");
		BgSeason season = BgSeason.None;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [raceGroupGradeInfo @ X0 (Gallop.RaceGroupGradeInfo)+54]");
		Weather weather = Weather.None;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [raceGroupGradeInfo @ X0 (Gallop.RaceGroupGradeInfo)+5C]");
		GroundCondition ground = (GroundCondition)0;
		return CreateDummyRaceInfoForCourseDetail(raceInstanceId, season, weather, ground, (RaceType)0);
	}

	public static float CalcCameraToTargetDistance(Vector3 cameraPos, float cameraFov, Vector3 targetPos)
	{
		//IL_00bf: Expected Obj, but got VT
		object obj = cameraPos - targetPos;
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 - obj4;
		object obj6 = default;
		object obj7 = default;
		object obj5 = obj6 - obj7;
		float num = cameraFov / (360f / (float)System.Math.PI);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @AC26CA0");
		object obj8 = obj * obj;
		object obj9 = obj2 * obj2;
		float num2 = 1.1101798E+09f / num;
		object obj10 = obj5 * obj5;
		object obj11 = obj8 + obj9;
		float num3 = num2 * 0.5f;
		object obj12 = obj10 + obj11;
		float num4 = num3 / 1.1120148E+09f;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FSQRT not yet implemented.\"");
		return (float)obj12 / num4;
	}

	public static bool IsContinuableRaceType(RaceType raceType)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_005d: Expected Obj, but got I4
		object obj = raceType - 6;
		bool flag = (nint)obj < 5;
		bool flag2 = !flag;
		object obj2 = obj - 5;
		bool flag3 = obj2 == null;
		bool flag4 = !flag3;
		object obj3 = flag2 & flag4;
		if (obj3 == null)
		{
			int num = 35 >> (int)obj;
			return (byte)(num & 1) != 0;
		}
		return false;
	}

	public static bool IsItemUsableRaceType(RaceType raceType)
	{
		//IL_0100: Expected Obj, but got I4
		//IL_0127: Expected Obj, but got I4
		//IL_00bc: Expected Obj, but got I4
		bool flag = raceType < (RaceType)17;
		bool flag2 = !flag;
		object obj = raceType - 17;
		bool flag3 = obj == null;
		bool flag4 = !flag3;
		object obj2 = flag2 & flag4;
		bool result = false;
		if (obj2 == null)
		{
			int num = 1 << (int)raceType;
			if ((num & 0x27400) != 0)
			{
				result = true;
			}
			else
			{
				bool flag5 = raceType != (RaceType)16;
				result = false;
				if (!flag5)
				{
					WorkDataManager instance = Singleton<WorkDataManager>._instance;
					WorkHeroesData workHeroesData = instance.<HeroesData>k__BackingField;
					Stage stage = workHeroesData.get_Stage();
					object obj3 = stage - 1;
					bool flag6 = obj3 == null;
					result = flag6;
				}
			}
		}
		return result;
	}

	public static bool IsTrophyRaceType(RaceType raceType)
	{
		if (raceType == (RaceType)6 || raceType == (RaceType)12)
		{
			return true;
		}
		return false;
	}

	public static bool IsLimitedSalesRaceType(RaceType raceType)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_005d: Expected Obj, but got I4
		//IL_0079: Expected Obj, but got I4
		object obj = raceType - 10;
		bool flag = (nint)obj < 4;
		bool flag2 = !flag;
		object obj2 = obj - 4;
		bool flag3 = obj2 == null;
		bool flag4 = !flag3;
		object obj3 = flag2 & flag4;
		if (obj3 == null)
		{
			object obj4 = raceType & (RaceType)1;
			return obj4 == null;
		}
		return false;
	}

	public static bool IsTeamModeRaceType(RaceType raceType)
	{
		//IL_0071: Expected Obj, but got I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		if (raceType > (RaceType)8)
		{
			if (raceType == (RaceType)14 || raceType == (RaceType)16)
			{
				return true;
			}
		}
		else
		{
			object obj = raceType - 5;
			if ((nint)obj < 4)
			{
				object obj2 = obj & 0xF;
				int num = 13 >> (int)obj2;
				return (byte)(num & 1) != 0;
			}
		}
		return false;
	}

	public static bool IsTeamMode(RaceType raceType)
	{
		//IL_015a: Expected Obj, but got I4
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected Obj, but got Unknown
		//IL_01c1: Expected Obj, but got I
		//IL_02ae: Expected I4, but got Obj
		//IL_0205: Expected Obj, but got I
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Expected Obj, but got Unknown
		int num2;
		if (raceType == (RaceType)16)
		{
			int num = 243572736;
			RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
			if (raceInfo == null)
			{
				goto IL_0230;
			}
			if (!raceInfo.get_IsForceSoloModeRace())
			{
				num2 = 1;
			}
			else
			{
				RaceInfo raceInfo2 = RaceManager.<RaceInfo>k__BackingField;
				if (!raceInfo2.get_IsForceSoloModeRace())
				{
					goto IL_0230;
				}
				TempData instance = Singleton<TempData>._instance;
				RaceTempData raceData = instance.RaceData;
				if (!raceData.<IsHeroesFinalTeamRaceSetting>k__BackingField)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ X19_v5 (System.Int32)+79A]");
					object obj = 0;
					if (obj == null)
					{
						_ = 1;
					}
					num2 = (int)RaceManager.<RaceInfo>k__BackingField;
					if (num2 == 0)
					{
						goto IL_0292;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v154 @ X8_v3 (System.Int32)+AC]");
					object obj2 = 0;
					object obj3 = obj2 + 1;
					if (obj3 != null)
					{
						goto IL_0230;
					}
				}
				bool flag = IsNotPlayerHorseDynamicCameraSetting();
				num2 = (flag ? 1 : 0) ^ 1;
			}
		}
		else if (raceType > (RaceType)8)
		{
			bool flag2 = raceType == (RaceType)14;
			num2 = 1;
			if (!flag2)
			{
				bool flag3 = raceType == (RaceType)16;
				num2 = 1;
				if (!flag3)
				{
					goto IL_0230;
				}
			}
		}
		else
		{
			object obj4 = raceType - 5;
			if ((nint)obj4 >= 4)
			{
				goto IL_0230;
			}
			object obj5 = obj4 & 0xF;
			num2 = 13 >> (int)obj5;
		}
		goto IL_0292;
		IL_0292:
		return (byte)(num2 & 1) != 0;
		IL_0230:
		num2 = 0;
		goto IL_0292;
	}

	public static bool IsSingleMode(RaceType raceType)
	{
		//IL_0012: Expected Obj, but got I8
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		object obj = (long)raceType & 0xFFFFFFFEL;
		object obj2 = obj - 6;
		return obj2 == null;
	}

	public static RaceType GetRaceType(RaceGroup raceGroup)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_005d: Expected Obj, but got I4
		object obj = raceGroup - 2;
		bool flag = (nint)obj < 17;
		bool flag2 = !flag;
		object obj2 = obj - 17;
		bool flag3 = obj2 == null;
		bool flag4 = !flag3;
		object obj3 = flag2 & flag4;
		if (obj3 == null)
		{
			int num = 37449728 + 1932;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ X9_v2 (System.Int32)+v0 @ X8_v1*4]");
			return (RaceType)0;
		}
		return (RaceType)0;
	}

	public unsafe static int GetTeamBuildingCaptainHorseIndex(HorseData[] horseDataArray, int defaultHorseIndex)
	{
		//IL_00e0: Expected VT, but got Ref
		<>c__DisplayClass93_0 obj = new <>c__DisplayClass93_0();
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkTeamBuildingData workTeamBuildingData = instance.<TeamBuildingData>k__BackingField;
		TeamInfo myTeamInfo = workTeamBuildingData._myTeamInfo;
		MemberInfo captainMemberInfo = myTeamInfo.GetCaptainMemberInfo();
		bool flag = captainMemberInfo == null;
		int result = defaultHorseIndex;
		if (!flag)
		{
			bool flag2 = ((MemberInfo)(object)captainMemberInfo).IsTrainedChara();
			bool flag3 = !flag2;
			result = defaultHorseIndex;
			if (!flag3)
			{
				TrainedCharaData trainedCharaData = captainMemberInfo._trainedCharaData;
				int id = trainedCharaData.get_Id();
				obj.captainTrainedCharaId = id;
				object obj2 = default;
				long captainViewerId = ObscuredLong.op_Implicit((ObscuredLong)(&obj2));
				obj.captainViewerId = captainViewerId;
				Func<HorseData, bool> predicate = obj.<GetTeamBuildingCaptainHorseIndex>b__0;
				object obj3 = Enumerable.FirstOrDefault(horseDataArray, (Func<, >)(object)predicate);
				bool flag4 = obj3 == null;
				result = defaultHorseIndex;
				if (!flag4)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v166 @ X0_v24 (System.Object)+10]");
					result = 0;
				}
			}
		}
		return result;
	}

	public static bool CheckShortCutIn(int skillId)
	{
		TempData instance = Singleton<TempData>._instance;
		RaceTempData raceData = instance.RaceData;
		return raceData.<CutInPlayMode>k__BackingField switch
		{
			CutInPlayMode.LongOnceADay => IsLongSkillCutInTodayPlayed(skillId), 
			CutInPlayMode.Short => true, 
			_ => false, 
		};
	}

	public unsafe static void CheckSkillCutInLastCheckDate()
	{
		//IL_0034: Expected I8, but got VT
		//IL_004f: Expected VT, but got Ref
		//IL_007c: Expected VT, but got Obj
		//IL_0096: Expected VT, but got Obj
		//IL_0184: Expected I8, but got VT
		//IL_01a3: Expected VT, but got Ref
		if (!MonoSingleton<SaveDataManager>.HasInstance())
		{
			return;
		}
		SaveDataManager instance = MonoSingleton<SaveDataManager>.get_Instance();
		ApplicationSettingSaveLoader applicationSettingSaveLoder = instance._applicationSettingSaveLoder;
		long currentCryptoKey = (long)applicationSettingSaveLoder.get_RaceSkillCutInLastCheckUnixTime();
		ObscuredLong obscuredLong = default;
		obscuredLong.currentCryptoKey = currentCryptoKey;
		object obj = default;
		long unixTime = ObscuredLong.op_Implicit((ObscuredLong)(&obj));
		System.DateTime dateTime = TimeUtil.FromUnixTimeToLocaleTime(unixTime);
		DateTime now = System.DateTime.get_Now();
		long value = TimeUtil.ToUnixTime((System.DateTime)now);
		DateTime now2 = System.DateTime.get_Now();
		System.DateTime dateTime2 = (System.DateTime)now2;
		int year = dateTime.get_Year();
		int year2 = dateTime2.get_Year();
		if (year == year2)
		{
			int month = dateTime.get_Month();
			int month2 = dateTime2.get_Month();
			if (month == month2)
			{
				int day = dateTime.get_Day();
				int day2 = dateTime2.get_Day();
				if (day == day2)
				{
					return;
				}
			}
		}
		SaveDataManager instance2 = MonoSingleton<SaveDataManager>.get_Instance();
		ApplicationSettingSaveLoader applicationSettingSaveLoder2 = instance2._applicationSettingSaveLoder;
		long currentCryptoKey2 = (long)ObscuredLong.op_Implicit(value);
		ObscuredLong obscuredLong2 = default;
		obscuredLong2.currentCryptoKey = currentCryptoKey2;
		object obj2 = default;
		applicationSettingSaveLoder2.set_RaceSkillCutInLastCheckUnixTime((ObscuredLong)(&obj2));
		ClearLongSkillCutInTodayPlayedSkillIdArray();
	}

	private static void ClearLongSkillCutInTodayPlayedSkillIdArray()
	{
		if (MonoSingleton<SaveDataManager>.HasInstance())
		{
			SaveDataManager instance = MonoSingleton<SaveDataManager>.get_Instance();
			ApplicationSettingSaveLoader applicationSettingSaveLoder = instance._applicationSettingSaveLoder;
			ObscuredInt[] raceSkillCutInTodayPlayedSkillIdArray = new ObscuredInt[0];
			applicationSettingSaveLoder.set_RaceSkillCutInTodayPlayedSkillIdArray(raceSkillCutInTodayPlayedSkillIdArray);
		}
	}

	public unsafe static bool IsLongSkillCutInTodayPlayed(int skillId)
	{
		//IL_0059: Expected Obj, but got Ref
		int num;
		if (MonoSingleton<SaveDataManager>.HasInstance())
		{
			ObscuredInt obscuredInt = ObscuredInt.op_Implicit(skillId);
			SaveDataManager instance = MonoSingleton<SaveDataManager>.get_Instance();
			ApplicationSettingSaveLoader applicationSettingSaveLoder = instance._applicationSettingSaveLoder;
			ObscuredInt[] raceSkillCutInTodayPlayedSkillIdArray = applicationSettingSaveLoder.get_RaceSkillCutInTodayPlayedSkillIdArray();
			bool flag = Enumerable.Contains(raceSkillCutInTodayPlayedSkillIdArray, (object)(&obscuredInt));
			num = (flag ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		return (byte)(num & 1) != 0;
	}

	public unsafe static void SaveLongSkillCutInTodayPlayed(int skillId)
	{
		//IL_0094: Expected Obj, but got Ref
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected I4, but got Unknown
		if (MonoSingleton<SaveDataManager>.HasInstance() && !IsLongSkillCutInTodayPlayed(skillId))
		{
			SaveDataManager instance = MonoSingleton<SaveDataManager>.get_Instance();
			ApplicationSettingSaveLoader applicationSettingSaveLoder = instance._applicationSettingSaveLoder;
			ObscuredInt[] raceSkillCutInTodayPlayedSkillIdArray = applicationSettingSaveLoder.get_RaceSkillCutInTodayPlayedSkillIdArray();
			int num = raceSkillCutInTodayPlayedSkillIdArray.Length;
			int newSize = num + 1;
			ObscuredInt[] array = default;
			Array.Resize<ObscuredInt>((object)(&array), newSize);
			ObscuredInt obscuredInt = ObscuredInt.op_Implicit(skillId);
			bool fakeValueActive = obscuredInt.fakeValueActive;
			obscuredInt.fakeValueActive = fakeValueActive;
			int num2 = array.Length;
			bool fakeValueActive2 = obscuredInt.fakeValueActive;
			int num3 = num2 - 1;
			int num4 = num3 * 20;
			int num5 = array + num4;
			SaveDataManager instance2 = MonoSingleton<SaveDataManager>.get_Instance();
			ApplicationSettingSaveLoader applicationSettingSaveLoder2 = instance2._applicationSettingSaveLoder;
			applicationSettingSaveLoder2.set_RaceSkillCutInTodayPlayedSkillIdArray(array);
			SaveDataManager instance3 = MonoSingleton<SaveDataManager>.get_Instance();
			instance3.Save();
		}
	}

	public static bool GetRawScore(TeamStadiumResultScoreData[] scoreArray, ConditionType condition, out int rawScore, out int rawScoreId)
	{
		int num = scoreArray.Length;
		bool flag = num < 0;
		bool flag2 = num == 0;
		int num2 = num ^ num;
		int num3 = num & num2;
		bool flag3 = num3 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		bool flag6 = flag4 & flag5;
		bool flag7 = num < 1;
		bool result = flag6;
		if (flag7)
		{
			goto IL_020c;
		}
		int num4 = 0;
		bool flag8 = flag6;
		TeamStadiumResultScoreData teamStadiumResultScoreData;
		TeamStadiumRawScore teamStadiumRawScore;
		while (true)
		{
			teamStadiumResultScoreData = scoreArray[num4];
			MasterDataManager instance = Singleton<MasterDataManager>._instance;
			MasterTeamStadiumRawScore masterTeamStadiumRawScore = instance.<masterTeamStadiumRawScore>k__BackingField;
			int raw_score_id = teamStadiumResultScoreData.raw_score_id;
			teamStadiumRawScore = masterTeamStadiumRawScore.Get(raw_score_id);
			if (teamStadiumRawScore != null)
			{
				int conditionType = teamStadiumRawScore.ConditionType;
				if (conditionType == (int)condition)
				{
					break;
				}
			}
			int num5 = scoreArray.Length;
			num4++;
			int num6 = num4 - num5;
			bool flag9 = num6 < 0;
			int num7 = num4 ^ num5;
			int num8 = num4 ^ num6;
			int num9 = num7 & num8;
			bool flag10 = num9 < 0;
			bool flag11 = flag9 == flag10;
			bool flag12 = !flag11;
			bool flag13 = num4 < num5;
			result = flag12;
			flag8 = flag12;
			if (!flag13)
			{
				goto IL_020c;
			}
		}
		int rawScore2 = GetRawScore(teamStadiumResultScoreData);
		rawScore.m_value = rawScore2;
		int value = teamStadiumRawScore.Id;
		result = flag8;
		goto IL_0266;
		IL_0266:
		rawScoreId.m_value = value;
		return result;
		IL_020c:
		rawScore.m_value = 0;
		value = 0;
		goto IL_0266;
	}

	public static int GetRawScore(TeamStadiumResultScoreData score)
	{
		IEnumerable<TeamStadiumResultBonusData> bonus_array = (IEnumerable<TeamStadiumResultBonusData>)(object)score.bonus_array;
		int score2 = score.score;
		int num;
		if (bonus_array == null)
		{
			num = 0;
		}
		else
		{
			Func<, > func = <>c.static_50;
			if (func == null)
			{
				object obj = <>c.<>9;
				func = (Func<, >)(object)(<>c.static_50 = ((<>c)obj).<GetRawScore>b__100_0);
			}
			num = Enumerable.Sum<TeamStadiumResultBonusData>(bonus_array, func);
		}
		return score2 - num;
	}

	public static bool IsUraFinalRace(int singleRaceProgramId)
	{
		//IL_0024: Expected I4, but got Obj
		SingleModeRouteRace masterSingleModeRouteRace = GetMasterSingleModeRouteRace(singleRaceProgramId);
		bool flag = masterSingleModeRouteRace == null;
		bool result = (byte)(int)masterSingleModeRouteRace != 0;
		if (!flag)
		{
			int targetType = masterSingleModeRouteRace.TargetType;
			if (targetType == 3)
			{
				int conditionType = masterSingleModeRouteRace.ConditionType;
				int num = conditionType - 1;
				bool flag2 = num == 0;
				result = flag2;
			}
			else
			{
				result = false;
			}
		}
		return result;
	}

	public static bool IsPlayingVenusScenarioRaceWithGM()
	{
		if (IsPlayingGrandMaster())
		{
			return true;
		}
		return IsPlayingVenusScenarioRace();
	}

	public static bool IsPlayingVenusScenarioRace()
	{
		//IL_010c: Expected Obj, but got I4
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkSingleModeData workSingleModeData = instance.<SingleMode>k__BackingField;
		if (workSingleModeData._isPlaying)
		{
			ScenarioId scenarioId = workSingleModeData.GetScenarioId();
			if (scenarioId == ScenarioId.Venus)
			{
				PlayingState playingState = workSingleModeData.get_PlayingState();
				if (playingState != (PlayingState)13)
				{
					PlayingState playingState2 = workSingleModeData.get_PlayingState();
					if (playingState2 != (PlayingState)14)
					{
						PlayingState playingState3 = workSingleModeData.get_PlayingState();
						object obj = playingState3 - 15;
						return obj == null;
					}
				}
				return true;
			}
		}
		return false;
	}

	public static bool IsPlayingGrandMaster()
	{
		//IL_029b: Expected I4, but got Obj
		//IL_019a: Expected Obj, but got I
		//IL_01ca: Expected Obj, but got I
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected Obj, but got Unknown
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkSingleModeData workSingleModeData = instance.<SingleMode>k__BackingField;
		bool result;
		if (workSingleModeData._isPlaying)
		{
			ScenarioId scenarioId = workSingleModeData.GetScenarioId();
			if (scenarioId == ScenarioId.Venus)
			{
				SingleModeTurn currentMasterTurn = workSingleModeData.GetCurrentMasterTurn();
				int year = currentMasterTurn.Year;
				if (year == 4)
				{
					PlayingState playingState = workSingleModeData.get_PlayingState();
					if (playingState != PlayingState.Finished)
					{
						PlayingState playingState2 = workSingleModeData.get_PlayingState();
						if (playingState2 != PlayingState.LogChecked)
						{
							PlayingState playingState3 = workSingleModeData.get_PlayingState();
							if (playingState3 != (PlayingState)4)
							{
								goto IL_01f4;
							}
						}
					}
					WorkDataManager instance2 = Singleton<WorkDataManager>._instance;
					WorkSingleModeData workSingleModeData2 = instance2.<SingleMode>k__BackingField;
					IEnumerable<SingleModeRouteRace> targetRaceEnumerable = workSingleModeData2.GetTargetRaceEnumerable(includeDeleted: false, includeVanished: false);
					Func<, > func = <>c.static_58;
					if (func == null)
					{
						object obj = <>c.<>9;
						func = (Func<, >)(object)(<>c.static_58 = ((<>c)obj).<IsPlayingGrandMaster>b__104_0);
					}
					object obj2 = Enumerable.FirstOrDefault(targetRaceEnumerable, func);
					bool flag = obj2 == null;
					result = (byte)(int)obj2 != 0;
					if (!flag)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ X0_v27 (System.Object)+1C]");
						object obj3 = 0;
						if ((nint)obj3 != 3)
						{
							goto IL_01f4;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ X0_v27 (System.Object)+2C]");
						object obj4 = 0;
						object obj5 = obj4 - 1;
						bool flag2 = obj5 == null;
						result = flag2;
					}
					goto IL_026d;
				}
			}
		}
		goto IL_01f4;
		IL_026d:
		return result;
		IL_01f4:
		result = false;
		goto IL_026d;
	}

	private static bool IsNotDispGradeSingle(Grade grade)
	{
		//IL_00b2: Expected Obj, but got I4
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkSingleModeData workSingleModeData = instance.<SingleMode>k__BackingField;
		switch (workSingleModeData.GetScenarioId())
		{
		case ScenarioId.Venus:
			return IsPlayingVenusGUR(grade);
		case ScenarioId.Mecha:
		{
			object obj = grade - 1000;
			return obj == null;
		}
		case ScenarioId.Arc:
			return IsPlayingArcRace(grade);
		default:
			return false;
		}
	}

	public static bool IsPlayingVenusGUR(Grade grade)
	{
		//IL_006c: Expected Obj, but got I4
		//IL_0089: Expected Obj, but got I4
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkSingleModeData workSingleModeData = instance.<SingleMode>k__BackingField;
		if (workSingleModeData._isPlaying)
		{
			ScenarioId scenarioId = workSingleModeData.GetScenarioId();
			object obj = scenarioId - 5;
			bool flag = obj == null;
			object obj2 = grade - 1000;
			bool flag2 = obj2 == null;
			return flag2 & flag;
		}
		return false;
	}

	public static bool IsPlayingArcRace(Grade grade)
	{
		//IL_006c: Expected Obj, but got I4
		//IL_0089: Expected Obj, but got I4
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkSingleModeData workSingleModeData = instance.<SingleMode>k__BackingField;
		if (workSingleModeData._isPlaying)
		{
			ScenarioId scenarioId = workSingleModeData.GetScenarioId();
			object obj = scenarioId - 6;
			bool flag = obj == null;
			object obj2 = grade - 1000;
			bool flag2 = obj2 == null;
			return flag2 & flag;
		}
		return false;
	}

	public static bool IsNeedPlaySingleModeLegendRaceOverRunCutIn()
	{
		//IL_00ce: Expected Obj, but got I4
		//IL_00eb: Expected Obj, but got I4
		//IL_0108: Expected Obj, but got I4
		//IL_0124: Expected Obj, but got I4
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected I4, but got Unknown
		if (SingleModeScenarioLegendUtils.IsPlayingFinalLegendRace() && !IsNotPlayerHorseDynamicCameraSetting())
		{
			RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
			if (raceInfo.GetPlayerHorseFinishOrder(isValidOverride: false) == 0)
			{
				BgSeason bgSeason = raceInfo.<Season>k__BackingField;
				Time time = raceInfo.<Time>k__BackingField;
				Weather weather = raceInfo.<Weather>k__BackingField;
				object obj = bgSeason - 4;
				bool flag = obj == null;
				object obj2 = weather - 1;
				bool flag2 = obj2 == null;
				object obj3 = time - 2;
				bool flag3 = obj3 == null;
				object obj4 = flag & flag2;
				return (byte)((obj4 & flag3) ? 1 : 0) != 0;
			}
		}
		return false;
	}

	public static bool CheckSingleModeLegendRaceOverRunRaceSeasonWeather(BgSeason season, Weather weather, Time time)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0048: Expected Obj, but got I4
		//IL_0064: Expected Obj, but got I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected I4, but got Unknown
		object obj = season - 4;
		bool flag = obj == null;
		object obj2 = weather - 1;
		bool flag2 = obj2 == null;
		object obj3 = time - 2;
		bool flag3 = obj3 == null;
		object obj4 = flag & flag2;
		return (byte)((obj4 & flag3) ? 1 : 0) != 0;
	}

	public static bool IsNeedPlaySingleModeBcRaceOverRunCutIn()
	{
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		int programId = raceInfo.<SingleRaceProgramId>k__BackingField;
		if (!SingleModeScenarioBreedersUtils.IsBcRaceProgramId(programId) || IsNotPlayerHorseDynamicCameraSetting())
		{
			return false;
		}
		int playerHorseFinishOrder = raceInfo.GetPlayerHorseFinishOrder(isValidOverride: false);
		return playerHorseFinishOrder == 0;
	}

	public static bool IsNeedPlaySingleModeRaceOverRunCutIn()
	{
		if (IsNeedPlaySingleModeLegendRaceOverRunCutIn())
		{
			return true;
		}
		return IsNeedPlaySingleModeBcRaceOverRunCutIn();
	}

	public static bool IsGateInDemo(RaceInfo info)
	{
		//IL_0075: Expected Obj, but got I4
		//IL_009c: Expected Obj, but got I4
		//IL_00b8: Expected Obj, but got I4
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected I4, but got Unknown
		Grade grade = info.get_Grade();
		if (grade == Grade.Grade1)
		{
			goto IL_0032;
		}
		RaceType raceType = info.<RaceType>k__BackingField;
		bool flag = raceType < (RaceType)16;
		bool flag2 = !flag;
		object obj = raceType - 16;
		bool flag3 = obj == null;
		bool flag4 = !flag3;
		object obj2 = flag2 & flag4;
		bool result;
		if (obj2 == null)
		{
			object obj3 = 1 << (int)raceType;
			int num = obj3 & 0x14120;
			bool flag5 = num == 0;
			bool flag6 = !flag5;
			result = true;
			if (flag6)
			{
				goto IL_01b3;
			}
			if (raceType == (RaceType)6)
			{
				int programId = info.<SingleRaceProgramId>k__BackingField;
				SingleModeRouteRace masterSingleModeRouteRace = GetMasterSingleModeRouteRace(programId);
				if (masterSingleModeRouteRace != null)
				{
					int targetType = masterSingleModeRouteRace.TargetType;
					if (targetType == 3)
					{
						int conditionType = masterSingleModeRouteRace.ConditionType;
						if (conditionType == 1)
						{
							goto IL_0032;
						}
					}
				}
			}
		}
		result = false;
		goto IL_01b3;
		IL_01b3:
		return result;
		IL_0032:
		result = true;
		goto IL_01b3;
	}

	public static bool IsGateInDemoTeamType(RaceInfo info)
	{
		//IL_003a: Expected Obj, but got I4
		//IL_00c0: Expected Obj, but got I4
		RaceType raceType = info.<RaceType>k__BackingField;
		bool flag = raceType < (RaceType)8;
		bool flag2 = !flag;
		object obj = raceType - 8;
		bool flag3 = obj == null;
		if (raceType > (RaceType)8)
		{
			if (raceType == (RaceType)16 || raceType == (RaceType)14)
			{
				goto IL_0107;
			}
		}
		else
		{
			bool flag4 = !flag3;
			object obj2 = flag2 & flag4;
			if (obj2 == null)
			{
				int num = 1 << (int)raceType;
				if ((num & 0x1A0) != 0)
				{
					goto IL_0107;
				}
			}
		}
		goto IL_0140;
		IL_0107:
		HorseData[] array = info.<PlayerTeamMemberArray>k__BackingField;
		int num2 = array.Length;
		if (num2 <= 1)
		{
			goto IL_0140;
		}
		return true;
		IL_0140:
		return false;
	}

	public static bool IsGateInDemoChampionsType(RaceInfo info)
	{
		//IL_0020: Expected Obj, but got I4
		RaceType raceType = info.<RaceType>k__BackingField;
		object obj = raceType - 5;
		return obj == null;
	}

	public static bool IsGateInDemoHeroesType(RaceType raceType)
	{
		//IL_000e: Expected Obj, but got I4
		object obj = raceType - 16;
		return obj == null;
	}

	public static bool IsSkipToResult()
	{
		//IL_0030: Expected Obj, but got I4
		if (MonoSingleton<RaceManager>.HasInstance())
		{
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			Mode raceBootMode = instance.get_RaceBootMode();
			object obj = raceBootMode - 4;
			return obj == null;
		}
		return false;
	}

	public static bool IsNeedGoalCapture(Mode bootMode)
	{
		//IL_000e: Expected Obj, but got I4
		object obj = bootMode - 3;
		return obj == null;
	}

	public static bool IsNeedGoalCapture()
	{
		//IL_002e: Expected Obj, but got I4
		if (MonoSingleton<RaceManager>.HasInstance())
		{
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			Mode raceBootMode = instance.get_RaceBootMode();
			object obj = raceBootMode - 3;
			return obj == null;
		}
		return false;
	}

	public static bool IsCommercial()
	{
		//IL_002e: Expected Obj, but got I4
		if (MonoSingleton<RaceManager>.HasInstance())
		{
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			Mode raceBootMode = instance.get_RaceBootMode();
			object obj = raceBootMode - 5;
			return obj == null;
		}
		return false;
	}

	public static void Get3DSoundMinMaxDistance(string cueName, out float minDistance, out float maxDistance)
	{
		minDistance.m_value = 0f;
		maxDistance.m_value = 0f;
		if (!MonoSingleton<RaceManager>.HasInstance())
		{
			return;
		}
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		RaceLoaderManager raceLoaderManager = instance.<RaceLoader>k__BackingField;
		RaceSoundParamData raceSoundParamData = raceLoaderManager.get_RaceSoundParamData();
		if (raceSoundParamData == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(cueName))
		{
			goto IL_0161;
		}
		float value;
		if (cueName.Contains("far"))
		{
			float farMinDistance = raceSoundParamData.FarMinDistance;
			minDistance.m_value = farMinDistance;
			value = raceSoundParamData.FarMaxDistance;
		}
		else
		{
			if (!cueName.Contains("mid"))
			{
				goto IL_0161;
			}
			float midMinDistance = raceSoundParamData.MidMinDistance;
			minDistance.m_value = midMinDistance;
			value = raceSoundParamData.MidMaxDistance;
		}
		goto IL_01d0;
		IL_01d0:
		maxDistance.m_value = value;
		return;
		IL_0161:
		float nearMinDistance = raceSoundParamData.NearMinDistance;
		minDistance.m_value = nearMinDistance;
		value = raceSoundParamData.NearMaxDistance;
		goto IL_01d0;
	}

	public static RaceSingleModeTeamStatus GetTeamStatusBonus(int teamRank)
	{
		//IL_01d6: Expected Obj, but got I4
		//IL_008e: Expected Obj, but got I
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected I4, but got Unknown
		//IL_00f9: Expected Obj, but got I
		int num4;
		if (teamRank != 0 && Singleton<MasterDataManager>.HasInstance())
		{
			MasterDataManager instance = Singleton<MasterDataManager>._instance;
			MasterRaceSingleModeTeamStatus masterRaceSingleModeTeamStatus = instance.<masterRaceSingleModeTeamStatus>k__BackingField;
			Dictionary<int, RaceSingleModeTeamStatus> dictionary = masterRaceSingleModeTeamStatus.get_dictionary();
			global::ValueCollection<int, RaceSingleModeTeamStatus> values = dictionary.get_Values();
			Func<RaceSingleModeTeamStatus, int> func = <>c.static_60;
			if (func == null)
			{
				object obj = <>c.<>9;
				func = (<>c.static_60 = ((<>c)obj).<GetTeamStatusBonus>b__121_0);
			}
			IOrderedEnumerable<RaceSingleModeTeamStatus> source = Enumerable.OrderBy((IEnumerable<RaceSingleModeTeamStatus>)(object)values, func);
			object obj2 = Enumerable.ToArray((IEnumerable<RaceSingleModeTeamStatus>)source);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ X0_v22 (System.Object)+18]");
			object obj3 = 0;
			if ((nint)obj3 >= 1)
			{
				int num = 0;
				while (true)
				{
					int num2 = num << 3;
					int num3 = obj2 + num2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ X8_v28 (System.Int32)+20]");
					num4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ X8_v3 (System.Int32)+14]");
					object obj4 = 0;
					if ((nint)obj4 > teamRank)
					{
						break;
					}
					num++;
					if ((nint)obj3 == num)
					{
						goto IL_0142;
					}
				}
				goto IL_01d1;
			}
		}
		goto IL_0142;
		IL_0142:
		num4 = 0;
		goto IL_01d1;
		IL_01d1:
		return (RaceSingleModeTeamStatus)num4;
	}

	public static bool IsUseSweatCharaColorType(CharaColorType colorType)
	{
		return colorType == CharaColorType.Null;
	}

	public static void SendChallengeMatchRaceEnd(int challengeMatchRaceId, System.Action onComplete)
	{
		//IL_009d: Expected Obj, but got I
		//IL_00ad: Expected Obj, but got I
		//IL_00bd: Expected Obj, but got I
		<>c__DisplayClass123_0 obj;
		while (true)
		{
			obj = new <>c__DisplayClass123_0();
			obj.onComplete = (Action)(object)onComplete;
			RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
			if (raceInfo == null)
			{
				Action onComplete2 = obj.onComplete;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ X8_v11 (Action)+18]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ X8_v11 (Action)+40]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ X8_v11 (Action)+28]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v107 @ X2_v1 (should have been resolved before IL gen)");
				continue;
			}
			break;
		}
		ChallengeMatchRaceEndRequest challengeMatchRaceEndRequest = new ChallengeMatchRaceEndRequest();
		challengeMatchRaceEndRequest.challenge_match_race_id = challengeMatchRaceId;
		Action<ChallengeMatchRaceEndResponse> onSuccess = obj.<SendChallengeMatchRaceEnd>b__0;
		((RequestBase<ChallengeMatchRaceEndResponse>)(object)challengeMatchRaceEndRequest).Send(onSuccess, (Action<, >)null, true, true, false, false, false);
	}

	public static void InitRaceInfoBorderTime(RaceInfo raceInfo)
	{
		if (raceInfo != null)
		{
			RaceParamDefine paramDefine = ResourceManager.LoadOnView<RaceParamDefine>("Race/RaceMain/ast_race_paramdefine", ViewId.None);
			raceInfo.InitBaseSpeed(paramDefine);
			raceInfo.InitBorderTime(paramDefine);
		}
	}

	public static int GetOverRunFinishOrder(int horseIndex, int finishOrder, RaceInfo raceInfo)
	{
		if (raceInfo != null)
		{
			int playerHorseIndex = raceInfo.get_PlayerHorseIndex();
			bool flag = playerHorseIndex != horseIndex;
			int result = finishOrder;
			if (!flag)
			{
				RaceGimmickType raceGimmickType = raceInfo.<MainStoryRaceGimmickType>k__BackingField;
				bool flag2 = raceGimmickType != RaceGimmickType.Special_00;
				result = finishOrder;
				if (!flag2)
				{
					bool flag3 = raceInfo.<IsMainStoryRaceMatchGimmick>k__BackingField;
					bool flag4 = !flag3;
					bool flag5 = !flag4;
					result = finishOrder;
					if (!flag5)
					{
						result = 0;
					}
				}
			}
			return result;
		}
		throw horseIndex;
	}

	public static List<HorseData> GetRaceResultHorseDataList(HorseData[] horseDataArray, string raceScenario)
	{
		if (horseDataArray != null)
		{
			if (horseDataArray.Length != 0 && !string.IsNullOrEmpty(raceScenario))
			{
				RaceSimulateImporterBase64 raceSimulateImporterBase = new RaceSimulateImporterBase64(raceScenario);
				raceSimulateImporterBase.Import();
				int num = horseDataArray.Length;
				if (num >= 1)
				{
					RaceSimulateData raceSimulateData = raceSimulateImporterBase.<ImportedSimData>k__BackingField;
					int num2 = 0;
					int num3;
					do
					{
						raceSimulateData.GetResult(num2, out var finishOrder, out var finishTime, out var finishTimeRaw, out var finishDiffTime);
						num3 = horseDataArray.Length;
						HorseData horseData = horseDataArray[num2];
						num2++;
						horseData.FinishOrder = finishOrder;
						horseData.FinishTimeRaw = finishTimeRaw;
						horseData.FinishTimeScaled = finishTime;
						horseData.FinishDiffTimeFromPrev = finishDiffTime;
					}
					while (num2 < num3);
				}
			}
			return Enumerable.ToList(horseDataArray);
		}
		return null;
	}

	public static IHorseRaceInfo GetGoalCaptureHorse()
	{
		nint num = 0;
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		return instance.GetHorseInfoByFinishOrder(0);
	}

	public static bool IsUmaine(RaceType raceType, HorseData horseData)
	{
		if (raceType == (RaceType)16)
		{
			WorkDataManager instance = Singleton<WorkDataManager>._instance;
			WorkHeroesData workHeroesData = instance.<HeroesData>k__BackingField;
			FinalCurrentRaceInfo finalCurrentRace = workHeroesData._finalCurrentRace;
			if (finalCurrentRace.IsValid())
			{
				FinalRoundInfo finalRoundInfo = finalCurrentRace.<RoundInfo>k__BackingField;
				int gateNo = horseData.get_GateNo();
				return finalRoundInfo.IsUmaineGeteNo(gateNo);
			}
		}
		return false;
	}

	public static SingleModeAudienceOverwrite GetAudienceOverwriteData(RaceType raceType, Grade grade)
	{
		//IL_00e0: Expected Obj, but got I8
		object obj = (long)raceType & 0xFFFFFFFEL;
		if ((nint)obj == 6)
		{
			WorkDataManager instance = Singleton<WorkDataManager>._instance;
			WorkSingleModeData workSingleModeData = instance.<SingleMode>k__BackingField;
			WorkSingleModeCharaData workSingleModeCharaData = workSingleModeData.<Character>k__BackingField;
			if (workSingleModeCharaData != null)
			{
				int charaId = workSingleModeCharaData.get_CharaId();
				int currentTurn = workSingleModeData.GetCurrentTurn();
				ScenarioId scenarioId = workSingleModeData.GetScenarioId();
				MasterDataManager instance2 = Singleton<MasterDataManager>._instance;
				MasterSingleModeAudienceOverwrite masterSingleModeAudienceOverwrite = instance2.<masterSingleModeAudienceOverwrite>k__BackingField;
				return masterSingleModeAudienceOverwrite.GetAudienceOverwrite(charaId, grade, currentTurn, (int)scenarioId);
			}
		}
		return null;
	}

	public static bool IsNoAudience(Audience audience)
	{
		return audience == Audience.None;
	}

	public static bool IsNoCrowdSound(CrowdSoundType crowdSoundType)
	{
		//IL_0028: Expected Obj, but got I4
		//IL_004f: Expected Obj, but got I4
		bool flag = crowdSoundType < CrowdSoundType.Clap;
		bool flag2 = !flag;
		object obj = crowdSoundType - 5;
		bool flag3 = obj == null;
		bool flag4 = !flag3;
		object obj2 = flag2 & flag4;
		if (obj2 == null)
		{
			int num = 35 >> (int)crowdSoundType;
			return (byte)(num & 1) != 0;
		}
		return false;
	}

	public static bool IsEntryRestriction(Audience audience)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		object obj = audience - 70;
		bool flag = obj == null;
		object obj2 = audience - 80;
		bool flag2 = obj2 == null;
		return flag | flag2;
	}

	public static bool IsBCRace(Audience audience)
	{
		//IL_000e: Expected Obj, but got I4
		object obj = audience - 4;
		return obj == null;
	}

	private static CrowdSoundType GetCrowdSoundTypeWithOverwrite(RaceType raceType, Grade grade, CrowdSoundType originCrowdSoundType)
	{
		//IL_0059: Expected VT, but got Obj
		SingleModeAudienceOverwrite audienceOverwriteData = GetAudienceOverwriteData(raceType, grade);
		bool flag = audienceOverwriteData == null;
		CrowdSoundType result = originCrowdSoundType;
		if (!flag)
		{
			int crowdSoundType = audienceOverwriteData.CrowdSoundType;
			int num = crowdSoundType + 1;
			bool flag2 = num == 0;
			result = originCrowdSoundType;
			if (!flag2)
			{
				Type typeFromHandle = System.Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(CrowdSoundType));
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
				object obj = default;
				bool flag3 = Enum.IsDefined(typeFromHandle, obj);
				bool flag4 = !flag3;
				result = originCrowdSoundType;
				if (!flag4)
				{
					result = (CrowdSoundType)audienceOverwriteData.CrowdSoundType;
				}
			}
		}
		return result;
	}

	public static CrowdSoundType GetCrowdType(RaceInfo raceInfo, bool isRaceCrowd)
	{
		//IL_003f: Expected Obj, but got I4
		Audience audienceTypeWithoutOverwrite = RaceLoaderCourseAudience.GetAudienceTypeWithoutOverwrite(raceInfo, isRaceCrowd);
		int originCrowdSoundType;
		if (audienceTypeWithoutOverwrite > Audience.EntryRestriction)
		{
			object obj = audienceTypeWithoutOverwrite - 90;
			int num = ((obj == null) ? 1 : (1 + 1));
			originCrowdSoundType = ((audienceTypeWithoutOverwrite != Audience.EntryRestrictionHard) ? num : 3);
		}
		else if (audienceTypeWithoutOverwrite <= Audience.Normal)
		{
			if (audienceTypeWithoutOverwrite != Audience.None)
			{
				bool flag = audienceTypeWithoutOverwrite == Audience.Normal;
				originCrowdSoundType = 3;
				if (!flag)
				{
					goto IL_0190;
				}
			}
			else
			{
				originCrowdSoundType = 0;
			}
		}
		else if (audienceTypeWithoutOverwrite != Audience.SoldOut)
		{
			bool flag2 = audienceTypeWithoutOverwrite == Audience.EntryRestriction;
			originCrowdSoundType = 3;
			if (!flag2)
			{
				goto IL_0190;
			}
		}
		else
		{
			originCrowdSoundType = 4;
		}
		goto IL_00af;
		IL_0190:
		originCrowdSoundType = 2;
		goto IL_00af;
		IL_00af:
		RaceType raceType = raceInfo.<RaceType>k__BackingField;
		Grade grade = raceInfo.get_Grade();
		return GetCrowdSoundTypeWithOverwrite(raceType, grade, (CrowdSoundType)originCrowdSoundType);
	}

	private static CrowdSoundType GetCrowdSoundTypeByAudience(Audience audienceType)
	{
		//IL_002e: Expected Obj, but got I4
		if (audienceType > Audience.EntryRestriction)
		{
			object obj = audienceType - 90;
			int result = ((obj == null) ? 1 : (1 + 1));
			if (audienceType == Audience.EntryRestrictionHard)
			{
				return CrowdSoundType.M;
			}
			return (CrowdSoundType)result;
		}
		switch (audienceType)
		{
		case Audience.Normal:
		case Audience.EntryRestriction:
			return CrowdSoundType.M;
		default:
			return CrowdSoundType.S;
		case Audience.None:
			return CrowdSoundType.None;
		case Audience.SoldOut:
			return CrowdSoundType.L;
		}
	}

	public static JikkyoBaseType GetLoadJikkyoBaseType()
	{
		if (IsPlayingGrandMaster() || IsPlayingVenusScenarioRace())
		{
			return JikkyoBaseType.Venus;
		}
		return default;
	}

	public static bool IsNeedDownloadRealFanfare()
	{
		SaveDataManager instance = MonoSingleton<SaveDataManager>.get_Instance();
		ApplicationSettingSaveLoader applicationSettingSaveLoder = instance._applicationSettingSaveLoder;
		ObscuredBool isFanfareGameOriginalSound = applicationSettingSaveLoder.get_IsFanfareGameOriginalSound();
		if (ObscuredBool.op_Implicit(isFanfareGameOriginalSound))
		{
			return false;
		}
		return IsExistMissingRealFanfareAsset();
	}

	public static bool IsExistMissingRealFanfareAsset()
	{
		AssetManagerQuery assetManagerQuery = AssetManager.<DB>k__BackingField;
		int num = assetManagerQuery.QueryCountForAnyGroup(64, 0);
		bool flag = num < 0;
		bool flag2 = num == 0;
		int num2 = num ^ num;
		int num3 = num & num2;
		bool flag3 = num3 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		return flag4 & flag5;
	}

	public static bool IsUseSkillEffectCaterogy(SkillCategory category)
	{
		//IL_000e: Expected Obj, but got I4
		object obj = category + 1;
		bool flag = obj == null;
		return !flag;
	}

	public static LaneType CalcLaneFromLaneMax(float laneDistance)
	{
		//IL_0094: Invalid comparison between F4 and I4
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		float num = raceInfo.<LaneDistanceMax>k__BackingField;
		float num2 = num - laneDistance;
		if (num2 > 0.2f)
		{
			if (num2 > 0.4f)
			{
				bool flag = num2 < 0.6f;
				bool flag2 = !flag;
				float num3 = num2 - 0.6f;
				bool flag3 = num3 == 0f;
				bool flag4 = !flag2;
				return (flag4 | flag3) ? LaneType.Naka : LaneType.Uti;
			}
			return LaneType.Soto;
		}
		return LaneType.Oosoto;
	}

	public static ProperGrade CalcProperGradeDistance(IProperDistanceAccessor properAccessor, CourseDistanceType distanceType)
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_00a8: Expected I, but got Obj
		//IL_02e7: Expected I, but got Obj
		//IL_02f7: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_02b0: Expected Obj, but got I
		//IL_035b: Expected I, but got Obj
		//IL_036b: Expected Obj, but got I
		//IL_00bd: Expected Obj, but got I
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_0324: Expected Obj, but got I
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_03cf: Expected I, but got Obj
		//IL_03df: Expected Obj, but got I
		//IL_0134: Expected Obj, but got I
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		//IL_0398: Expected Obj, but got I
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		//IL_043e: Expected Obj, but got I
		//IL_0459: Expected Obj, but got I4
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Expected Obj, but got Unknown
		//IL_04a8: Expected Obj, but got I4
		//IL_01ab: Expected Obj, but got I
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected Obj, but got Unknown
		//IL_040c: Expected Obj, but got I
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected Obj, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected Obj, but got Unknown
		//IL_0275: Expected Obj, but got I
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Expected I4, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Expected Obj, but got Unknown
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Expected Obj, but got Unknown
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected Obj, but got Unknown
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected Obj, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected Obj, but got Unknown
		while (true)
		{
			nint num = (nint)properAccessor;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ X8_v3 (Il2CppClass<StandaloneSimulator.IProperDistanceAccessor>)+12E]");
			object obj = 0;
			if (obj == null)
			{
				goto IL_0099;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ X8_v3 (Il2CppClass<StandaloneSimulator.IProperDistanceAccessor>)+B0]");
			object obj2 = 0;
			object obj3 = obj2 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ X10_v25-8]");
				object obj4 = 0;
				if (obj4 == typeof(IProperDistanceAccessor))
				{
					break;
				}
				obj--;
				obj3 += 16;
				if ((nint)obj != 1)
				{
					continue;
				}
				goto IL_0099;
			}
			goto IL_02d2;
			IL_042e:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v421 @ X0_v12+8]");
			object obj5 = 0;
			ProperGrade properDistanceLong = properAccessor.get_ProperDistanceLong();
			object obj6 = distanceType - 1;
			bool flag = (nint)obj6 < 3;
			bool flag2 = !flag;
			object obj7 = obj6 - 3;
			bool flag3 = obj7 == null;
			bool flag4 = !flag3;
			object obj8 = flag2 & flag4;
			if (obj8 != null)
			{
				break;
			}
			int num2 = 37449728 + 1828;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v148 @ X9_v10 (System.Int32)+v164 @ X8_v15]");
			object obj9 = 0;
			object obj10 = obj9 << 2;
			int num3 = 149102332 + obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v143 @ X10_v6 (System.Int32) (should have been resolved before IL gen)");
			continue;
			IL_01fa:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
			nint num4 = 3;
			goto IL_042e;
			IL_0099:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
			num4 = unchecked((nint)null);
			goto IL_02d2;
			IL_02d2:
			ProperGrade properDistanceShort = properAccessor.get_ProperDistanceShort();
			nint num5 = (nint)properAccessor;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v193 @ X8_v6 (Il2CppClass<StandaloneSimulator.IProperDistanceAccessor>)+12E]");
			object obj11 = 0;
			if (obj11 == null)
			{
				goto IL_010c;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v193 @ X8_v6 (Il2CppClass<StandaloneSimulator.IProperDistanceAccessor>)+B0]");
			object obj12 = 0;
			object obj13 = obj12 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ X10_v20-8]");
				object obj14 = 0;
				if (obj14 == typeof(IProperDistanceAccessor))
				{
					break;
				}
				obj11--;
				obj13 += 16;
				if ((nint)obj11 != 1)
				{
					continue;
				}
				goto IL_010c;
			}
			goto IL_0346;
			IL_0183:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
			num4 = 2;
			goto IL_03ba;
			IL_03ba:
			ProperGrade properDistanceMiddle = properAccessor.get_ProperDistanceMiddle();
			nint num6 = (nint)properAccessor;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v353 @ X8_v12 (Il2CppClass<StandaloneSimulator.IProperDistanceAccessor>)+12E]");
			object obj15 = 0;
			if (obj15 == null)
			{
				goto IL_01fa;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v353 @ X8_v12 (Il2CppClass<StandaloneSimulator.IProperDistanceAccessor>)+B0]");
			object obj16 = 0;
			object obj17 = obj16 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v395 @ X10_v10-8]");
				object obj18 = 0;
				if (obj18 == typeof(IProperDistanceAccessor))
				{
					break;
				}
				obj15--;
				obj17 += 16;
				if ((nint)obj15 != 1)
				{
					continue;
				}
				goto IL_01fa;
			}
			object obj19 = obj17;
			object obj20 = obj19 + 3;
			object obj21 = obj20 << 4;
			object obj22 = num6 + obj21;
			object obj23 = obj22 + 312;
			goto IL_042e;
			IL_010c:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
			num4 = 1;
			goto IL_0346;
			IL_0346:
			ProperGrade properDistanceMile = properAccessor.get_ProperDistanceMile();
			nint num7 = (nint)properAccessor;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v273 @ X8_v9 (Il2CppClass<StandaloneSimulator.IProperDistanceAccessor>)+12E]");
			object obj24 = 0;
			if (obj24 == null)
			{
				goto IL_0183;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v273 @ X8_v9 (Il2CppClass<StandaloneSimulator.IProperDistanceAccessor>)+B0]");
			object obj25 = 0;
			object obj26 = obj25 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v316 @ X10_v15-8]");
				object obj27 = 0;
				if (obj27 == typeof(IProperDistanceAccessor))
				{
					break;
				}
				obj24--;
				obj26 += 16;
				if ((nint)obj24 != 1)
				{
					continue;
				}
				goto IL_0183;
			}
			goto IL_03ba;
		}
		return ProperGrade.Null;
	}

	public static ProperGrade CalcProperGradeDistance(ProperGrade properDistanceShort, ProperGrade properDistanceMile, ProperGrade properDistanceMiddle, ProperGrade properDistanceLong, CourseDistanceType distanceType)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_005d: Expected Obj, but got I4
		//IL_008a: Expected Obj, but got I
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected I4, but got Unknown
		object obj = distanceType - 1;
		bool flag = (nint)obj < 3;
		bool flag2 = !flag;
		object obj2 = obj - 3;
		bool flag3 = obj2 == null;
		bool flag4 = !flag3;
		object obj3 = flag2 & flag4;
		if (obj3 == null)
		{
			int num = 37449728 + 1832;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ X9_v2 (System.Int32)+v0 @ X8_v1]");
			object obj4 = 0;
			object obj5 = obj4 << 2;
			int num2 = 149102420 + obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v18 @ X10_v2 (System.Int32) (should have been resolved before IL gen)");
		}
		return ProperGrade.Null;
	}

	public static ProperGrade CalcProperGradeGroundType(IProperGroundTypeAccessor properAccessor, GroundType groundType)
	{
		//IL_00e7: Expected I, but got Obj
		//IL_00f7: Expected Obj, but got I
		//IL_018a: Expected I, but got Obj
		//IL_0124: Expected Obj, but got I
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected Obj, but got Unknown
		//IL_029b: Expected Obj, but got I
		//IL_0261: Expected Obj, but got I
		//IL_0032: Expected I, but got Obj
		//IL_0042: Expected Obj, but got I
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Expected Obj, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected Obj, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		//IL_00d5: Expected I, but got Obj
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected Obj, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected Obj, but got Unknown
		//IL_006f: Expected Obj, but got I
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		//IL_0220: Expected Obj, but got I
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected Obj, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		IProperGroundTypeAccessor properGroundTypeAccessor = default;
		object obj7 = default;
		if (groundType != GroundType.Dirt)
		{
			if (groundType != GroundType.Turf)
			{
				return ProperGrade.Null;
			}
			nint num = (nint)properGroundTypeAccessor;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ X8_v8 (Il2CppClass<StandaloneSimulator.IProperGroundTypeAccessor>)+12E]");
			object obj = 0;
			if (obj == null)
			{
				goto IL_00be;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ X8_v8 (Il2CppClass<StandaloneSimulator.IProperGroundTypeAccessor>)+B0]");
			object obj2 = 0;
			object obj3 = obj2 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v232 @ X10_v16-8]");
				object obj4 = 0;
				if (obj4 == typeof(IProperGroundTypeAccessor))
				{
					break;
				}
				obj--;
				obj3 += 16;
				if ((nint)obj != 1)
				{
					continue;
				}
				goto IL_00be;
			}
			object obj5 = obj3;
			object obj6 = obj5 << 4;
			obj7 = num + obj6;
		}
		else
		{
			nint num2 = (nint)properGroundTypeAccessor;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ X8_v6 (Il2CppClass<StandaloneSimulator.IProperGroundTypeAccessor>)+12E]");
			object obj8 = 0;
			if (obj8 == null)
			{
				goto IL_0173;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ X8_v6 (Il2CppClass<StandaloneSimulator.IProperGroundTypeAccessor>)+B0]");
			object obj9 = 0;
			object obj10 = obj9 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v193 @ X10_v9-8]");
				object obj11 = 0;
				if (obj11 == typeof(IProperGroundTypeAccessor))
				{
					break;
				}
				obj8--;
				obj10 += 16;
				if ((nint)obj8 != 1)
				{
					continue;
				}
				goto IL_0173;
			}
			object obj12 = obj10;
			object obj13 = obj12 + 1;
			object obj14 = obj13 << 4;
			obj7 = num2 + obj14;
		}
		goto IL_02a5;
		IL_0173:
		int num3 = 1;
		nint num4 = (nint)typeof(IProperGroundTypeAccessor);
		goto IL_0242;
		IL_0283:
		object obj16 = default;
		object obj15 = obj16;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v279 @ X0_v3+8]");
		object obj17 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v96 @ X2_v2 (should have been resolved before IL gen)");
		goto IL_02a5;
		IL_00be:
		num3 = 0;
		num4 = (nint)typeof(IProperGroundTypeAccessor);
		goto IL_0242;
		IL_0242:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_0283;
		IL_02a5:
		obj16 = obj7 + 312;
		goto IL_0283;
	}

	public static CutInCategory SkillRarity2CutInCategory(SkillRarity rarity)
	{
		//IL_0038: Expected Obj, but got I8
		if (rarity == SkillRarity.Rarity3)
		{
			return CutInCategory.Unique;
		}
		object obj = (long)rarity & 0xFFFFFFFEL;
		if ((nint)obj == 4)
		{
			return CutInCategory.UniqueRare;
		}
		return default;
	}

	public static bool HasAbility(SkillAbilityType type, SkillData[] skillDataArray)
	{
		int num = skillDataArray.Length;
		bool flag = num < 0;
		bool flag2 = num == 0;
		int num2 = num ^ num;
		int num3 = num & num2;
		bool flag3 = num3 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		bool flag6 = flag4 & flag5;
		bool flag7 = num < 1;
		bool result = flag6;
		if (!flag7)
		{
			int num4 = 0;
			bool flag8 = flag6;
			bool flag16;
			do
			{
				SkillData skillData = skillDataArray[num4];
				int skill_id = skillData.skill_id;
				bool flag9 = HasAbility(type, skill_id);
				bool flag10 = !flag9;
				bool flag11 = !flag10;
				result = flag8;
				if (flag11)
				{
					break;
				}
				int num5 = skillDataArray.Length;
				num4++;
				int num6 = num4 - num5;
				bool flag12 = num6 < 0;
				int num7 = num4 ^ num5;
				int num8 = num4 ^ num6;
				int num9 = num7 & num8;
				bool flag13 = num9 < 0;
				bool flag14 = flag12 == flag13;
				bool flag15 = !flag14;
				flag16 = num4 < num5;
				result = flag15;
				flag8 = flag15;
			}
			while (flag16);
		}
		return result;
	}

	private static bool HasAbility(SkillAbilityType type, int skillId)
	{
		if (Singleton<MasterDataManager>.HasInstance())
		{
			MasterDataManager instance = Singleton<MasterDataManager>._instance;
			MasterSkillData masterSkillData = instance.<masterSkillData>k__BackingField;
			global::SkillData skillData = masterSkillData.Get(skillId);
			return HasAbility(type, skillData);
		}
		return false;
	}

	public static bool HasAbility(SkillAbilityType type, global::SkillData skillData)
	{
		int abilityType = skillData.AbilityType11;
		if (abilityType != (int)type)
		{
			int abilityType2 = skillData.AbilityType12;
			if (abilityType2 != (int)type)
			{
				int abilityType3 = skillData.AbilityType13;
				if (abilityType3 != (int)type)
				{
					int abilityType4 = skillData.AbilityType21;
					if (abilityType4 != (int)type)
					{
						int abilityType5 = skillData.AbilityType22;
						if (abilityType5 != (int)type)
						{
							int abilityType6 = skillData.AbilityType23;
							if (abilityType6 != (int)type)
							{
								int abilityType7 = skillData.AbilityType31;
								if (abilityType7 != (int)type)
								{
									int abilityType8 = skillData.AbilityType32;
									if (abilityType8 != (int)type)
									{
										int abilityType9 = skillData.AbilityType33;
										int num = (int)(abilityType9 - type);
										return num == 0;
									}
								}
							}
						}
					}
				}
			}
		}
		return true;
	}

	public static void SetRaceBusParam(RaceBusType type, bool isEnable, int overrideEffectPriority)
	{
		string busName = GetBusName(type);
		if (!string.IsNullOrEmpty(busName))
		{
			AudioManager instance = MonoSingleton<AudioManager>.get_Instance();
			instance.SetBusParam(busName, isEnable, overrideEffectPriority);
		}
	}

	public static string GetBusName(RaceBusType type)
	{
		int num;
		if (Singleton<TempData>.HasInstance())
		{
			TempData instance = Singleton<TempData>._instance;
			RaceTempData raceData = instance.RaceData;
			num = (raceData.<IsRaceLandscape>k__BackingField ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		string[][] rACE_BUS_NAME = RaceUtilStatic.RACE_BUS_NAME;
		string[] array = rACE_BUS_NAME[(int)type];
		return array[num];
	}

	public static IRaceBGMController CreateBGMControlMode(CourseEventParam eventParam, List<ReservedCutIn> reservedCutInList, Mode bootMode)
	{
		//IL_02d9: Expected Obj, but got I4
		//IL_0304: Expected Obj, but got I4
		//IL_040a: Expected Obj, but got I4
		//IL_0427: Expected Obj, but got I4
		//IL_024f: Expected Obj, but got I
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		RaceInfo raceInfo2;
		int num;
		IEnumerable<HorseData> source;
		object obj;
		if (!raceInfo.get_IsStoryRace() && bootMode != (Mode)5 && bootMode != (Mode)2)
		{
			raceInfo2 = RaceManager.<RaceInfo>k__BackingField;
			HorseData playerHorse = raceInfo2.GetPlayerHorse(isValidOverride: false);
			num = playerHorse.horseIndex;
			RaceType raceType = raceInfo2.<RaceType>k__BackingField;
			if (!IsTeamMode(raceType))
			{
				RaceType raceType2 = raceInfo2.<RaceType>k__BackingField;
				if (raceType2 == (RaceType)9)
				{
					TempData instance = Singleton<TempData>._instance;
					PracticeRaceTempData practiceRaceData = instance.PracticeRaceData;
					List<HorseData> mainHorseDataList = practiceRaceData.GetMainHorseDataList(isOrderByFinishOrder: true);
					source = (IEnumerable<HorseData>)mainHorseDataList;
					goto IL_0140;
				}
				if (raceType2 != (RaceType)11)
				{
					bool isForceSoloModeRace = raceInfo2.get_IsForceSoloModeRace();
					bool flag = !isForceSoloModeRace;
					obj = isForceSoloModeRace;
					if (!flag)
					{
						int playerHorseIndex = raceInfo2.get_PlayerHorseIndex();
						num = playerHorseIndex;
						obj = playerHorseIndex;
					}
					goto IL_05b0;
				}
			}
			IEnumerable<HorseData> source2 = raceInfo2.<PlayerTeamMemberArray>k__BackingField;
			Func<HorseData, int> func = <>c.static_68;
			if (func == null)
			{
				object obj2 = <>c.<>9;
				func = (<>c.static_68 = ((<>c)obj2).<CreateBGMControlMode>b__152_0);
			}
			IOrderedEnumerable<HorseData> orderedEnumerable = Enumerable.OrderBy(source2, func);
			source = (IEnumerable<HorseData>)orderedEnumerable;
			goto IL_0140;
		}
		goto IL_0328;
		IL_0140:
		obj = Enumerable.First(source);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ X0_v19 (System.Object)+10]");
		num = 0;
		goto IL_05b0;
		IL_0328:
		return new RaceBGMControllerNull();
		IL_05b0:
		HorseData[] array = raceInfo2.<RaceHorse>k__BackingField;
		HorseData horseData = array[num];
		if (IsDynamicCameraSetting() && !raceInfo2.get_IsForceSoloModeRace())
		{
			RaceType raceType3 = raceInfo2.<RaceType>k__BackingField;
			if (IsTeamMode(raceType3))
			{
				IEnumerable<HorseData> source3 = raceInfo2.<RaceHorse>k__BackingField;
				Func<HorseData, int> func2 = <>c.static_70;
				if (func2 == null)
				{
					object obj3 = <>c.<>9;
					func2 = (<>c.static_70 = ((<>c)obj3).<CreateBGMControlMode>b__152_1);
				}
				IOrderedEnumerable<HorseData> source4 = Enumerable.OrderBy(source3, func2);
				Func<, > func3 = <>c.static_78;
				if (func3 == null)
				{
					object obj4 = <>c.<>9;
					func3 = (Func<, >)(object)(<>c.static_78 = ((<>c)obj4).<CreateBGMControlMode>b__152_2);
				}
				object obj5 = Enumerable.FirstOrDefault((IEnumerable<HorseData>)source4, func3);
				if (obj5 != null)
				{
					HorseData[] array2 = raceInfo2.<RaceHorse>k__BackingField;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ X0_v44 (System.Object)+10]");
					object obj6 = 0;
					horseData = array2[obj6];
				}
			}
			else
			{
				HorseData playerHorse2 = raceInfo2.GetPlayerHorse(isValidOverride: false);
				horseData = playerHorse2;
			}
		}
		int resultCuttFinishOrder = RaceResultScene.GetResultCuttFinishOrder(horseData);
		if (bootMode != (Mode)5)
		{
			RaceType raceType4 = (RaceType)raceInfo2.<RaceType>k__BackingField;
			Grade grade = raceInfo2.get_Grade();
			RaceType raceType5 = raceInfo2.<RaceType>k__BackingField;
			object horseDataArray = raceInfo2.<RaceHorse>k__BackingField;
			RaceSimulateReader simReader = raceInfo2.<SimReader>k__BackingField;
			float firstBgmStopDistance = eventParam.<FirstBgmStopDistance>k__BackingField;
			float secondBgmPlayDistance = eventParam.<SecondBgmPlayDistance>k__BackingField;
			Difficulty difficulty = raceInfo2.<RaceDifficulty>k__BackingField;
			RaceBGMConditionType raceBGMConditionType = GetRaceBGMConditionType(raceType5);
			bool isSkipToResult = default;
			bool isOnlyGoalCapture = default;
			RaceBGMController result = new RaceBGMController(raceType4, grade, simReader, horseDataArray, firstBgmStopDistance, secondBgmPlayDistance, (List<>)(object)reservedCutInList, isSkipToResult, resultCuttFinishOrder, difficulty, isOnlyGoalCapture, raceBGMConditionType);
			object obj7 = bootMode - 4;
			isSkipToResult = obj7 == null;
			object obj8 = bootMode - 3;
			isOnlyGoalCapture = obj8 == null;
			return result;
		}
		goto IL_0328;
	}

	private static BGMControlMode GetBGMControlMode(bool isStoryRace, Mode bootMode)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0044: Expected Obj, but got I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected I4, but got Unknown
		object obj = bootMode - 2;
		bool flag = obj == null;
		object obj2 = (isStoryRace ? 1 : 0) ^ 1;
		bool flag2 = !flag;
		object obj3 = bootMode - 5;
		bool flag3 = obj3 == null;
		object obj4 = flag2 & obj2;
		bool flag4 = !flag3;
		return (flag4 & obj4) ? BGMControlMode.Normal : BGMControlMode.Null;
	}

	public static RaceBGMConditionType GetRaceBGMConditionType(RaceType raceType)
	{
		//IL_0171: Expected I4, but got I8
		switch (raceType)
		{
		case (RaceType)16:
		{
			WorkDataManager instance2 = Singleton<WorkDataManager>._instance;
			WorkHeroesData workHeroesData = instance2.<HeroesData>k__BackingField;
			if (workHeroesData != null)
			{
				FinalCurrentRaceInfo finalCurrentRace = workHeroesData._finalCurrentRace;
				if (finalCurrentRace.IsValid())
				{
					return RaceBGMConditionType.HeroesFinalStage;
				}
				return RaceBGMConditionType.Heroes1stStage;
			}
			break;
		}
		case (RaceType)11:
		{
			WorkDataManager instance = Singleton<WorkDataManager>._instance;
			WorkTeamBuildingData workTeamBuildingData = instance.<TeamBuildingData>k__BackingField;
			if (workTeamBuildingData != null)
			{
				SpecialRaceState currentSpecialRaceState = workTeamBuildingData.get_CurrentSpecialRaceState();
				if (currentSpecialRaceState == SpecialRaceState.Opened)
				{
					return RaceBGMConditionType.TeamBuildingSpecialRace;
				}
				return RaceBGMConditionType.TeamBuildingScoutRace;
			}
			break;
		}
		}
		return (RaceBGMConditionType)(-1);
	}

	public static void SetEnableEXJikkyoBusSet(string busParamSetName)
	{
		SaveDataManager instance = MonoSingleton<SaveDataManager>.get_Instance();
		ApplicationSettingSaveLoader applicationSettingSaveLoder = instance._applicationSettingSaveLoder;
		AudioManager instance2 = MonoSingleton<AudioManager>.get_Instance();
		int masterVolume = applicationSettingSaveLoder.get_MasterVolume();
		bool isUseMaster = applicationSettingSaveLoder.get_IsUseMaster();
		bool isMasterMute = !isUseMaster;
		instance2.VolumeUpdate((Category)3, 0, isMute: true, masterVolume, isMasterMute, isSwitchingOption: false);
		AudioManager instance3 = MonoSingleton<AudioManager>.get_Instance();
		instance3.AddSwitchingOptionBusParam((Category)3, busParamSetName);
		AudioManager instance4 = MonoSingleton<AudioManager>.get_Instance();
		int jikkyoVolume = applicationSettingSaveLoder.get_JikkyoVolume();
		bool isUseJikkyo = applicationSettingSaveLoder.get_IsUseJikkyo();
		int masterVolume2 = applicationSettingSaveLoder.get_MasterVolume();
		bool isUseMaster2 = applicationSettingSaveLoder.get_IsUseMaster();
		bool isMasterMute2 = !isUseMaster2;
		bool isMute = !isUseJikkyo;
		instance4.VolumeUpdate((Category)3, jikkyoVolume, isMute, masterVolume2, isMasterMute2);
	}

	public static void SetDisableEXJikkyoBusSet()
	{
		SaveDataManager instance = MonoSingleton<SaveDataManager>.get_Instance();
		ApplicationSettingSaveLoader applicationSettingSaveLoder = instance._applicationSettingSaveLoder;
		AudioManager instance2 = MonoSingleton<AudioManager>.get_Instance();
		int masterVolume = applicationSettingSaveLoder.get_MasterVolume();
		bool isUseMaster = applicationSettingSaveLoder.get_IsUseMaster();
		bool isMasterMute = !isUseMaster;
		instance2.VolumeUpdate((Category)3, 0, isMute: true, masterVolume, isMasterMute, isSwitchingOption: true);
		AudioManager instance3 = MonoSingleton<AudioManager>.get_Instance();
		instance3.ClearSwitchingOptionBusParam((Category)3);
		AudioManager instance4 = MonoSingleton<AudioManager>.get_Instance();
		int jikkyoVolume = applicationSettingSaveLoder.get_JikkyoVolume();
		bool isUseJikkyo = applicationSettingSaveLoder.get_IsUseJikkyo();
		int masterVolume2 = applicationSettingSaveLoder.get_MasterVolume();
		bool isUseMaster2 = applicationSettingSaveLoder.get_IsUseMaster();
		bool isMasterMute2 = !isUseMaster2;
		bool isMute = !isUseJikkyo;
		instance4.VolumeUpdate((Category)3, jikkyoVolume, isMute, masterVolume2, isMasterMute2, isSwitchingOption: false);
	}

	public unsafe static void UpdateExAisac(AudioPlayback playback, RaceGimmickType raceGimmickType)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected I4, but got Unknown
		//IL_00d9: Expected F8, but got I4
		//IL_00ef: Expected VT, but got Ref
		//IL_0122: Expected I4, but got VT
		KeyValuePair<RaceGimmickType, uint>[] uNLOCK_RACE_EX_AISAC_INFO_ARRAY = RaceUtilStatic.UNLOCK_RACE_EX_AISAC_INFO_ARRAY;
		int num = uNLOCK_RACE_EX_AISAC_INFO_ARRAY.Length;
		if (num >= 1)
		{
			object obj = uNLOCK_RACE_EX_AISAC_INFO_ARRAY + 32;
			CriAtomExPlayback criAtomExPlayback = default;
			criAtomExPlayback.<id>k__BackingField = criAtomExPlayback.<id>k__BackingField;
			int num2 = 0;
			CriAtomExPlayback criAtomExPlayback2 = default;
			bool flag;
			do
			{
				criAtomExPlayback = playback.criAtomExPlayback;
				int num3 = num2 << 3;
				int value = (obj + num3).m_value;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v297 @ X8_v11 (System.Int32)+4]");
				uint controlID = 0u;
				double num4 = ((value != (int)raceGimmickType) ? 0.0 : 1.0);
				AudioManager.SetAisac((AudioPlayback)(&criAtomExPlayback2), controlID, (float)num4);
				int num5 = uNLOCK_RACE_EX_AISAC_INFO_ARRAY.Length;
				num2++;
				flag = num2 < num5;
				criAtomExPlayback.<id>k__BackingField = (uint)(int)criAtomExPlayback;
			}
			while (flag);
		}
	}

	public static string GetFanfareCueNameWithSuffix(string baseName, RaceInfo raceInfo)
	{
		//IL_0075: Expected I, but got Obj
		//IL_0085: Expected Obj, but got I
		//IL_0095: Expected Obj, but got I
		while (true)
		{
			StringBuilder stringBuilder = new StringBuilder(baseName);
			string text;
			switch (GetCrowdType(raceInfo, isRaceCrowd: true))
			{
			case CrowdSoundType.Clap:
				text = "_clap";
				break;
			case CrowdSoundType.None:
				text = "_solo";
				break;
			default:
				goto IL_006d;
			}
			string value = text;
			StringBuilder stringBuilder2 = stringBuilder.Append(value);
			goto IL_006d;
			IL_006d:
			nint num = (nint)stringBuilder;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ X8_v5 (Il2CppClass<System.Text.StringBuilder>)+168]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ X8_v5 (Il2CppClass<System.Text.StringBuilder>)+170]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v127 @ X2_v4 (should have been resolved before IL gen)");
		}
	}

	public static Sprite GetGradeSprite(RaceInstance raceInstance)
	{
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterRace masterRace = instance.<masterRace>k__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [raceInstance @ X0 (RaceInstance)+14]");
		int id = 0;
		Sprite sprite = (Sprite)(object)masterRace.Get(id);
		if (sprite != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnVal2 @ X0_v9 (UnityEngine.Sprite)+14]");
			RaceGroup raceGroup = RaceGroup.None;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnVal2 @ X0_v9 (UnityEngine.Sprite)+18]");
			Grade grade = Grade.None;
			return GetGradeSprite(grade, raceGroup);
		}
		return sprite;
	}

	public static Sprite GetGradeSprite(Grade grade, RaceGroup group)
	{
		Grade grade2 = default;
		if (group <= RaceGroup.Champions)
		{
			if (group == RaceGroup.StoryCondition)
			{
				goto IL_00c6;
			}
			if (group == RaceGroup.Practice)
			{
				goto IL_0081;
			}
		}
		else if (group != RaceGroup.PracticeRecommend)
		{
			if (group == RaceGroup.RoomMatch)
			{
				goto IL_0081;
			}
		}
		else if (grade2 == Grade.Ex)
		{
			goto IL_00c6;
		}
		switch (grade2)
		{
		}
		goto IL_0219;
		IL_0081:
		if (grade2 != Grade.Grade1)
		{
			goto IL_00c6;
		}
		goto IL_0219;
		IL_0219:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		object arg = default;
		string name = TextUtil.Format("utx_txt_grade_{0:00}", arg);
		AtlasReference commonAtlas = UIManager.get_CommonAtlas();
		return commonAtlas.GetSprite(name);
		IL_00c6:
		return GetExGradeSprite();
	}

	public static Sprite GetExGradeSprite()
	{
		AtlasReference commonAtlas = UIManager.get_CommonAtlas();
		return commonAtlas.GetSprite("utx_txt_grade_07");
	}

	public static int GetGradeSpriteSuffixByGrade(Grade grade)
	{
		return grade switch
		{
			Grade.Grade9 => 0, 
			Grade.Grade3 => 3, 
			Grade.Grade7 => 6, 
			Grade.Grade8 => 1, 
			Grade.Grade1 => 5, 
			Grade.Grade2 => 4, 
			_ => 2, 
		};
	}

	public static Sprite GetRankSprite(int rankId)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		object arg = default;
		string name = TextUtil.Format("utx_txt_order_{0:00}", arg);
		UIManager instance = MonoSingleton<UIManager>.get_Instance();
		AtlasReference atlasReference = instance.LoadAtlas(TargetAtlasType.RaceOrder, onView: true);
		return atlasReference.GetSprite(name);
	}

	public static Sprite GetRankSmallSprite(int rankId)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		object arg = default;
		string name = TextUtil.Format("utx_txt_order_s_{0:00}", arg);
		UIManager instance = MonoSingleton<UIManager>.get_Instance();
		AtlasReference atlasReference = instance.LoadAtlas(TargetAtlasType.RaceOrder, onView: true);
		return atlasReference.GetSprite(name);
	}

	public static Sprite GetPopularityIcon(AtlasReference atlas, int iconId)
	{
		//IL_009a: Expected Obj, but got I4
		bool flag = iconId < 5;
		bool flag2 = !flag;
		int num = iconId - 5;
		bool flag3 = num == 0;
		bool flag4 = !flag3;
		object obj = flag2 & flag4;
		if (obj == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
			object arg = default;
			string name = $"utx_ico_racepopularity_{arg:D2}";
			return atlas.GetSprite(name);
		}
		return null;
	}

	public static void ApplyPopularityToIconArray(HorseData horseData, ImageCommon[] icons, AtlasReference raceCommonAtlas)
	{
		//IL_00b2: Expected Obj, but got I4
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Obj, but got Unknown
		//IL_012b: Expected I4, but got Obj
		//IL_00f2: Expected Obj, but got I4
		//IL_009b: Expected Obj, but got I4
		int num = icons.Length;
		if (num < 1)
		{
			return;
		}
		ImageCommon[] array = icons;
		int num2 = 0;
		int num3;
		do
		{
			if (num2 != 2)
			{
				switch (num2)
				{
				case 0:
					array = (ImageCommon[])horseData.<PopularityRankLeft>k__BackingField;
					break;
				case 1:
					array = (ImageCommon[])horseData.<PopularityRankCenter>k__BackingField;
					break;
				default:
					goto IL_0180;
				}
				if ((nint)array >= 5)
				{
					goto IL_00d2;
				}
			}
			else
			{
				array = (ImageCommon[])horseData.<PopularityRankRight>k__BackingField;
				if ((nint)array > 4)
				{
					goto IL_00d2;
				}
			}
			object obj = array & 0x80000000L;
			bool flag = obj == null;
			bool flag2 = !flag;
			int iconId = (int)array;
			if (!flag2)
			{
				goto IL_013e;
			}
			goto IL_0180;
			IL_00d2:
			iconId = 5;
			goto IL_013e;
			IL_0180:
			num3 = icons.Length;
			num2++;
			continue;
			IL_013e:
			Image image = (Image)(object)icons[num2];
			Sprite popularityIcon = GetPopularityIcon(raceCommonAtlas, iconId);
			image.set_sprite(popularityIcon);
			array = (ImageCommon[])(object)popularityIcon;
			goto IL_0180;
		}
		while (num2 < num3);
	}

	public static Sprite GetMotivationSprite(Motivation motivation)
	{
		string motivationSpritePath = Common.GetMotivationSpritePath(motivation);
		AtlasReference commonAtlas = UIManager.get_CommonAtlas();
		return commonAtlas.GetSprite(motivationSpritePath);
	}

	public static Sprite GetMotivationSprite(int motivation)
	{
		//IL_0014: Expected VT, but got Obj
		Type typeFromHandle = System.Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(Motivation));
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		object obj = default;
		bool flag = Enum.IsDefined(typeFromHandle, obj);
		bool flag2 = !flag;
		Sprite result = null;
		if (!flag2)
		{
			result = GetMotivationSprite((Motivation)motivation);
		}
		return result;
	}

	public static Sprite GetMotivationSpriteSingle(int motivation)
	{
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkSingleModeData workSingleModeData = instance.<SingleMode>k__BackingField;
		ScenarioId scenarioId = workSingleModeData.GetScenarioId();
		if (scenarioId == ScenarioId.Legend && MasterlyBonusModelRepository.TryGet(out var masterlyBonus) && MasterlyBonusExtension.IsSuperMaxMotivation(masterlyBonus))
		{
			return SingleModeScenarioLegend.GetLegendSuperMaxMotivationIconSprite();
		}
		return GetMotivationSprite(motivation);
	}

	public static Sprite GetMotivationSmallSprite(Motivation motivation)
	{
		UIManager instance = MonoSingleton<UIManager>.get_Instance();
		AtlasReference atlasReference = instance.LoadAtlas(TargetAtlasType.RaceCommon, onView: true);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		object arg = default;
		string name = $"utx_ico_motivation_s_{arg:D2}";
		return atlasReference.GetSprite(name);
	}

	public static Sprite GetMotivationSmallSpriteSingle(Motivation motivation)
	{
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkSingleModeData workSingleModeData = instance.<SingleMode>k__BackingField;
		ScenarioId scenarioId = workSingleModeData.GetScenarioId();
		if (scenarioId == ScenarioId.Legend && MasterlyBonusModelRepository.TryGet(out var masterlyBonus) && MasterlyBonusExtension.IsSuperMaxMotivation(masterlyBonus))
		{
			UIManager instance2 = MonoSingleton<UIManager>.get_Instance();
			AtlasReference atlasReference = instance2.LoadAtlas(TargetAtlasType.RaceCommon, onView: true);
			return atlasReference.GetSprite("utx_ico_motivation_s_06");
		}
		return GetMotivationSmallSprite(motivation);
	}

	public static Sprite GetWeatherSprite(Weather weather)
	{
		//IL_005a: Expected Obj, but got I4
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_00a9: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected I4, but got Unknown
		Weather weather2 = default;
		object obj = weather2 - 1;
		bool flag = (nint)obj < 3;
		bool flag2 = !flag;
		object obj2 = obj - 3;
		bool flag3 = obj2 == null;
		bool flag4 = !flag3;
		object obj3 = flag2 & flag4;
		if (obj3 == null)
		{
			int num = 37449728 + 1836;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ X10_v2 (System.Int32)+v35 @ X9_v1]");
			object obj4 = 0;
			object obj5 = obj4 << 2;
			int num2 = 149109508 + obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v59 @ X11_v2 (System.Int32) (should have been resolved before IL gen)");
		}
		return null;
	}

	public static Sprite GetSeasonSprite(BgSeason season)
	{
		//IL_005a: Expected Obj, but got I4
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_00a9: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected I4, but got Unknown
		BgSeason bgSeason = default;
		object obj = bgSeason - 1;
		bool flag = (nint)obj < 4;
		bool flag2 = !flag;
		object obj2 = obj - 4;
		bool flag3 = obj2 == null;
		bool flag4 = !flag3;
		object obj3 = flag2 & flag4;
		if (obj3 == null)
		{
			int num = 37449728 + 1840;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ X10_v2 (System.Int32)+v35 @ X9_v1]");
			object obj4 = 0;
			object obj5 = obj4 << 2;
			int num2 = 149109796 + obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v59 @ X11_v2 (System.Int32) (should have been resolved before IL gen)");
		}
		return null;
	}

	public static Sprite GetTimeZoneSprite(Time timeZone)
	{
		string text;
		switch (timeZone)
		{
		case Time.Daytime:
			text = "00";
			break;
		case Time.Night:
			text = "02";
			break;
		case Time.Evening:
			text = "01";
			break;
		default:
			return null;
		}
		object arg = text;
		string name = $"utx_ico_timezone_{arg}";
		AtlasReference commonAtlas = UIManager.get_CommonAtlas();
		return commonAtlas.GetSprite(name);
	}

	public static Sprite GetRunningStyleSprite(RunningStyle runningStyle)
	{
		//IL_003c: Expected Obj, but got I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		object obj = runningStyle - 2;
		object obj2 = obj & 0xFF;
		if ((nint)obj2 >= 3)
		{
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		object arg = default;
		string name = $"utx_txt_runstyle_{arg:00}";
		AtlasReference commonAtlas = UIManager.get_CommonAtlas();
		return commonAtlas.GetSprite(name);
	}

	public static Sprite GetRunningStyleIconSprite(RunningStyle runningStyle)
	{
		//IL_003c: Expected Obj, but got I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		object obj = runningStyle - 1;
		object obj2 = obj & 0xFF;
		if ((nint)obj2 < 4)
		{
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		object arg = default;
		string name = $"utx_ico_runstyle_{arg:00}";
		AtlasReference commonAtlas = UIManager.get_CommonAtlas();
		return commonAtlas.GetSprite(name);
	}

	public static void DisActivateRaceResultFlashTriggerParticle(FlashActionPlayer raceResultPlayer)
	{
		if (!(raceResultPlayer == null))
		{
			Transform transform = raceResultPlayer.get_transform();
			DisActivateRaceResultFlashTriggerParticle(transform);
		}
	}

	public static void DisActivateRaceResultFlashTriggerParticle(TweenAnimationTimelineComponent tat)
	{
		if (!(tat == null))
		{
			Transform transform = tat.get_transform();
			DisActivateRaceResultFlashTriggerParticle(transform);
		}
	}

	private static void DisActivateRaceResultFlashTriggerParticle(Transform parentTransform)
	{
		//IL_0028: Expected Obj, but got I
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected I4, but got Unknown
		//IL_007e: Expected Obj, but got I
		//IL_0145: Expected Obj, but got I
		object componentsInChildren = parentTransform.GetComponentsInChildren<ParticleSystem>();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ X0_v7 (System.Object)+18]");
		object obj = 0;
		if ((nint)obj < 1)
		{
			return;
		}
		int num = 0;
		object obj3;
		do
		{
			int num2 = num << 3;
			int num3 = componentsInChildren + num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ X8_v10 (System.Int32)+20]");
			UnityEngine.Object obj2 = (UnityEngine.Object)0;
			string name = obj2.get_name();
			if (!name.Contains("trigger"))
			{
				string name2 = obj2.get_name();
				if (!name2.Contains("paper"))
				{
					goto IL_0135;
				}
			}
			GameObject gameObject = ((Component)(object)obj2).get_gameObject();
			gameObject.SetActive(value: false);
			goto IL_0135;
			IL_0135:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ X0_v7 (System.Object)+18]");
			obj3 = 0;
			num++;
		}
		while (num < (nint)obj3);
	}

	public static string GetPopularityText(HorseData horseData)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		object arg = default;
		return LocalizeExtention.Format(TextId.Race0140, arg);
	}

	public static string GetRunningStyleText(RunningStyle runningStyle)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_006b: Expected Obj, but got I4
		object obj = runningStyle - 1;
		object obj2 = obj & 0xFF;
		bool flag = (nint)obj2 < 3;
		bool flag2 = !flag;
		object obj3 = obj2 - 3;
		bool flag3 = obj3 == null;
		bool flag4 = !flag3;
		object obj4 = flag2 & flag4;
		TextId id;
		if (obj4 == null)
		{
			int num = 35180544 + 1712;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v16 @ X9_v4 (System.Int32)+v0 @ X8_v1*4]");
			id = TextId.None;
		}
		else
		{
			id = TextId.Race0047;
		}
		return LocalizeExtention.Text(id);
	}

	public static string GetHorseNumTitleText(int raceId)
	{
		//IL_00b8: Expected Obj, but got I4
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterRace masterRace = instance.<masterRace>k__BackingField;
		Race race = masterRace.Get(raceId);
		if (race == null)
		{
			return string.Empty;
		}
		IEnumerable eVENT_RACE_GROUP_ARRAY = RaceUtilStatic.EVENT_RACE_GROUP_ARRAY;
		IEnumerable<int> source = Enumerable.Cast<int>(eVENT_RACE_GROUP_ARRAY);
		object value = race.Group;
		if (Enumerable.Contains(source, value))
		{
			return LocalizeExtention.Text(TextId.RoomMatch0139);
		}
		return race.get_HorseNumTitle();
	}

	public static string GetEntryNumText(int entryNum)
	{
		if (entryNum >= 1)
		{
			string format = LocalizeExtention.Text(TextId.Common0270);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
			object arg = default;
			return string.Format(format, arg);
		}
		return LocalizeExtention.Text(TextId.CustomRace0111);
	}

	public static string GetRunnignExplainText(RunningStyle runningStyle)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected I4, but got Unknown
		object obj = runningStyle - 1;
		object obj2 = obj & 0xFF;
		int num = 4218 - obj;
		TextId id = (((nint)obj2 >= 4) ? TextId.Race0095 : ((TextId)num));
		return LocalizeExtention.Text(id);
	}

	public static string GetPhaseNameText(HorsePhase phase)
	{
		//IL_0066: Expected Obj, but got I4
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_00b5: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected I4, but got Unknown
		HorsePhase horsePhase = default;
		object obj = horsePhase + 1;
		bool flag = (nint)obj < 4;
		bool flag2 = !flag;
		object obj2 = obj - 4;
		bool flag3 = obj2 == null;
		bool flag4 = !flag3;
		object obj3 = flag2 & flag4;
		if (obj3 == null)
		{
			int num = 37445632 + 2468;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ X9_v2 (System.Int32)+v34 @ X8_v3]");
			object obj4 = 0;
			object obj5 = obj4 << 2;
			int num2 = 149111960 + obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v51 @ X10_v2 (System.Int32) (should have been resolved before IL gen)");
		}
		return string.Empty;
	}

	public static string GetConditionText(int groundConditionId)
	{
		return RaceEnumConverter.Text((GroundCondition)groundConditionId);
	}

	public static string GetConditionText(GroundCondition groundCondition)
	{
		return RaceEnumConverter.Text(groundCondition);
	}

	public static string GetCourseInfoTextLong(RaceInstance raceInstance)
	{
		RaceCourseSet raceCourseSetMaster = ((RaceInstance)(object)raceInstance).GetRaceCourseSetMaster();
		return GetCourseInfoTextLong(raceCourseSetMaster, TextId.Race0063);
	}

	public static string GetCourseInfoTextLong(Race race)
	{
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterRaceCourseSet masterRaceCourseSet = instance.<masterRaceCourseSet>k__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [race @ X0 (Race)+1C]");
		int id = 0;
		RaceCourseSet courseSet = masterRaceCourseSet.Get(id);
		return GetCourseInfoTextLong(courseSet, TextId.Race0063);
	}

	public static string GetCourseInfoTextLong(RaceCourseSet courseSet)
	{
		return GetCourseInfoTextLong(courseSet, TextId.Race0063);
	}

	public static string GetCourseInfoTextLongMultiLine(RaceCourseSet courseSet, bool useMultiLine)
	{
		TextId formatId = ((!useMultiLine) ? TextId.Race0063 : TextId.Race425001);
		return GetCourseInfoTextLong(courseSet, formatId);
	}

	public static string GetCourseInfoTextLongMultiLine(RaceCourseSet courseSet, int checkLength)
	{
		TextId formatId = ((!IsOverRaceTrackShortNameLength(courseSet, checkLength)) ? TextId.Race0063 : TextId.Race425001);
		return GetCourseInfoTextLong(courseSet, formatId);
	}

	public static bool IsOverRaceTrackShortNameLength(RaceCourseSet courseSet, int checkLength)
	{
		int raceTrackId = courseSet.RaceTrackId;
		string masterText = TextUtil.GetMasterText((Category)35, raceTrackId);
		int stringLength = masterText._stringLength;
		int num = stringLength - checkLength;
		bool flag = num < 0;
		int num2 = stringLength ^ checkLength;
		int num3 = stringLength ^ num;
		int num4 = num2 & num3;
		bool flag2 = num4 < 0;
		return flag == flag2;
	}

	public static bool IsOverRaceTrackShortName3Length(RaceCourseSet courseSet)
	{
		return IsOverRaceTrackShortNameLength(courseSet, 3);
	}

	public static bool IsOverRaceTrackShortName3Length(SingleModeProgram program)
	{
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterRaceInstance masterRaceInstance = instance.<masterRaceInstance>k__BackingField;
		int raceInstanceId = program.RaceInstanceId;
		RaceInstance raceInstance = masterRaceInstance.Get(raceInstanceId);
		if (raceInstance != null)
		{
			MasterDataManager instance2 = Singleton<MasterDataManager>._instance;
			MasterRace masterRace = instance2.<masterRace>k__BackingField;
			int raceId = raceInstance.RaceId;
			Race race = masterRace.Get(raceId);
			if (race != null)
			{
				MasterDataManager instance3 = Singleton<MasterDataManager>._instance;
				MasterRaceCourseSet masterRaceCourseSet = instance3.<masterRaceCourseSet>k__BackingField;
				int courseSet = race.CourseSet;
				RaceCourseSet raceCourseSet = masterRaceCourseSet.Get(courseSet);
				if (raceCourseSet != null)
				{
					return IsOverRaceTrackShortNameLength(raceCourseSet, 3);
				}
			}
		}
		return false;
	}

	private static string GetCourseInfoTextLong(RaceCourseSet courseSet, TextId formatId)
	{
		//IL_0134: Expected I, but got Obj
		//IL_01b4: Expected I, but got Obj
		//IL_0231: Expected I, but got Obj
		//IL_02b1: Expected I, but got Obj
		//IL_0336: Expected I, but got Obj
		//IL_03a9: Expected I, but got Obj
		string text8;
		if (courseSet != null)
		{
			int raceTrackId = courseSet.RaceTrackId;
			string masterText = TextUtil.GetMasterText((Category)35, raceTrackId);
			GroundType ground = (GroundType)courseSet.Ground;
			CourseDistanceType distanceType = courseSet.GetDistanceType();
			CourseAround inout = (CourseAround)courseSet.Inout;
			Rotation turn = (Rotation)courseSet.Turn;
			string text;
			if (inout == CourseAround.None)
			{
				text = "";
			}
			else
			{
				string text2 = RaceEnumConverter.Text(inout, isShort: true);
				text = text2;
			}
			string text3 = LocalizeExtention.Text(formatId);
			bool flag = Regex.IsMatch(text3, "\\{(?![0-5]\\b)\\d+(?:,[^}]*)?(?:\\:[^}]*)?\\}");
			bool flag2 = !flag;
			string format = text3;
			if (!flag2)
			{
				string text4 = LocalizeExtention.Text(TextId.Race0063);
				format = text4;
			}
			object[] array = new object[6];
			if (masterText != null)
			{
				nint num = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ X8_v36 (Il2CppClass<System.Object[]>)+40]");
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B70");
				object obj = default;
				if (obj == null)
				{
					goto IL_0463;
				}
			}
			array[0] = masterText;
			string text5 = RaceEnumConverter.Text(ground);
			if (text5 != null)
			{
				nint num3 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v410 @ X8_v35 (Il2CppClass<System.Object[]>)+40]");
				nint num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B70");
				object obj2 = default;
				if (obj2 == null)
				{
					goto IL_0463;
				}
			}
			array[1] = text5;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
			object obj3 = default;
			if (obj3 != null)
			{
				nint num5 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v411 @ X8_v34 (Il2CppClass<System.Object[]>)+40]");
				nint num6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B70");
				object obj4 = default;
				if (obj4 == null)
				{
					goto IL_0463;
				}
			}
			array[2] = obj3;
			string text6 = RaceEnumConverter.Text((CourseDistanceType)distanceType);
			if (text6 != null)
			{
				nint num7 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v412 @ X8_v33 (Il2CppClass<System.Object[]>)+40]");
				nint num8 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B70");
				object obj5 = default;
				if (obj5 == null)
				{
					goto IL_0463;
				}
			}
			array[3] = text6;
			string text7 = RaceEnumConverter.Text(turn, isShort: true);
			if (text7 != null)
			{
				nint num9 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v413 @ X8_v32 (Il2CppClass<System.Object[]>)+40]");
				nint num10 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B70");
				object obj6 = default;
				if (obj6 == null)
				{
					goto IL_0463;
				}
			}
			array[4] = text7;
			if (text != null)
			{
				nint num11 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v414 @ X8_v30 (Il2CppClass<System.Object[]>)+40]");
				nint num12 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B70");
				object obj7 = default;
				if (obj7 == null)
				{
					goto IL_0463;
				}
			}
			array[5] = text;
			text8 = string.Format(format, array);
			if (inout == CourseAround.None)
			{
				int stringLength = text8._stringLength;
				int length = stringLength - 1;
				text8 = text8.Substring(0, length);
			}
		}

