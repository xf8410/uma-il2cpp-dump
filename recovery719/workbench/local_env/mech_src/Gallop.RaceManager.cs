public abstract class RaceManager : MonoSingleton<>, IRaceHorseAccessor, IRaceCourseAttributeAccessor, IRaceTimeAccessor, IRaceRandomGenerator, IRaceEventRecorder
{
	public const float FASTFORWARD_AISAC_DEFAULT = 0f;

	protected const float OVERRUN_TIME_MAX = 5f;

	protected const float OVERRUN_TIME_MAX_DYNAMIC = 3f;

	protected const float OVERRUN_RESULT_TIME_MAX = 2f;

	public const float OVERRUN_MOTION_MIN = 0.9f;

	public const float OVERRUN_CHECK1_MIN = 0f;

	public const float OVERRUN_CHECK1_MAX = 0.25f;

	public const float OVERRUN_CHECK2_MIN = 1.5f;

	public const float OVERRUN_CHECK2_MAX = 2f;

	private static RaceInfo <RaceInfo>k__BackingField;

	private bool <IsRaceBgmStopped>k__BackingField;

	private bool <IsSkipToRaceEndCutIn>k__BackingField;

	protected bool _isSkippedToRaceEndCutIn;

	private bool <IsSkipToGateInEnd>k__BackingField;

	private bool <IsOpenedGate>k__BackingField;

	private CourseManager <CourseManager>k__BackingField;

	private CourseEventManager _courseEventManager;

	private RaceMainViewController <RaceMainView>k__BackingField;

	private IRaceView <RaceView>k__BackingField;

	private IRaceSound <RaceSound>k__BackingField;

	protected RaceTimeController _raceTime;

	protected IRaceResultReporter _resultReporter;

	protected IRaceHorseManager _horseManager;

	private IJikkyoAccessor <JikkyoAccessor>k__BackingField;

	private RaceEventManager <EventManager>k__BackingField;

	private RaceLoaderManager <RaceLoader>k__BackingField;

	private float <AccumulateTimeSinceStartWithRunUp>k__BackingField;

	private float <AccumulateTimeSinceStartWithoutRunUp>k__BackingField;

	private bool <IsInitialized>k__BackingField;

	protected RaceRandom _randomGenerator;

	private float _behindPosCheckLaneDistanceThresholdCached;

	private RaceParamDefine _paramDefine;

	private RaceCourseAdjustParam _raceCourseAdjustParam;

	private List<CourseStraight> _straightList;

	private Dictionary<StraightFrontType, List<CourseStraight>> _straightDic;

	private List<CourseCorner> _cornerList;

	private List<CourseSlope> _slopeList;

	private CourseLane _courseLane;

	private readonly List<List<float>> _raceDirtEnagyList = new List<List<float>>();

	private float _courseDistance2World = 1f;

	private bool _isCourseDistance2WorldInitialized;

	private float <DistanceDiffMax>k__BackingField;

	private bool <IsSkippingToLast>k__BackingField;

	private FastForwardMode <FastForward>k__BackingField;

	[SpecialName]
	public static RaceInfo get_RaceInfo()
	{
		return <RaceInfo>k__BackingField;
	}

	[SpecialName]
	public static void set_RaceInfo(RaceInfo value)
	{
		<RaceInfo>k__BackingField = value;
	}

	public static void DestroyRaceInfo()
	{
		//IL_01ef: Expected Obj, but got I4
		SceneManager instance = MonoSingleton<SceneManager>.get_Instance();
		ViewId nextViewId = instance._nextViewId;
		if (nextViewId > ViewId.TeamStadiumPaddock)
		{
			int num;
			if (nextViewId > ViewId.PracticeRacePaddock)
			{
				if (nextViewId > ViewId.TeamBuildingScout)
				{
					if (nextViewId == ViewId.TeamBuildingPaddock || nextViewId == ViewId.HeroesPaddock)
					{
						return;
					}
					num = 8361;
				}
				else
				{
					if (nextViewId == ViewId.ChallengeMatchPaddock)
					{
						return;
					}
					num = 8255;
				}
			}
			else if (nextViewId > ViewId.LegendRacePaddock)
			{
				if (nextViewId == ViewId.ChampionsPaddock || nextViewId == ViewId.RoomMatchPaddock)
				{
					return;
				}
				num = 6205;
			}
			else
			{
				if (nextViewId == ViewId.DailyRacePaddock)
				{
					return;
				}
				num = 5630;
			}
			if (nextViewId == (ViewId)num)
			{
				return;
			}
		}
		else if (nextViewId > ViewId.SingleModeScenarioTeamRacePaddock)
		{
			switch (nextViewId)
			{
			case ViewId.SingleModeScenarioVenusScenarioRacePaddock:
			case ViewId.SingleModeScenarioRacePaddock:
			case ViewId.SingleModeScenarioBreedersBCRacePaddock:
			case ViewId.MainStoryPaddock:
			case ViewId.TeamStadiumPaddock:
				return;
			}
		}
		else if (nextViewId > ViewId.SingleModePaddock)
		{
			object obj = nextViewId - 1605;
			if ((nint)obj < 2)
			{
				return;
			}
		}
		else if (nextViewId == ViewId.RaceMain || nextViewId == ViewId.SingleModePaddock)
		{
			return;
		}
		<RaceInfo>k__BackingField = null;
	}

	[SpecialName]
	public Mode get_RaceBootMode()
	{
		return (Mode)(<RaceMainView>k__BackingField?.<BootMode>k__BackingField ?? ((Mode)0));
	}

	[SpecialName]
	public abstract RaceState get_State();

	[SpecialName]
	public bool get_IsAfterRaceEndCutIn()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0044: Expected Obj, but got I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		RaceState state = get_State();
		object obj = state - 6;
		bool flag = (nint)obj < 0;
		bool flag2 = obj == null;
		object obj2 = state ^ (RaceState)6;
		object obj3 = state ^ obj;
		object obj4 = obj2 & obj3;
		bool flag3 = (nint)obj4 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		return flag4 & flag5;
	}

	[SpecialName]
	public abstract bool get_IsPlayingCutIn();

	[SpecialName]
	public abstract bool get_IsPlayingResultCutIn();

	[SpecialName]
	public bool get_IsRaceBgmStopped()
	{
		return <IsRaceBgmStopped>k__BackingField;
	}

	[SpecialName]
	public void set_IsRaceBgmStopped(bool value)
	{
		<IsRaceBgmStopped>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsSkipToRaceEndCutIn()
	{
		return <IsSkipToRaceEndCutIn>k__BackingField;
	}

	[SpecialName]
	protected void set_IsSkipToRaceEndCutIn(bool value)
	{
		<IsSkipToRaceEndCutIn>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsSkipToGateInEnd()
	{
		return <IsSkipToGateInEnd>k__BackingField;
	}

	[SpecialName]
	protected void set_IsSkipToGateInEnd(bool value)
	{
		<IsSkipToGateInEnd>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsOpenedGate()
	{
		return <IsOpenedGate>k__BackingField;
	}

	[SpecialName]
	protected void set_IsOpenedGate(bool value)
	{
		<IsOpenedGate>k__BackingField = value;
	}

	[SpecialName]
	public CourseManager get_CourseManager()
	{
		return <CourseManager>k__BackingField;
	}

	[SpecialName]
	protected void set_CourseManager(CourseManager value)
	{
		<CourseManager>k__BackingField = value;
	}

	[SpecialName]
	public RaceMainViewController get_RaceMainView()
	{
		return <RaceMainView>k__BackingField;
	}

	[SpecialName]
	public void set_RaceMainView(RaceMainViewController value)
	{
		<RaceMainView>k__BackingField = value;
	}

	[SpecialName]
	public IRaceView get_RaceView()
	{
		return <RaceView>k__BackingField;
	}

	[SpecialName]
	protected void set_RaceView(IRaceView value)
	{
		<RaceView>k__BackingField = value;
	}

	[SpecialName]
	public IRaceSound get_RaceSound()
	{
		return <RaceSound>k__BackingField;
	}

	[SpecialName]
	protected void set_RaceSound(IRaceSound value)
	{
		<RaceSound>k__BackingField = value;
	}

	[SpecialName]
	public abstract Jikkyo get_Jikkyo();

	[SpecialName]
	public IJikkyoAccessor get_JikkyoAccessor()
	{
		return <JikkyoAccessor>k__BackingField;
	}

	[SpecialName]
	protected void set_JikkyoAccessor(IJikkyoAccessor value)
	{
		<JikkyoAccessor>k__BackingField = value;
	}

	[SpecialName]
	public RaceEventManager get_EventManager()
	{
		return <EventManager>k__BackingField;
	}

	[SpecialName]
	private void set_EventManager(RaceEventManager value)
	{
		<EventManager>k__BackingField = value;
	}

	[SpecialName]
	public RaceLoaderManager get_RaceLoader()
	{
		return <RaceLoader>k__BackingField;
	}

	[SpecialName]
	public void set_RaceLoader(RaceLoaderManager value)
	{
		<RaceLoader>k__BackingField = value;
	}

	[SpecialName]
	public float get_AccumulateTimeSinceStartWithRunUp()
	{
		return <AccumulateTimeSinceStartWithRunUp>k__BackingField;
	}

	[SpecialName]
	protected void set_AccumulateTimeSinceStartWithRunUp(float value)
	{
		<AccumulateTimeSinceStartWithRunUp>k__BackingField = value;
	}

	[SpecialName]
	public float get_AccumulateTimeSinceStartWithoutRunUp()
	{
		return <AccumulateTimeSinceStartWithoutRunUp>k__BackingField;
	}

	[SpecialName]
	protected void set_AccumulateTimeSinceStartWithoutRunUp(float value)
	{
		<AccumulateTimeSinceStartWithoutRunUp>k__BackingField = value;
	}

	[SpecialName]
	public virtual int get_CurrentFrame()
	{
		return 0;
	}

	[SpecialName]
	public float get_ElapsedTime()
	{
		RaceTimeController raceTime = _raceTime;
		return raceTime.<MainDelta>k__BackingField;
	}

	[SpecialName]
	public float get_MainDeltaTimeScale()
	{
		RaceTimeController raceTime = _raceTime;
		return raceTime.<MainDeltaTimeScale>k__BackingField;
	}

	[SpecialName]
	public float get_CalculateElapsedTime()
	{
		RaceTimeController raceTime = _raceTime;
		float num = raceTime.<MainDeltaNoTimeScale>k__BackingField;
		float num2 = raceTime.<MainDeltaTimeScale>k__BackingField;
		return num * num2;
	}

	[SpecialName]
	public float get_SkillCutInElapsedTime()
	{
		RaceTimeController raceTime = _raceTime;
		return raceTime.<SkillCutInDelta>k__BackingField;
	}

	public abstract float GetSkillCutInRemainTime();

	[SpecialName]
	public bool get_IsInitialized()
	{
		return <IsInitialized>k__BackingField;
	}

	[SpecialName]
	protected void set_IsInitialized(bool value)
	{
		<IsInitialized>k__BackingField = value;
	}

	public abstract RaceSimulateData GetSimulateData();

	public abstract ReadOnlyCollection<RaceSimulateEventData> GetSimulateEventAsc();

	public int GetRandom(int min, int max)
	{
		RaceRandom randomGenerator = _randomGenerator;
		return randomGenerator.GetRandom(min, max);
	}

	public int GetRandom(int max)
	{
		RaceRandom randomGenerator = _randomGenerator;
		return randomGenerator.GetRandom(0, max);
	}

	public float GetRandom(float min, float max)
	{
		RaceRandom randomGenerator = _randomGenerator;
		return randomGenerator.GetRandom(min, max);
	}

	public float GetRandom(float max)
	{
		RaceRandom randomGenerator = _randomGenerator;
		return randomGenerator.GetRandom(0f, max);
	}

	[SpecialName]
	public RaceParamDefine get_ParamDefine()
	{
		return _paramDefine;
	}

	public MonitorAdjustData GetMonitorAdjustData()
	{
		object raceCourseAdjustParam = _raceCourseAdjustParam;
		if (raceCourseAdjustParam == null)
		{
			return new MonitorAdjustData();
		}
		RaceCourseAdjustParam raceCourseAdjustParam2 = _raceCourseAdjustParam;
		Data[] individualDataArray = raceCourseAdjustParam2.IndividualDataArray;
		int num = individualDataArray.Length;
		if (num >= 1)
		{
			int num2 = 0;
			int num3;
			do
			{
				Data data = individualDataArray[num2];
				int raceTrackId = data.RaceTrackId;
				RaceInfo raceInfo = <RaceInfo>k__BackingField;
				int raceTrackId2 = raceInfo.get_RaceTrackId();
				if (raceTrackId == raceTrackId2)
				{
					GroundType groundType = data.GroundType;
					RaceInfo raceInfo2 = <RaceInfo>k__BackingField;
					GroundType groundType2 = raceInfo2.get_GroundType();
					if (groundType == (GroundType)groundType2)
					{
						return data.MonitorAdjustData;
					}
				}
				num3 = individualDataArray.Length;
				num2++;
			}
			while (num2 < num3);
		}
		RaceCourseAdjustParam raceCourseAdjustParam3 = _raceCourseAdjustParam;
		return raceCourseAdjustParam3.CommonMonitorAdjustData;
	}

	public CameraAdjustData GetCameraAdjustData()
	{
		object raceCourseAdjustParam = _raceCourseAdjustParam;
		if (raceCourseAdjustParam == null)
		{
			return new CameraAdjustData();
		}
		RaceCourseAdjustParam raceCourseAdjustParam2 = _raceCourseAdjustParam;
		Data[] individualDataArray = raceCourseAdjustParam2.IndividualDataArray;
		int num = individualDataArray.Length;
		if (num >= 1)
		{
			int num2 = 0;
			int num3;
			do
			{
				Data data = individualDataArray[num2];
				int raceTrackId = data.RaceTrackId;
				RaceInfo raceInfo = <RaceInfo>k__BackingField;
				int raceTrackId2 = raceInfo.get_RaceTrackId();
				if (raceTrackId == raceTrackId2)
				{
					GroundType groundType = data.GroundType;
					RaceInfo raceInfo2 = <RaceInfo>k__BackingField;
					GroundType groundType2 = raceInfo2.get_GroundType();
					if (groundType == (GroundType)groundType2)
					{
						return data.CameraAdjustData;
					}
				}
				num3 = individualDataArray.Length;
				num2++;
			}
			while (num2 < num3);
		}
		RaceCourseAdjustParam raceCourseAdjustParam3 = _raceCourseAdjustParam;
		return raceCourseAdjustParam3.CommonCameraAdjustData;
	}

	[SpecialName]
	public int get_OverRunDistance()
	{
		//IL_000a: Expected I4, but got Obj
		//IL_0030: Expected Obj, but got I4
		int num = (int)_courseLane;
		if (num != 0)
		{
			return ((CourseLane)num).get_OverRunDistance();
		}
		return num;
	}

	[SpecialName]
	public Quaternion get_CourseLaneInvRotationFix()
	{
		//IL_0007: Expected VT, but got Obj
		return (Quaternion)this;
	}

	[SpecialName]
	public List<List<float>> get_RaceDirtEnagyList()
	{
		return _raceDirtEnagyList;
	}

	public void SaveDirtEnagy()
	{
		//IL_0747: Expected I, but got Obj
		//IL_0156: Expected I, but got Obj
		//IL_016b: Expected Obj, but got I
		//IL_017b: Expected Obj, but got I
		//IL_07a7: Expected Obj, but got I
		//IL_01a8: Expected Obj, but got I
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected Obj, but got Unknown
		//IL_0773: Expected Obj, but got I
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Expected Obj, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Expected Obj, but got Unknown
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Expected Obj, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected Obj, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Expected Obj, but got Unknown
		//IL_03cb: Expected I, but got Obj
		//IL_03db: Expected Obj, but got I
		//IL_05aa: Expected Obj, but got I
		//IL_030d: Expected I, but got Obj
		//IL_0356: Expected Obj, but got I
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Expected I4, but got Unknown
		//IL_0600: Expected Obj, but got I
		//IL_0519: Expected Obj, but got I
		//IL_06eb: Expected Obj, but got I
		//IL_0566: Expected Obj, but got I
		List<List<float>> raceDirtEnagyList = _raceDirtEnagyList;
		int size = raceDirtEnagyList._size;
		int num = ~size;
		int num2 = size & num;
		int num3 = 0;
		nint num4;
		while (true)
		{
			bool flag = num2 == num3;
			num4 = (nint)typeof(IRaceHorseAccessor);
			if (flag)
			{
				break;
			}
			List<float> list = raceDirtEnagyList.get_Item(num3);
			int version = list._version;
			num3++;
			int version2 = version + 1;
			list._size = 0;
			list._version = version2;
			raceDirtEnagyList = _raceDirtEnagyList;
		}
		int size2 = raceDirtEnagyList._size;
		int version3 = raceDirtEnagyList._version;
		int version4 = version3 + 1;
		raceDirtEnagyList._size = 0;
		raceDirtEnagyList._version = version4;
		if (size2 >= 1)
		{
			Array items = raceDirtEnagyList._items;
			Array.Clear(items, 0, size2);
		}
		IRaceHorseManager horseManager = _horseManager;
		RaceInfo raceInfo = <RaceInfo>k__BackingField;
		HorseData playerHorse = raceInfo.GetPlayerHorse(isValidOverride: false);
		nint num5 = (nint)horseManager;
		int horseIndex = playerHorse.horseIndex;
		object obj = num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v465 @ X8_v10 (Il2CppClass<Gallop.IRaceHorseManager>)+12E]");
		object obj2 = 0;
		if (obj2 == null)
		{
			goto IL_01f7;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v465 @ X8_v10 (Il2CppClass<Gallop.IRaceHorseManager>)+B0]");
		object obj3 = 0;
		object obj4 = obj3 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v506 @ X10_v41-8]");
			object obj5 = 0;
			if (obj5 == obj)
			{
				break;
			}
			obj2--;
			obj4 += 16;
			if ((nint)obj2 != 1)
			{
				continue;
			}
			goto IL_01f7;
		}
		object obj6 = obj4;
		object obj7 = obj6 + 9;
		object obj8 = obj7 << 4;
		object obj9 = num5 + obj8;
		object obj10 = obj9 + 312;
		goto IL_078f;
		IL_01f7:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_078f;
		IL_0467:
		RaceMainViewController raceMainViewController = <RaceMainView>k__BackingField;
		if (raceMainViewController != null)
		{
			Mode mode = raceMainViewController.<BootMode>k__BackingField;
			if (mode == (Mode)4)
			{
				Dictionary<GroundCondition, List<float>> sKIP_DIRT_ENERGY = RaceManagerStatic.SKIP_DIRT_ENERGY;
				RaceInfo raceInfo2 = <RaceInfo>k__BackingField;
				GroundCondition key = raceInfo2.<GroundCondition>k__BackingField;
				if (!sKIP_DIRT_ENERGY.TryGetValue(key, out var value))
				{
					return;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v390 @ X20_v7 (System.Array)+18]");
				object obj11 = 0;
				if ((nint)obj11 >= 1)
				{
					int num6 = 0;
					object obj12;
					do
					{
						List<List<float>> raceDirtEnagyList2 = _raceDirtEnagyList;
						raceDirtEnagyList2.Add(value);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v390 @ X20_v7 (System.Array)+18]");
						obj12 = 0;
						num6++;
					}
					while (num6 < (nint)obj12);
				}
				return;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v390 @ X20_v7 (System.Array)+18]");
		object obj13 = 0;
		if ((nint)obj13 < 1)
		{
			return;
		}
		int num7 = 0;
		Array array;
		object obj14;
		do
		{
			int num8 = num7 << 3;
			int num9 = array + num8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v379 @ X8_v29 (System.Int32)+20]");
			IHorseRaceInfo horseRaceInfo = (IHorseRaceInfo)0;
			IRaceView raceView = <RaceView>k__BackingField;
			int horseIndex2 = horseRaceInfo.get_HorseIndex();
			RaceModelController modelController = raceView.GetModelController(horseIndex2);
			if (!(modelController == null) && ((ModelControllerBehaviour)(object)modelController).TryGetModelComponent(out DirtController result))
			{
				List<float> list2 = new List<float>(3);
				IEnumerable<float> dirtEnergy = result._dirtEnergy;
				list2.AddRange(dirtEnergy);
				List<List<float>> raceDirtEnagyList3 = _raceDirtEnagyList;
				raceDirtEnagyList3.Add(list2);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v390 @ X20_v7 (System.Array)+18]");
			obj14 = 0;
			num7++;
		}
		while (num7 < (nint)obj14);
		return;
		IL_078f:
		object obj15 = obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v536 @ X0_v8+8]");
		object obj16 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v538 @ X8_v12 (should have been resolved before IL gen)");
		RaceInfo raceInfo3 = <RaceInfo>k__BackingField;
		RaceType raceType = raceInfo3.<RaceType>k__BackingField;
		IHorseRaceInfo horseRaceInfo2 = default;
		Comparison<IHorseRaceInfo> comparison;
		if (!RaceUtil.IsTeamMode(raceType))
		{
			RaceInfo raceInfo4 = <RaceInfo>k__BackingField;
			RaceType raceType2 = raceInfo4.<RaceType>k__BackingField;
			if (raceType2 != (RaceType)9)
			{
				IHorseRaceInfo[] array2 = new IHorseRaceInfo[1];
				if (horseRaceInfo2 != null)
				{
					nint num10 = (nint)array2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v692 @ X8_v78 (Il2CppClass<System.Array>)+40]");
					object obj17 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B70");
					object obj18 = default;
					if (obj18 == null)
					{
						throw new ArrayTypeMismatchException();
					}
				}
				array2[0] = horseRaceInfo2;
				array = array2;
				goto IL_0467;
			}
			TempData instance = Singleton<TempData>._instance;
			PracticeRaceTempData practiceRaceData = instance.PracticeRaceData;
			IEnumerable<int> source = (IEnumerable<int>)practiceRaceData.<RaceMainHorseIndexList>k__BackingField;
			nint method = default;
			Func<int, IHorseRaceInfo> selector = new Func<int, IHorseRaceInfo>(this, method);
			nint num11 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v833 @ X8_v90 (Il2CppClass<Gallop.RaceManager>)+250]");
			method = 0;
			IEnumerable<int> source2 = Enumerable.Select(source, selector);
			object sourceArray = Enumerable.ToArray((IEnumerable<IHorseRaceInfo>)source2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v321 @ X0_v74 (System.Object)+18]");
			object obj19 = 0;
			IHorseRaceInfo[] array3 = new IHorseRaceInfo[obj19];
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v321 @ X0_v74 (System.Object)+18]");
			int length = 0;
			Array.Copy((Array)sourceArray, array3, length);
			comparison = <>c.static_10;
			bool flag2 = comparison == null;
			bool flag3 = !flag2;
			array = array3;
			if (!flag3)
			{
				object obj20 = <>c.<>9;
				comparison = (<>c.static_10 = ((<>c)obj20).<SaveDirtEnagy>b__126_1);
				array = array3;
			}
		}
		else
		{
			int teamId = horseRaceInfo2.get_TeamId();
			IHorseRaceInfo[] teamMemberHorseInfoArray = GetTeamMemberHorseInfoArray(teamId);
			int num12 = teamMemberHorseInfoArray.Length;
			IHorseRaceInfo[] array4 = new IHorseRaceInfo[num12];
			int length2 = teamMemberHorseInfoArray.Length;
			Array.Copy(teamMemberHorseInfoArray, array4, length2);
			comparison = <>c.static_8;
			bool flag4 = comparison == null;
			bool flag5 = !flag4;
			array = array4;
			if (!flag5)
			{
				object obj21 = <>c.<>9;
				comparison = (<>c.static_8 = ((<>c)obj21).<SaveDirtEnagy>b__126_0);
				array = array4;
			}
		}
		Array.Sort(array, comparison);
		goto IL_0467;
	}

	public static void GetUseCharacterEnvironmentTexture(out bool isUseWetTexture, out bool isUseDirtTexture)
	{
		isUseWetTexture.m_value = false;
		isUseDirtTexture.m_value = false;
		RaceInfo raceInfo = <RaceInfo>k__BackingField;
		if (raceInfo == null)
		{
			return;
		}
		Weather weather = raceInfo.<Weather>k__BackingField;
		if (weather != (Weather)3)
		{
			Weather weather2 = raceInfo.<Weather>k__BackingField;
			if (weather2 != (Weather)4)
			{
				goto IL_00db;
			}
		}
		isUseWetTexture.m_value = true;
		goto IL_00db;
		IL_00db:
		RaceInfo raceInfo2 = <RaceInfo>k__BackingField;
		GroundCondition groundCondition = raceInfo2.<GroundCondition>k__BackingField;
		if (groundCondition != GroundCondition.Good)
		{
			bool isUseDirtController = RaceQualitySettings.get_IsUseDirtController();
			isUseDirtTexture.m_value = isUseDirtController;
		}
	}

	protected override void OnFinalize()
	{
		IRaceView raceView = <RaceView>k__BackingField;
		if (raceView != null)
		{
			raceView.Release();
			<RaceView>k__BackingField = null;
		}
		CourseLane courseLane = _courseLane;
		if (courseLane != null)
		{
			courseLane.Exit();
			_courseLane = null;
		}
		RaceEventManager raceEventManager = <EventManager>k__BackingField;
		if (raceEventManager != null)
		{
			raceEventManager.Release();
			<EventManager>k__BackingField = null;
		}
		IRaceSound raceSound = <RaceSound>k__BackingField;
		if (raceSound != null)
		{
			raceSound.Release();
			<RaceSound>k__BackingField = null;
		}
		IRaceHorseManager horseManager = _horseManager;
		if (horseManager != null)
		{
			horseManager.Release();
			_horseManager = null;
		}
	}

	public IEnumerator Init()
	{
		<Init>d__129 obj = new <Init>d__129();
		obj.<>1__state = 0;
		obj.<>4__this = this;
		return obj;
	}

	public virtual IEnumerator CaptureGoal()
	{
		<CaptureGoal>d__130 obj = new <CaptureGoal>d__130();
		obj.<>1__state = 0;
		return obj;
	}

	public virtual void EnableCameraBus(float fov, Vector3 cameraPos, Vector3 cameraForward, int targetHorseIndex)
	{
	}

	public virtual void EnableCameraBus(float fov, Vector3 cameraPos, Vector3 cameraForward, Vector3 targetPos, Vector3 targetForward)
	{
	}

	public virtual void DisableCameraBus()
	{
	}

	protected void CacheBehindPosCheckLaneDistanceThreshold()
	{
		RaceParamDefine paramDefine = _paramDefine;
		float behindPosCheckLaneDistanceMeterThreshold = paramDefine.BehindPosCheckLaneDistanceMeterThreshold;
		double num = (double)behindPosCheckLaneDistanceMeterThreshold / 18.0;
		_behindPosCheckLaneDistanceThresholdCached = (float)num;
	}

	protected abstract IEnumerator _InitDerivedBefore();

	protected abstract IEnumerator _InitDerivedAfter();

	protected abstract IJikkyoAccessor _CreateJikkyouAccessor();

	protected abstract IRaceSound _CreateRaceSound();

	protected abstract IRaceHorseManager _CreateRaceHorseManager();

	protected abstract IRaceResultReporter _CreateResultReporter();

	protected virtual void InitEventManager()
	{
		RaceInfo raceInfo = <RaceInfo>k__BackingField;
		int runUpDistance = raceInfo.get_RunUpDistance();
		RaceEventManager raceEventManager = (<EventManager>k__BackingField = new RaceEventManager(runUpDistance));
		RaceEventCallbackHorse1Values callback = EventGroundTypeChange;
		raceEventManager.Add(RaceEvent.EventParam, callback);
		RaceEventManager raceEventManager2 = <EventManager>k__BackingField;
		RaceEventCallbackHorse1Values callback2 = EventStraightChange;
		raceEventManager2.Add(RaceEvent.EventParam, callback2);
		RaceEventManager raceEventManager3 = <EventManager>k__BackingField;
		RaceEventCallbackHorse1Values callback3 = EventCornerChange;
		raceEventManager3.Add(RaceEvent.EventParam, callback3);
		RaceEventManager raceEventManager4 = <EventManager>k__BackingField;
		RaceEventCallbackHorse1Values callback4 = EventLaneMaxChange;
		raceEventManager4.Add(RaceEvent.EventParam, callback4);
		RaceEventManager raceEventManager5 = <EventManager>k__BackingField;
		RaceEventCallbackHorse1Values callback5 = EventSlopeChange;
		raceEventManager5.Add(RaceEvent.EventParam, callback5);
	}

	protected void _InitCourseLane()
	{
		//IL_0088: Expected Obj, but got I4
		RaceInfo raceInfo = <RaceInfo>k__BackingField;
		Rotation rotation = raceInfo.<RotationCategory>k__BackingField;
		CourseLane courseLane = new CourseLane();
		RaceLoaderManager raceLoaderManager = <RaceLoader>k__BackingField;
		_courseLane = courseLane;
		CourseLaneAnim courseLaneAnim = raceLoaderManager.get_CourseLaneAnim();
		RaceLoaderManager raceLoaderManager2 = <RaceLoader>k__BackingField;
		CourseLaneAnim courseOverRunLaneAnim = raceLoaderManager2.get_CourseOverRunLaneAnim();
		RaceInfo raceInfo2 = <RaceInfo>k__BackingField;
		int courseDistanceWithRunUp = raceInfo2.GetCourseDistanceWithRunUp();
		object obj = rotation - 2;
		bool flag = obj == null;
		bool isCourseRight = !flag;
		courseLane.Init(isCourseRight, courseLaneAnim, courseOverRunLaneAnim, courseDistanceWithRunUp);
	}

	protected abstract void CreateRaceView();

	protected void CreateCourseEvent()
	{
		CourseEventManager courseEventManager = new CourseEventManager();
		RaceLoaderManager raceLoaderManager = <RaceLoader>k__BackingField;
		_courseEventManager = courseEventManager;
		GameObject courseEventParamPrefab = raceLoaderManager.get_CourseEventParamPrefab();
		object component = courseEventParamPrefab.GetComponent<CourseParamTable>();
		CourseEventManager courseEventManager2 = _courseEventManager;
		Mode bootMode = (Mode)(<RaceMainView>k__BackingField?.<BootMode>k__BackingField ?? ((Mode)0));
		courseEventManager2.Init((CourseParamTable)component, bootMode);
	}

	public float GetCourceBankAngle(float distance)
	{
		CourseLane courseLane = _courseLane;
		return courseLane.GetCourseBankAngle(distance);
	}

	public Vector3 GetStartPosition()
	{
		//IL_0007: Expected VT, but got Obj
		return (Vector3)this;
	}

	public Quaternion GetStartRotation()
	{
		//IL_0007: Expected VT, but got Obj
		return (Quaternion)this;
	}

	public void GetLaneTransform(float distance, out Vector3 position, out Quaternion rotation)
	{
		CourseLane courseLane = _courseLane;
		courseLane.GetLaneTransform(distance, out position, out rotation);
	}

	[SpecialName]
	public float get_CourseDistance2World()
	{
		return _courseDistance2World;
	}

	protected void _InitCourseDistance2World()
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected I4, but got Unknown
		//IL_00d9: Expected I4, but got F4
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected I4, but got Unknown
		Vector3 posWorld = default;
		posWorld.z = 0f;
		posWorld.x = 0f;
		Vector3 posLaneOrigin = default;
		posLaneOrigin.x = 0f;
		Quaternion rot = default;
		rot.x = 0f;
		RaceUtil.CalcWorldTransform(0f, 0f, out posLaneOrigin, out posWorld, out rot);
		RaceUtil.CalcWorldTransform(1f, 0f, out posLaneOrigin, out var posWorld2, out rot);
		float x = posWorld.x;
		float y = posWorld.y;
		float z = posWorld.z;
		float y2 = posWorld2.y;
		int num = (int)(x - posWorld2);
		float num2 = y - y2;
		int num3 = num * num;
		float num4 = num2 * num2;
		int num5 = (int)(z * z);
		int num6 = (int)(num3 + num4);
		float courseDistance2World = (float)num5 + (float)num6;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FSQRT not yet implemented.\"");
		_courseDistance2World = courseDistance2World;
		_isCourseDistance2WorldInitialized = true;
	}

	private void EventGroundTypeChange(IHorseRaceInfo horse1, int param, int[] values)
	{
		if (horse1 == null || param != 1 || values == null)
		{
			return;
		}
		GroundType groundType = horse1.get_GroundType();
		int num = values[0];
		if (groundType != (GroundType)num)
		{
			horse1.set_GroundType((GroundType)num);
			IRaceView raceView = <RaceView>k__BackingField;
			int horseIndex = horse1.get_HorseIndex();
			RaceModelController modelController = raceView.GetModelController(horseIndex);
			if (modelController != null)
			{
				RaceLoaderManager raceLoaderManager = <RaceLoader>k__BackingField;
				GameObject[] raceFootEffects = raceLoaderManager.get_RaceFootEffects();
				modelController.OnChangeGroundType(raceFootEffects, (GroundType)num);
			}
		}
	}

	private unsafe void EventStraightChange(IHorseRaceInfo horse1, int param, int[] values)
	{
		//IL_0678: Expected I4, but got I8
		//IL_06a2: Expected Obj, but got Ref
		//IL_06aa: Expected Obj, but got Ref
		//IL_06b8: Expected I, but got Obj
		//IL_014b: Expected I, but got Obj
		//IL_0153: Expected Obj, but got I
		//IL_0163: Expected Obj, but got I
		//IL_00e5: Expected Obj, but got I
		//IL_0190: Expected Obj, but got I
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected Obj, but got Unknown
		//IL_075b: Expected Obj, but got I
		//IL_0114: Expected Obj, but got I
		//IL_023a: Expected I, but got Obj
		//IL_0242: Expected Obj, but got I
		//IL_0252: Expected Obj, but got I
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Expected Obj, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected Obj, but got Unknown
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected Obj, but got Unknown
		//IL_06fc: Invalid comparison between Obj and VT
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected Obj, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected Obj, but got Unknown
		//IL_0805: Expected Obj, but got I
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_081d: Expected Obj, but got Unknown
		//IL_027f: Expected Obj, but got I
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Expected Obj, but got Unknown
		//IL_0129: Expected Obj, but got I
		//IL_07d1: Expected Obj, but got I
		//IL_0725: Invalid comparison between Obj and VT
		//IL_0332: Expected I, but got Obj
		//IL_033a: Expected Obj, but got I
		//IL_034a: Expected Obj, but got I
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected Obj, but got Unknown
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Expected Obj, but got Unknown
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Expected Obj, but got Unknown
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Expected Obj, but got Unknown
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Expected Obj, but got Unknown
		//IL_087e: Expected Obj, but got I
		//IL_0891: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Expected Obj, but got Unknown
		//IL_0377: Expected Obj, but got I
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Expected Obj, but got Unknown
		//IL_084a: Expected Obj, but got I
		//IL_042a: Expected I, but got Obj
		//IL_0432: Expected Obj, but got I
		//IL_0442: Expected Obj, but got I
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Expected Obj, but got Unknown
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Expected Obj, but got Unknown
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Expected Obj, but got Unknown
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Expected Obj, but got Unknown
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Expected Obj, but got Unknown
		//IL_0902: Expected Obj, but got I
		//IL_0914: Expected I, but got Obj
		//IL_091c: Expected Obj, but got I
		//IL_092c: Expected Obj, but got I
		//IL_046f: Expected Obj, but got I
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Expected Obj, but got Unknown
		//IL_08ce: Expected Obj, but got I
		//IL_098d: Expected Obj, but got I
		//IL_052a: Expected Obj, but got I
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Expected Obj, but got Unknown
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Expected Obj, but got Unknown
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Expected Obj, but got Unknown
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Expected Obj, but got Unknown
		//IL_0959: Expected Obj, but got I
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Expected Obj, but got Unknown
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Expected Obj, but got Unknown
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Expected Obj, but got Unknown
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Expected Obj, but got Unknown
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Expected Obj, but got Unknown
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Expected Obj, but got Unknown
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Expected Obj, but got Unknown
		if (horse1 == null || param != 2 || values == null)
		{
			return;
		}
		CourseEventManager courseEventManager = _courseEventManager;
		bool isExistLastStraightEvent = courseEventManager.get_IsExistLastStraightEvent();
		if (!StandaloneSimulator.RaceUtil.GetStraightParam(values, isExistLastStraightEvent, out var isStart, out var frontType, out var isLast))
		{
			return;
		}
		bool isStraight = horse1.get_IsStraight();
		bool flag = !isStart;
		bool isStraight2 = !flag;
		horse1.set_IsStraight(isStraight2);
		horse1.set_CurStraightFrontType(frontType);
		bool flag2 = !isLast;
		bool isLastStraightCourseEvent = !flag2;
		horse1.set_IsLastStraightCourseEvent(isLastStraightCourseEvent);
		horse1.set_CurStraightTypeNumber(-1);
		if (!isStart)
		{
			return;
		}
		List<CourseStraight> straightList = _straightList;
		global::Enumerator<CourseStraight> enumerator = straightList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			CourseStraight current = enumerator._current;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v365 @ X22_v14 (StandaloneSimulator.CourseStraight)+1C]");
			object obj = 0;
			if ((nint)obj != (nint)frontType)
			{
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v365 @ X22_v14 (StandaloneSimulator.CourseStraight)+10]");
			object obj2 = 0;
			float distance = horse1.GetDistance();
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) <= System.Runtime.CompilerServices.Unsafe.As<global::Enumerator<CourseStraight>, UIntPtr>(ref enumerator))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v365 @ X22_v14 (StandaloneSimulator.CourseStraight)+14]");
				object obj3 = 0;
				float distance2 = horse1.GetDistance();
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) >= System.Runtime.CompilerServices.Unsafe.As<global::Enumerator<CourseStraight>, UIntPtr>(ref enumerator))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v365 @ X22_v14 (StandaloneSimulator.CourseStraight)+20]");
					int curStraightTypeNumber = 0;
					horse1.set_CurStraightTypeNumber(curStraightTypeNumber);
					break;
				}
			}
		}
		enumerator.Dispose();
		object obj4 = (object)(&isLast);
		object obj5 = (object)(&frontType);
		nint num = (nint)typeof(IHorseRaceInfo);
		nint num2 = (nint)horse1;
		object obj6 = num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v551 @ X8_v11 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
		object obj7 = 0;
		if (obj7 == null)
		{
			goto IL_01df;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v551 @ X8_v11 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
		object obj8 = 0;
		object obj9 = obj8 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v648 @ X10_v32-8]");
			object obj10 = 0;
			if (obj10 == obj6)
			{
				break;
			}
			obj7--;
			obj9 += 16;
			if ((nint)obj7 != 1)
			{
				continue;
			}
			goto IL_01df;
		}
		object obj11 = obj9;
		object obj12 = obj11 + 140;
		object obj13 = obj12 << 4;
		object obj14 = num2 + obj13;
		object obj15 = obj14 + 312;
		goto IL_0777;
		IL_0777:
		object obj16 = obj15;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v704 @ X0_v21+8]");
		int num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v230 @ X8_v13 (should have been resolved before IL gen)");
		if (isStraight)
		{
			return;
		}
		nint num4 = (nint)horse1;
		object obj17 = num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v730 @ X8_v14 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
		object obj18 = 0;
		if (obj18 == null)
		{
			goto IL_02ce;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v730 @ X8_v14 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
		object obj19 = 0;
		object obj20 = obj19 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v824 @ X10_v27-8]");
			object obj21 = 0;
			if (obj21 == obj17)
			{
				break;
			}
			obj18--;
			obj20 += 16;
			if ((nint)obj18 != 1)
			{
				continue;
			}
			goto IL_02ce;
		}
		object obj22 = obj20;
		object obj23 = obj22 + 149;
		object obj24 = obj23 << 4;
		object obj25 = num4 + obj24;
		object obj26 = obj25 + 312;
		goto IL_07ed;
		IL_07ed:
		object obj27 = obj26;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v871 @ X0_v24+8]");
		object obj28 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v231 @ X8_v16 (should have been resolved before IL gen)");
		object obj30 = default;
		object obj29 = obj30 & 1;
		if (obj29 == null)
		{
			return;
		}
		nint num5 = (nint)horse1;
		object obj31 = num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v916 @ X8_v17 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
		object obj32 = 0;
		if (obj32 == null)
		{
			goto IL_03c6;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v916 @ X8_v17 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
		object obj33 = 0;
		object obj34 = obj33 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1000 @ X10_v22-8]");
			object obj35 = 0;
			if (obj35 == obj31)
			{
				break;
			}
			obj32--;
			obj34 += 16;
			if ((nint)obj32 != 1)
			{
				continue;
			}
			goto IL_03c6;
		}
		object obj36 = obj34;
		object obj37 = obj36 + 111;
		object obj38 = obj37 << 4;
		object obj39 = num5 + obj38;
		object obj40 = obj39 + 312;
		goto IL_0866;
		IL_0975:
		object obj42 = default;
		object obj41 = obj42;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1272 @ X0_v33+8]");
		object obj43 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v228 @ X8_v25 (should have been resolved before IL gen)");
		return;
		IL_02ce:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num3 = 149;
		goto IL_07ed;
		IL_0866:
		object obj44 = obj40;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1037 @ X0_v27+8]");
		object obj45 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v232 @ X8_v19 (should have been resolved before IL gen)");
		object obj47 = default;
		object obj46 = obj47 & 1;
		if (obj46 != null)
		{
			return;
		}
		nint num6 = (nint)horse1;
		object obj48 = num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1042 @ X8_v20 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
		object obj49 = 0;
		if (obj49 == null)
		{
			goto IL_04be;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1042 @ X8_v20 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
		object obj50 = 0;
		object obj51 = obj50 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1084 @ X10_v17-8]");
			object obj52 = 0;
			if (obj52 == obj48)
			{
				break;
			}
			obj49--;
			obj51 += 16;
			if ((nint)obj49 != 1)
			{
				continue;
			}
			goto IL_04be;
		}
		object obj53 = obj51;
		object obj54 = obj53 + 107;
		object obj55 = obj54 << 4;
		object obj56 = num6 + obj55;
		object obj57 = obj56 + 312;
		goto IL_08ea;
		IL_01df:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_0777;
		IL_03c6:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num3 = 111;
		goto IL_0866;
		IL_08ea:
		object obj58 = obj57;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1180 @ X0_v30+8]");
		object obj59 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v1182 @ X8_v22 (should have been resolved before IL gen)");
		nint num7 = (nint)horse1;
		object obj60 = num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1186 @ X8_v23 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
		object obj61 = 0;
		if (obj61 == null)
		{
			goto IL_0579;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1186 @ X8_v23 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
		object obj62 = 0;
		object obj63 = obj62 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1244 @ X10_v12-8]");
			object obj64 = 0;
			if (obj64 == obj60)
			{
				break;
			}
			obj61--;
			obj63 += 16;
			if ((nint)obj61 != 1)
			{
				continue;
			}
			goto IL_0579;
		}
		object obj65 = obj63;
		object obj66 = obj65 + 110;
		object obj67 = obj66 << 4;
		object obj68 = num7 + obj67;
		obj42 = obj68 + 312;
		goto IL_0975;
		IL_04be:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num3 = 107;
		goto IL_08ea;
		IL_0579:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_0975;
	}

	private void EventCornerChange(IHorseRaceInfo horse1, int param, int[] values)
	{
		if (horse1 == null || param != 0 || values == null)
		{
			return;
		}
		int num = values.Length;
		if (num >= 2)
		{
			int num2 = values[0];
			IRaceView raceView = <RaceView>k__BackingField;
			int horseIndex = horse1.get_HorseIndex();
			RaceModelController modelController = raceView.GetModelController(horseIndex);
			if (modelController != null)
			{
				modelController.OnChangeCorner(num2);
			}
			float distance = horse1.GetDistance();
			float num3 = default;
			CourseCorner corner = GetCorner(num2, num3);
			int isFinalCorner;
			if (corner != null)
			{
				bool flag = corner.<IsFinalCorner>k__BackingField;
				bool flag2 = !flag;
				bool flag3 = !flag2;
				isFinalCorner = (flag3 ? 1 : 0);
			}
			else
			{
				isFinalCorner = 0;
			}
			horse1.set_IsFinalCorner((byte)isFinalCorner != 0);
			horse1.set_IsCornerEventPassed(value: true);
			horse1.set_IsStraight(value: false);
			horse1.set_CurCorner(num2);
			float cornerEndDistance;
			if (corner != null)
			{
				cornerEndDistance = corner.<EndDistance>k__BackingField;
			}
			else
			{
				float distance2 = horse1.GetDistance();
				cornerEndDistance = num3 + 1.128792E+09f;
			}
			horse1.set_CornerEndDistance(cornerEndDistance);
		}
	}

	private void EventSlopeChange(IHorseRaceInfo horse1, int param, int[] values)
	{
		//IL_0441: Expected F4, but got I4
		//IL_0128: Expected I, but got Obj
		//IL_0138: Expected Obj, but got I
		//IL_0085: Expected I, but got Obj
		//IL_0095: Expected Obj, but got I
		//IL_0577: Expected I, but got Obj
		//IL_0587: Expected Obj, but got I
		//IL_0165: Expected Obj, but got I
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected Obj, but got Unknown
		//IL_052f: Expected Obj, but got I
		//IL_04f2: Expected I, but got Obj
		//IL_0502: Expected Obj, but got I
		//IL_00c2: Expected Obj, but got I
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_06ce: Expected Obj, but got I
		//IL_038d: Expected Obj, but got I
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Expected Obj, but got Unknown
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Expected Obj, but got Unknown
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Expected Obj, but got Unknown
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Expected Obj, but got Unknown
		//IL_04ab: Expected Obj, but got I
		//IL_0694: Expected Obj, but got I
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected Obj, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected Obj, but got Unknown
		//IL_05eb: Expected I, but got Obj
		//IL_05f8: Expected I4, but got F4
		//IL_0608: Expected Obj, but got I
		//IL_0217: Expected Obj, but got I
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Expected Obj, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected Obj, but got Unknown
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Expected Obj, but got Unknown
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Expected Obj, but got Unknown
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Expected Obj, but got Unknown
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Expected Obj, but got Unknown
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Expected Obj, but got Unknown
		//IL_05b4: Expected Obj, but got I
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Expected Obj, but got Unknown
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Expected Obj, but got Unknown
		//IL_066f: Expected Obj, but got I
		//IL_028e: Expected Obj, but got I
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Expected Obj, but got Unknown
		//IL_0635: Expected Obj, but got I
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected Obj, but got Unknown
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Expected Obj, but got Unknown
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Expected Obj, but got Unknown
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Expected Obj, but got Unknown
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Expected Obj, but got Unknown
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected Obj, but got Unknown
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Expected Obj, but got Unknown
		float slopeLength = 0f;
		if (horse1 == null || param != 11 || values == null || !CourseParam.GetSlopeValue(values, out var slopePer, out var slopeType, out slopeLength))
		{
			return;
		}
		float distance = horse1.GetDistance();
		float distance2 = default;
		CourseSlope slope = GetSlope(distance2, slopeType);
		if (slope != null)
		{
			nint num = (nint)horse1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ X8_v16 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
			object obj = 0;
			if (obj == null)
			{
				goto IL_0111;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ X8_v16 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
			object obj2 = 0;
			object obj3 = obj2 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v294 @ X10_v32-8]");
				object obj4 = 0;
				if (obj4 == typeof(IHorseRaceInfo))
				{
					break;
				}
				obj--;
				obj3 += 16;
				if ((nint)obj != 1)
				{
					continue;
				}
				goto IL_0111;
			}
			object obj5 = obj3;
			object obj6 = obj5 + 90;
			object obj7 = obj6 << 4;
			object obj8 = num + obj7;
			object obj9 = obj8 + 312;
			goto IL_04cd;
		}
		nint num2 = (nint)horse1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ X8_v8 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
		object obj10 = 0;
		if (obj10 == null)
		{
			goto IL_01b4;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ X8_v8 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
		object obj11 = 0;
		object obj12 = obj11 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v315 @ X10_v14-8]");
			object obj13 = 0;
			if (obj13 == typeof(IHorseRaceInfo))
			{
				break;
			}
			obj10--;
			obj12 += 16;
			if ((nint)obj10 != 1)
			{
				continue;
			}
			goto IL_01b4;
		}
		object obj14 = obj12;
		object obj15 = obj14 + 90;
		object obj16 = obj15 << 4;
		object obj17 = num2 + obj16;
		object obj18 = obj17 + 312;
		goto IL_0551;
		IL_05d6:
		horse1.set_SlopePer(slopePer);
		nint num3 = (nint)horse1;
		int num4 = (int)slope.<EndDistance>k__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v525 @ X8_v22 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
		object obj19 = 0;
		if (obj19 == null)
		{
			goto IL_02dd;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v525 @ X8_v22 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
		object obj20 = 0;
		object obj21 = obj20 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v605 @ X10_v22-8]");
			object obj22 = 0;
			if (obj22 == typeof(IHorseRaceInfo))
			{
				break;
			}
			obj19--;
			obj21 += 16;
			if ((nint)obj19 != 1)
			{
				continue;
			}
			goto IL_02dd;
		}
		object obj23 = obj21;
		object obj24 = obj23 + 95;
		object obj25 = obj24 << 4;
		object obj26 = num3 + obj25;
		object obj27 = obj26 + 312;
		goto IL_0657;
		IL_0111:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_04cd;
		IL_04cd:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v355 @ X0_v23+8]");
		int num5 = 0;
		horse1.set_SlopeType(slopeType);
		nint num6 = (nint)horse1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v362 @ X8_v19 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
		object obj28 = 0;
		if (obj28 == null)
		{
			goto IL_0266;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v362 @ X8_v19 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
		object obj29 = 0;
		object obj30 = obj29 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v457 @ X10_v27-8]");
			object obj31 = 0;
			if (obj31 == typeof(IHorseRaceInfo))
			{
				break;
			}
			obj28--;
			obj30 += 16;
			if ((nint)obj28 != 1)
			{
				continue;
			}
			goto IL_0266;
		}
		goto IL_05d6;
		IL_06e4:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v130 @ X8_v7 (should have been resolved before IL gen)");
		return;
		IL_06b6:
		object obj33 = default;
		object obj32 = obj33;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v550 @ X0_v15+8]");
		object obj34 = 0;
		int num7 = 0;
		IHorseRaceInfo horseRaceInfo = horse1;
		goto IL_06e4;
		IL_03dc:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num5 = 93;
		goto IL_06b6;
		IL_02dd:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num5 = 95;
		goto IL_0657;
		IL_0266:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num5 = 93;
		goto IL_05d6;
		IL_0657:
		obj32 = obj27;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v631 @ X0_v29+8]");
		obj34 = 0;
		num7 = num4;
		horseRaceInfo = horse1;
		goto IL_06e4;
		IL_01b4:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_0551;
		IL_0551:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v387 @ X0_v12+8]");
		num5 = 0;
		horse1.set_SlopeType(SlopeType.Null);
		nint num8 = (nint)horse1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v394 @ X8_v11 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
		object obj35 = 0;
		if (obj35 == null)
		{
			goto IL_03dc;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v394 @ X8_v11 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
		object obj36 = 0;
		object obj37 = obj36 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v478 @ X10_v9-8]");
			object obj38 = 0;
			if (obj38 == typeof(IHorseRaceInfo))
			{
				break;
			}
			obj35--;
			obj37 += 16;
			if ((nint)obj35 != 1)
			{
				continue;
			}
			goto IL_03dc;
		}
		object obj39 = obj37;
		object obj40 = obj39 + 93;
		object obj41 = obj40 << 4;
		object obj42 = num8 + obj41;
		obj33 = obj42 + 312;
		goto IL_06b6;
	}

	private CourseSlope GetSlope(float distance, SlopeType slopeType)
	{
		//IL_009c: Invalid comparison between F4 and I4
		//IL_00ba: Expected Obj, but got I4
		List<CourseSlope> slopeList = _slopeList;
		float num = distance;
		int num2 = 0;
		CourseSlope courseSlope;
		while (true)
		{
			int size = slopeList._size;
			if (num2 < size)
			{
				courseSlope = slopeList.get_Item(num2);
				SlopeType slopeType2 = courseSlope.<SlopeType>k__BackingField;
				if (slopeType2 == slopeType)
				{
					num = courseSlope.<StartDistance>k__BackingField;
					bool flag = num < distance;
					bool flag2 = !flag;
					float num3 = num - distance;
					bool flag3 = num3 == 0f;
					bool flag4 = !flag3;
					object obj = flag2 & flag4;
					if (obj == null)
					{
						num = courseSlope.<EndDistance>k__BackingField;
						if (!(num < distance))
						{
							break;
						}
					}
				}
				slopeList = _slopeList;
				num2++;
				continue;
			}
			courseSlope = null;
			break;
		}
		return courseSlope;
	}

	private static void EventLaneMaxChange(IHorseRaceInfo horse1, int param, int[] values)
	{
		if (param != 3)
		{
			return;
		}
		RaceInfo raceInfo = <RaceInfo>k__BackingField;
		bool isStoryRace = raceInfo.get_IsStoryRace();
		if (values != null && horse1 != null && !isStoryRace)
		{
			int num = values.Length;
			if (num >= 1)
			{
				int num2 = values[0];
				float laneDistanceMax = (float)num2 / 10000f;
				horse1.set_LaneDistanceMax(laneDistanceMax);
			}
		}
	}

	protected void _InitRaceDefine()
	{
		RaceLoaderManager raceLoaderManager = <RaceLoader>k__BackingField;
		RaceParamDefine raceParamDefine = raceLoaderManager.get_RaceParamDefine();
		RaceLoaderManager raceLoaderManager2 = <RaceLoader>k__BackingField;
		_paramDefine = raceParamDefine;
		RaceCourseAdjustParam raceCourseAdjustParam = raceLoaderManager2.get_RaceCourseAdjustParam();
		_raceCourseAdjustParam = raceCourseAdjustParam;
	}

	protected void _InitRaceBaseSpeed()
	{
		RaceInfo raceInfo = <RaceInfo>k__BackingField;
		RaceParamDefine paramDefine = _paramDefine;
		raceInfo.InitBaseSpeed(paramDefine);
		RaceInfo raceInfo2 = <RaceInfo>k__BackingField;
		RaceParamDefine paramDefine2 = _paramDefine;
		raceInfo2.InitBorderTime(paramDefine2);
	}

	protected abstract void _InitRandomNumber();

	protected void _InitHorseManager()
	{
		IRaceHorseManager raceHorseManager = (_horseManager = _CreateRaceHorseManager());
		RaceInfo raceInfo = <RaceInfo>k__BackingField;
		raceHorseManager.Init(raceInfo);
	}

	protected abstract void InitHorseSkillEffect();

	public abstract void UpdateRenderSettings();

	public abstract void AddSkillEvent(float curTime, float curDistance, int horseIndex, int skillID, int detailIndex, int targetFlags, int continueTimeInt, int callerSkillId, ActivateType activateType, SkillAbilityValueStatus abilityValueStatus, SkillAbilityTimeStatus abilityTimeStatus);

	public abstract void UpdateSkillEvent(float curDistance, int horseIndex, int skillID, int detailIndex, int targetFlags, int continueTimeInt, int callerSkillId, ActivateType activateType, SkillAbilityValueStatus abilityValueStatus, SkillAbilityTimeStatus abilityTimeStatus);

	public abstract void FinishSkillEvent(float curDistance, int horseIndex, int skillID, int detailIndex, int targetFlags, int continueTimeInt, int callerSkillId, ActivateType activateType, SkillAbilityValueStatus abilityValueStatus, SkillAbilityTimeStatus abilityTimeStatus);

	public abstract void AddScoreEvent(int horseIndex, int rawScoreId, int addScore, float curTime, float curDistance);

	public abstract void AddChallengeMatchPointEvent(int horseIndex, int rawScoreId, int addScore, float curTime, float curDistance);

	public abstract void AddCompeteTopEvent(int horseIndex, float curTime, float curDistance);

	public abstract void UpdateCompeteTopEvent(int horseIndex, float curTime, float curDistance);

	public abstract void AddCompeteFightEvent(int horseIndex, float curTime, float curDistance);

	public abstract void UpdateCompeteFightEvent(int horseIndex, float curTime, float curDistance);

	public abstract void AddReleaseConservePowerEvent(int horseIndex, float curTime, float curDistance);

	public abstract void UpdateReleaseConservePowerEvent(int horseIndex, float curTime, float curDistance);

	public abstract void AddStaminaLimitBreakBuffEvent(int horseIndex, float curTime, float curDistance);

	public abstract void UpdateStaminaLimitBreakBuffEvent(int horseIndex, float curTime, float curDistance);

	public abstract void AddCompeteBeforeSpurtEvent(int horseIndex, float curTime, float curDistance);

	public abstract void UpdateCompeteBeforeSpurtEvent(int horseIndex, float curTime, float curDistance);

	public abstract void AddStaminaKeepEvent(int horseIndex, float curTime, float curDistance);

	public abstract void UpdateStaminaKeepEvent(int horseIndex, float curTime, float curDistance);

	public abstract void AddSecureLeadEvent(int horseIndex, float curTime, float curDistance);

	public abstract void UpdateSecureLeadEvent(int horseIndex, float curTime, float curDistance);

	public abstract void AddPerformanceEvent(int horseIndex, float curTime, float curDistance, int score, SimulateEventStatus eventStatus);

	public abstract void AddLastSpurtEvent(int horseIndex, float curTime, float curDistance);

	public abstract void AddTemptationEvent(int horseIndex, float curTime, float curDistance);

	public abstract void UpdateTemptationEvent(int horseIndex, float curTime, float curDistance);

	public abstract void AddBadStartEvent(int horseIndex, float curTime, float curDistance);

	public abstract void AddRunAtFullSpeedEvent(int horseIndex, float curTime, float curDistance);

	public abstract float GetDistance(int horseIndex, float time);

	public abstract void ForceSetDistance(float distance, bool isPlayer);

	[SpecialName]
	public float get_DistanceDiffMax()
	{
		return <DistanceDiffMax>k__BackingField;
	}

	[SpecialName]
	protected void set_DistanceDiffMax(float value)
	{
		<DistanceDiffMax>k__BackingField = value;
	}

	public List<CourseParam> GetCourseEventList()
	{
		CourseEventManager courseEventManager = _courseEventManager;
		return courseEventManager.GetCourseEventList();
	}

	public CourseParam[] GetCourseEventCorner()
	{
		CourseEventManager courseEventManager = _courseEventManager;
		return courseEventManager.GetCourseEventCorner();
	}

	public CourseParam[] GetCourseEventStraight()
	{
		CourseEventManager courseEventManager = _courseEventManager;
		return courseEventManager.GetCourseEventStraight();
	}

	[SpecialName]
	public bool get_IsEnableFirstMoveLane()
	{
		CourseEventManager courseEventManager = _courseEventManager;
		return courseEventManager.get_IsEnableFirstMoveLane();
	}

	[SpecialName]
	public float get_FirstMoveLanePointDistance()
	{
		CourseEventManager courseEventManager = _courseEventManager;
		return courseEventManager.get_FirstMoveLanePointDistance();
	}

	[SpecialName]
	public bool get_IsFirstMoveLaneIsIn()
	{
		CourseEventManager courseEventManager = _courseEventManager;
		return courseEventManager.get_IsFirstMoveLaneIsIn();
	}

	[SpecialName]
	public float get_FirstBgmStopDistance()
	{
		CourseEventManager courseEventManager = _courseEventManager;
		return courseEventManager.get_FirstBgmStopDistance();
	}

	[SpecialName]
	public float get_SecondBgmPlayDistance()
	{
		CourseEventManager courseEventManager = _courseEventManager;
		return courseEventManager.get_SecondBgmPlayDistance();
	}

	[SpecialName]
	public Dictionary<CrowdMode, float> get_RaceResidentCrowdDistanceDict()
	{
		CourseEventManager courseEventManager = _courseEventManager;
		return courseEventManager.get_RaceResidentCrowdDistanceDict();
	}

	[SpecialName]
	public bool get_IsExistLastStraightEvent()
	{
		CourseEventManager courseEventManager = _courseEventManager;
		return courseEventManager.get_IsExistLastStraightEvent();
	}

	public float GetFirstCornerDistance()
	{
		CourseEventManager courseEventManager = _courseEventManager;
		return courseEventManager._firstCornerDistance;
	}

	public int GetPlayerHorseIndex()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetPlayerHorseIndex();
	}

	public int GetFirstHorseIndex()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetFirstHorseIndex();
	}

	public int GetLastHorseIndex()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetLastHorseIndex();
	}

	public int GetHorseIndexByOrder(int order)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetHorseIndexByOrder(order);
	}

	public int GetHorseIndexByFinishOrder(int order)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetHorseIndexByFinishOrder(order);
	}

	public int GetHorseIndexByPopularity(int popularityOrder)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetHorseIndexByPopularity(popularityOrder);
	}

	public HorseData GetHorseData(int horseIndex)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetHorseData(horseIndex);
	}

	public HorseData GetPlayerHorseData()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetPlayerHorseData();
	}

	public IHorseRaceInfo[] GetHorseRaceInfos()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetHorseRaceInfos();
	}

	public IHorseRaceInfo GetHorseInfo(int horseArrayIndex)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetHorseInfo(horseArrayIndex);
	}

	public IHorseRaceInfo GetPlayerHorseInfo()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetPlayerHorseInfo();
	}

	public IHorseRaceInfo GetFirstHorseInfo()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetFirstHorseInfo();
	}

	public IHorseRaceInfo GetLastHorseInfo()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetLastHorseInfo();
	}

	public IHorseRaceInfo GetHorseInfoByOrder(int order)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetHorseInfoByOrder(order);
	}

	public IHorseRaceInfo GetHorseInfoByFinishOrder(int finishOrder)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetHorseInfoByFinishOrder(finishOrder);
	}

	public IHorseRaceInfo GetHorseByPopularity(int popularity)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetHorseByPopularity(popularity);
	}

	public IHorseRaceInfo[] GetTeamMemberHorseInfoArray(int teamId)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetTeamMemberHorseInfoArray(teamId);
	}

	public List<HorseTeamInfo> GetTeamInfoList()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetTeamInfoList();
	}

	public IHorseRaceInfo[] GetPlayerTeamMemberHorseInfoArray()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetPlayerTeamMemberHorseInfoArray();
	}

	public IHorseRaceInfo GetPlayerTeamTopFinishOrderHorse()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetPlayerTeamTopFinishOrderHorse();
	}

	public int GetHorseNumber()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetHorseNumber();
	}

	[SpecialName]
	public int get_LastOrder()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.get_LastOrder();
	}

	public int GetRunningStyleCount(RunningStyle style)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetRunningStyleCount(style);
	}

	public IHorseRaceInfo[] GetRunningStyleHorses(RunningStyle style)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetRunningStyleHorses(style);
	}

	public IHorseRaceInfo GetRunningStyleOrderHorse(RunningStyle runningStyle, int order)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetRunningStyleOrderHorse(runningStyle, order);
	}

	public IHorseRaceInfo GetRunningStyleTopOrderHorse(RunningStyle runningStyle)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetRunningStyleTopOrderHorse(runningStyle);
	}

	public IHorseRaceInfo GetRunningStyleLastOrderHorse(RunningStyle runningStyle)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetRunningStyleLastOrderHorse(runningStyle);
	}

	public RunningStyle GetMostForwardRunningStyle()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetMostForwardRunningStyle();
	}

	public IHorseRaceInfo[] GetMostForwardRunningStyleHorseArray()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetMostForwardRunningStyleHorseArray();
	}

	public List<IHorseRaceInfo> GetRunningStyleTemptationHorse(RunningStyle runningStyle)
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_0145: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_010b: Expected Obj, but got I
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		IRaceHorseManager horseManager = _horseManager;
		nint num = (nint)horseManager;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ X8_v3 (Il2CppClass<Gallop.IRaceHorseManager>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ X8_v3 (Il2CppClass<Gallop.IRaceHorseManager>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ X10_v7-8]");
			object obj4 = 0;
			if (obj4 == typeof(IRaceHorseAccessor))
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
		object obj5 = obj3;
		object obj6 = obj5 + 29;
		object obj7 = obj6 << 4;
		object obj8 = num + obj7;
		object obj9 = obj8 + 312;
		goto IL_012d;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_012d;
		IL_012d:
		object obj10 = obj9;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v161 @ X0_v3+8]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v109 @ X3_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public List<IHorseRaceInfo> GetTemptationHorseList()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetTemptationHorseList();
	}

	public Dictionary<IHorseRaceInfo, List<ISkillDetail>> GetPrevActivateSkillHorseDict()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetPrevActivateSkillHorseDict();
	}

	public List<IHorseRaceInfo> GetActivateHealSkillHorseHistoryList()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.GetActivateHealSkillHorseHistoryList();
	}

	public bool CheckOrderValid(int order)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.CheckOrderValid(order);
	}

	public bool CheckFinishOrderValid(int order)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.CheckFinishOrderValid(order);
	}

	public bool CheckPopularityValid(int order)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		return horseManager.CheckPopularityValid(order);
	}

	public HorseRelativePos CheckBehindHorseRelativePos(int horseIndex)
	{
		//IL_0075: Invalid comparison between Obj and F4
		//IL_0038: Invalid comparison between Obj and F4
		//IL_0340: Invalid comparison between F4 and I4
		//IL_010a: Invalid comparison between F4 and I4
		//IL_0119: Invalid comparison between F4 and I4
		//IL_012c: Expected Obj, but got F4
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected Obj, but got Unknown
		//IL_016e: Expected Obj, but got I4
		//IL_01b9: Invalid comparison between F4 and I4
		//IL_01c8: Invalid comparison between F4 and I4
		//IL_01db: Expected Obj, but got F4
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected Obj, but got Unknown
		//IL_021d: Expected Obj, but got I4
		IHorseRaceInfo horseInfo = GetHorseInfo(horseIndex);
		int curOrder = horseInfo.get_CurOrder();
		int lastOrder = get_LastOrder();
		if (curOrder != lastOrder)
		{
			int curOrder2 = horseInfo.get_CurOrder();
			int order = curOrder2 + 1;
			IHorseRaceInfo horseInfoByOrder = GetHorseInfoByOrder(order);
			float distance = horseInfo.GetDistance();
			float distance2 = horseInfoByOrder.GetDistance();
			object obj2 = default;
			object obj = obj2 - obj2;
			if (horseInfo.get_CurOrder() == 0)
			{
				RaceParamDefine paramDefine = _paramDefine;
				float behindPosCheckDistanceThresholdTop = paramDefine.BehindPosCheckDistanceThresholdTop;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)behindPosCheckDistanceThresholdTop))
				{
					float hp = horseInfo.GetHp();
					if (behindPosCheckDistanceThresholdTop > 0f)
					{
						goto IL_01a1;
					}
				}
			}
			RaceParamDefine paramDefine2 = _paramDefine;
			float behindPosCheckDistanceThreshold = paramDefine2.BehindPosCheckDistanceThreshold;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)behindPosCheckDistanceThreshold))
			{
				float laneDistance = horseInfo.GetLaneDistance();
				float laneDistance2 = horseInfoByOrder.GetLaneDistance();
				float behindPosCheckLaneDistanceThresholdCached = _behindPosCheckLaneDistanceThresholdCached;
				float num = System.Math.Abs(behindPosCheckDistanceThreshold);
				if (num > behindPosCheckLaneDistanceThresholdCached)
				{
					RaceInfo raceInfo = <RaceInfo>k__BackingField;
					float num2 = behindPosCheckDistanceThreshold - behindPosCheckDistanceThreshold;
					Rotation rotation = raceInfo.get_Rotation();
					if (rotation != Rotation.Left)
					{
						RaceInfo raceInfo2 = <RaceInfo>k__BackingField;
						Rotation rotation2 = raceInfo2.get_Rotation();
						if (rotation2 != Rotation.StraightLeft)
						{
							bool flag = num2 < 0f;
							bool flag2 = num2 == 0f;
							object obj3 = num2 ^ num2;
							object obj4 = num2 & obj3;
							bool flag3 = (nint)obj4 < 0;
							bool flag4 = flag == flag3;
							bool flag5 = !flag2;
							object obj5 = flag4 & flag5;
							object obj6 = ~obj5;
							if (obj6 == null)
							{
								return HorseRelativePos.Right;
							}
							return HorseRelativePos.Left;
						}
					}
					bool flag6 = num2 < 0f;
					bool flag7 = num2 == 0f;
					object obj7 = num2 ^ num2;
					object obj8 = num2 & obj7;
					bool flag8 = (nint)obj8 < 0;
					bool flag9 = flag6 == flag8;
					bool flag10 = !flag9;
					object obj9 = flag10 | flag7;
					object obj10 = ~obj9;
					if (obj10 == null)
					{
						return HorseRelativePos.Right;
					}
					return HorseRelativePos.Left;
				}
			}
		}
		goto IL_01a1;
		IL_01a1:
		return default;
	}

	public float GetFirstHorseDistance()
	{
		IRaceHorseAccessor horseManager = _horseManager;
		IHorseRaceInfo firstHorseInfo = horseManager.GetFirstHorseInfo();
		return firstHorseInfo.GetDistance();
	}

	public float GetHorseDistanceByIndex(int index)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		IHorseRaceInfo horseInfo = horseManager.GetHorseInfo(index);
		return horseInfo.GetDistance();
	}

	public float GetHorseLaneByIndex(int index)
	{
		IRaceHorseAccessor horseManager = _horseManager;
		IHorseRaceInfo horseInfo = horseManager.GetHorseInfo(index);
		return horseInfo.GetLaneDistance();
	}

	public Transform GetHorseTransform(int index)
	{
		return <RaceView>k__BackingField?.GetModelTransform(index);
	}

	public Transform GetHorsePositionNodeTransform(int index)
	{
		return <RaceView>k__BackingField?.GetModelPositionNodeTransform(index);
	}

	[SpecialName]
	protected void set_IsSkippingToLast(bool value)
	{
		<IsSkippingToLast>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsSkippingToLast()
	{
		return <IsSkippingToLast>k__BackingField;
	}

	public abstract bool IsSkipEnableDistance();

	public List<CourseStraight> GetStraightList()
	{
		return _straightList;
	}

	public List<CourseStraight> GetStraightListByType(StraightFrontType type)
	{
		Dictionary<StraightFrontType, List<CourseStraight>> straightDic = _straightDic;
		bool flag = straightDic.TryGetValue(type, out var value);
		return value;
	}

	public List<CourseCorner> GetCornerList()
	{
		return _cornerList;
	}

	public List<CourseSlope> GetSlopeList()
	{
		return _slopeList;
	}

	private CourseCorner GetCorner(int cornerNo, float distance)
	{
		//IL_008e: Expected I4, but got I8
		<>c__DisplayClass267_0 obj = new <>c__DisplayClass267_0();
		obj.cornerNo = cornerNo;
		obj.distance = distance;
		List<CourseCorner> cornerList = _cornerList;
		if (cornerList != null)
		{
			nint num = 0;
			nint num2 = 0;
			Predicate<CourseCorner> match = obj.<GetCorner>b__0;
			int num3 = cornerList.FindIndex(match);
			if ((int)(num3 & 0x80000000L) == 0)
			{
				List<CourseCorner> cornerList2 = _cornerList;
				nint num4 = 0;
				return cornerList2.get_Item(num3);
			}
		}
		return null;
	}

	public static float GetLastFinishTimeRaw(HorseData[] allHorseArray)
	{
		//IL_011d: Expected F4, but got I4
		//IL_012f: Expected F4, but got I8
		//IL_0099: Invalid comparison between F4 and I8
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected I8, but got Unknown
		//IL_00de: Expected Obj, but got I4
		//IL_014a: Expected I8, but got F4
		//IL_00fd: Expected F4, but got I8
		float num5;
		if (allHorseArray != null)
		{
			int num = allHorseArray.Length;
			if (num >= 1)
			{
				long num2 = 4286578687L;
				int num3 = 0;
				bool flag5;
				do
				{
					HorseData horseData = allHorseArray[num3];
					float finishTimeRaw = horseData.FinishTimeRaw;
					num3++;
					bool flag = finishTimeRaw < (float)num2;
					bool flag2 = !flag;
					long num4 = (long)(finishTimeRaw - num2);
					bool flag3 = num4 == 0;
					bool flag4 = !flag2;
					object obj = flag4 | flag3;
					object obj2 = ~obj;
					num5 = ((obj2 != null) ? finishTimeRaw : ((float)num2));
					flag5 = num3 < num;
					num2 = (long)num5;
				}
				while (flag5);
			}
			else
			{
				num5 = 4.2865787E+09f;
			}
		}
		else
		{
			num5 = 0f;
		}
		return num5;
	}

	public abstract void OnClickSkipButton();

	public abstract bool IsPauseEnable();

	public abstract bool IsPaused();

	public abstract void PauseRace();

	public abstract void ResumeRace();

	public void SendRaceResult(System.Action onEndSend)
	{
		IRaceResultReporter resultReporter = _resultReporter;
		resultReporter.SendRaceResult(onEndSend);
	}

	public bool IsEndSendRaceResult()
	{
		IRaceResultReporter resultReporter = _resultReporter;
		return resultReporter.get_IsSendEnd();
	}

	public abstract void PlaySkillCutIn(IHorseRaceInfo horseInfo, int skillId, int skillLevel, bool isDebuff, SkillCategory skillCategory, CutInCategory cutInCategory);

	public abstract void SetDeltaTimeScale(float scale);

	public abstract void SetCutInDeltaTimeScale(float scale);

	public abstract void ReleaseSkillCutIn();

	[SpecialName]
	public FastForwardMode get_FastForward()
	{
		return <FastForward>k__BackingField;
	}

	[SpecialName]
	private void set_FastForward(FastForwardMode value)
	{
		<FastForward>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsFastForward()
	{
		FastForwardMode fastForwardMode = <FastForward>k__BackingField;
		bool flag = fastForwardMode == FastForwardMode.Null;
		return !flag;
	}

	public static float GetFastForwardTimeScale(FastForwardMode mode)
	{
		//IL_00c3: Expected Obj, but got I8
		//IL_0013: Expected I, but got Obj
		//IL_005e: Expected Obj, but got I
		object obj = (long)mode & 0x80000000L;
		bool flag = obj == null;
		bool flag2 = !flag;
		double num = 1.0;
		if (!flag2)
		{
			nint num2 = (nint)typeof(RaceManagerStatic);
			float[] fASTFORWARD_TIMESCALE = RaceManagerStatic.FASTFORWARD_TIMESCALE;
			int num3 = fASTFORWARD_TIMESCALE.Length;
			bool flag3 = num3 <= (int)mode;
			num = 1.0;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ X0_v4 (Il2CppClass<RaceManagerStatic>)+E0]");
				object obj2 = 0;
				if (obj2 == null)
				{
					fASTFORWARD_TIMESCALE = RaceManagerStatic.FASTFORWARD_TIMESCALE;
				}
				num = fASTFORWARD_TIMESCALE[(int)mode];
			}
		}
		return (float)num;
	}

	private static float GetFastForwardAisac(FastForwardMode mode)
	{
		//IL_00bf: Expected Obj, but got I8
		//IL_00e2: Expected F4, but got I4
		//IL_0013: Expected I, but got Obj
		//IL_003c: Expected F4, but got I4
		//IL_005a: Expected Obj, but got I
		object obj = (long)mode & 0x80000000L;
		bool flag = obj == null;
		bool flag2 = !flag;
		float result = 0f;
		if (!flag2)
		{
			nint num = (nint)typeof(RaceManagerStatic);
			float[] fASTFORWARD_AISAC = RaceManagerStatic.FASTFORWARD_AISAC;
			int num2 = fASTFORWARD_AISAC.Length;
			bool flag3 = num2 <= (int)mode;
			result = 0f;
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ X0_v4 (Il2CppClass<RaceManagerStatic>)+E0]");
				object obj2 = 0;
				if (obj2 == null)
				{
					fASTFORWARD_AISAC = RaceManagerStatic.FASTFORWARD_AISAC;
				}
				result = fASTFORWARD_AISAC[(int)mode];
			}
		}
		return result;
	}

	public float GetCurFastForwardTimeScale()
	{
		FastForwardMode mode = <FastForward>k__BackingField;
		return GetFastForwardTimeScale(mode);
	}

	public void SetFastForward(FastForwardMode mode)
	{
		FastForwardMode fastForwardMode = <FastForward>k__BackingField;
		if (fastForwardMode != mode)
		{
			<FastForward>k__BackingField = mode;
			float fastForwardTimeScale = GetFastForwardTimeScale(mode);
			SetDeltaTimeScale(fastForwardTimeScale);
			SetCutInDeltaTimeScale(fastForwardTimeScale);
			RaceMainViewController raceMainViewController = <RaceMainView>k__BackingField;
			raceMainViewController.SetSSRSkillActivateFlashSpeed(fastForwardTimeScale);
			RaceMainViewController raceMainViewController2 = <RaceMainView>k__BackingField;
			raceMainViewController2.SetSSRSkillNameFlashSpeed(fastForwardTimeScale);
			IJikkyoAccessor jikkyoAccessor = <JikkyoAccessor>k__BackingField;
			jikkyoAccessor.ClearVoice();
			float fastForwardAisac = GetFastForwardAisac(fastForwardMode);
			float fastForwardAisac2 = GetFastForwardAisac(mode);
			AudioManager.SetAisacSpeedControl(fastForwardAisac, fastForwardAisac2);
		}
	}

	public abstract void ShowMessageUISkill(IHorseRaceInfo horseRaceInfo, int skillId, bool isEnemy, bool isTrialCharacter);

	public abstract void ShowMessageUITemptation(IHorseRaceInfo horseRaceInfo);

	public abstract void ShowMessageUIBadStart(IHorseRaceInfo horseRaceInfo);

	public abstract void ShowMessageUICompeteFight(IHorseRaceInfo horseRaceInfo);

	public abstract void ShowMessageUICompeteTop(IHorseRaceInfo horseRaceInfo);

	public abstract void ShowMessageUIReleaseConservePower(IHorseRaceInfo horseRaceInfo);

	public abstract void PlayReleaseConservePowerFlash(int horseIndex);

	public abstract void ShowMessageUICompeteBeforeSpurt(IHorseRaceInfo horseRaceInfo);

	public abstract void ShowMessageUIStaminaLimitBreakBuff(IHorseRaceInfo horseRaceInfo);

	public abstract void ShowMessageUIStaminaKeep(IHorseRaceInfo horseRaceInfo);

	public abstract void ShowMessageUISecureLead(IHorseRaceInfo horseRaceInfo);

	public abstract void ShowMessageUIPerformance(IHorseRaceInfo horseRaceInfo, int performanceCount, SimulateEventStatus eventStatus);

	public abstract void ShowMessageUIRunAtFullSpeed(IHorseRaceInfo horseRaceInfo);

	public void ClearFastForward()
	{
		SetFastForward(FastForwardMode.Null);
	}

	protected void _CacheStraights()
	{
		CourseEventManager courseEventManager = _courseEventManager;
		CourseParam[] courseEventStraight = courseEventManager.GetCourseEventStraight();
		CourseEventManager courseEventManager2 = _courseEventManager;
		bool isExistLastStraightEvent = courseEventManager2.get_IsExistLastStraightEvent();
		List<> straightList = StandaloneSimulator.RaceUtil.CalcStraightList(courseEventStraight, isExistLastStraightEvent);
		_straightList = (List<CourseStraight>)(object)straightList;
		RaceInfo raceInfo = <RaceInfo>k__BackingField;
		List<CourseStraight> straightList2 = _straightList;
		raceInfo.<StraightList>k__BackingField = straightList2;
		Dictionary<StraightFrontType, List<CourseStraight>> dictionary = new Dictionary<StraightFrontType, List<CourseStraight>>(2);
		IEnumerable<CourseStraight> straightList3 = (IEnumerable<CourseStraight>)_straightList;
		Func<, > func = <>c.static_18;
		if (func == null)
		{
			object obj = <>c.<>9;
			func = (Func<, >)(object)(<>c.static_18 = ((<>c)obj).<_CacheStraights>b__304_0);
		}
		IEnumerable<CourseStraight> source = Enumerable.Where(straightList3, func);
		List<CourseStraight> value = Enumerable.ToList(source);
		dictionary.Add(StraightFrontType.Front, value);
		IEnumerable<CourseStraight> straightList4 = (IEnumerable<CourseStraight>)_straightList;
		Func<, > func2 = <>c.static_20;
		if (func2 == null)
		{
			object obj2 = <>c.<>9;
			func2 = (Func<, >)(object)(<>c.static_20 = ((<>c)obj2).<_CacheStraights>b__304_1);
		}
		IEnumerable<CourseStraight> source2 = Enumerable.Where(straightList4, func2);
		List<CourseStraight> value2 = Enumerable.ToList(source2);
		dictionary.Add(StraightFrontType.AcrossFront, value2);
		IEnumerable<CourseStraight> straightList5 = (IEnumerable<CourseStraight>)_straightList;
		Func<, > func3 = <>c.static_28;
		if (func3 == null)
		{
			object obj3 = <>c.<>9;
			func3 = (Func<, >)(object)(<>c.static_28 = ((<>c)obj3).<_CacheStraights>b__304_2);
		}
		IEnumerable<CourseStraight> source3 = Enumerable.Where(straightList5, func3);
		List<CourseStraight> value3 = Enumerable.ToList(source3);
		dictionary.Add(StraightFrontType.FalseStraight, value3);
		_straightDic = dictionary;
	}

	protected void _CacheCorners()
	{
		CourseEventManager courseEventManager = _courseEventManager;
		CourseParam[] courseEventCorner = courseEventManager.GetCourseEventCorner();
		RaceInfo raceInfo = <RaceInfo>k__BackingField;
		int courseDistanceWithRunUp = raceInfo.GetCourseDistanceWithRunUp();
		List<> cornerList = StandaloneSimulator.RaceUtil.CalcCornerList(courseEventCorner, courseDistanceWithRunUp);
		_cornerList = (List<CourseCorner>)(object)cornerList;
		RaceInfo raceInfo2 = <RaceInfo>k__BackingField;
		List<CourseCorner> cornerList2 = _cornerList;
		raceInfo2.<CornerList>k__BackingField = cornerList2;
	}

	protected void _CacheSlopes()
	{
		CourseEventManager courseEventManager = _courseEventManager;
		CourseParam[] courseEventSlope = courseEventManager.GetCourseEventSlope();
		List<> slopeList = StandaloneSimulator.RaceUtil.CalcSlopeList(courseEventSlope);
		_slopeList = (List<CourseSlope>)(object)slopeList;
		RaceInfo raceInfo = <RaceInfo>k__BackingField;
		List<CourseSlope> slopeList2 = _slopeList;
		raceInfo.<SlopeList>k__BackingField = slopeList2;
	}

	public virtual void UpdateCameraEventAll(bool forceUpdate)
	{
	}

	public virtual void LateUpdateCameraEventAll(bool forceUpdate)
	{
	}

	public virtual CharacterParameter[] GetEventCharacterParameterArray()
	{
		return null;
	}

	public virtual float GetFirstOrPlayerHorseDistance()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	public virtual float GetFinishOrderFirstHorseDistance()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	public virtual void CameraEventFirstUpdate()
	{
	}

	public virtual void SetupGateIn()
	{
	}

	public virtual void StartObliqueness(float delay, float durationTime, bool isRightMove)
	{
	}

	public virtual void ReleaseRaceResultScene(bool isDestroyRaceCamera)
	{
	}

	public virtual void PauseOverRunCutIn()
	{
	}

	public virtual void ResumeOverRunCutIn()
	{
	}

	public virtual void PauseRaceResult()
	{
	}

	protected RaceManager()
	{
		((MonoSingleton<RaceManager>)(object)this)..ctor();
	}
}

