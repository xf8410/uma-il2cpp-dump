public abstract class HorseRaceInfo : IHorseRaceInfo, IRaceParameter
{
	public const int Rank1stNo = 0;

	public const int STATUS_MIN = 1;

	public const int STATUS_MAX = 2000;

	private const float VISIBLE_DISTANCE_MIN = 0f;

	private const float OVERRUN_LANE_MOVE_SPEED_PER_SEC = 1f;

	private const float OVERRUN_LANE_MOVE_SPEED_PER_SEC_FOR_DYNAMIC_CAMERA = 0f;

	protected readonly HorseData _horseData;

	private HorsePhase _phase;

	private bool _episodeRaceMode;

	private GroundType <GroundType>k__BackingField;

	protected float _hp;

	protected float _maxHp = -1f;

	protected float _minSpeed;

	private readonly float _raceDefaultMinSpeed;

	protected float _maxSpeedInRace;

	private bool <IsParamInitialized>k__BackingField;

	protected bool _isGroundModifierParamInitialized;

	protected GroundModifierParam _groundModifierParam;

	private float _baseVisibleDistance;

	private float _baseSpeedCoef;

	private bool _isCourseSetStatusInitialized;

	private float _baseSpeedAdjusted;

	private float _baseStaminaAdjusted;

	private float _basePowAdjusted;

	private float _baseGutsAdjusted;

	private float _baseWizAdjusted;

	private bool _isBaseStatusAdjusted;

	protected float _lastSpeed;

	protected float _laneMoveSpeed;

	private float <MoveLaneContinueTime>k__BackingField;

	private LaneDirection <MoveLaneContinueDirection>k__BackingField;

	protected bool _finalCorner;

	private Vector3 _laneOriginPosition;

	private Vector3 _lanePosition;

	private float <PrevLaneDistance>k__BackingField;

	protected float _laneDistance;

	protected float _distance;

	private Vector3 _position;

	private Quaternion _rotationOnLane;

	private Quaternion _rotationFacingFront;

	private SlopeType <SlopeType>k__BackingField;

	private float <SlopeAngle>k__BackingField;

	private float <SlopePer>k__BackingField;

	private float <SlopeEndDistance>k__BackingField;

	protected IHorseRaceAI _horseRaceAI;

	private HorseAccelCalculatorOverRun _accelCalc;

	private float <DelayTime>k__BackingField;

	private float <DelayTimeSaved>k__BackingField;

	private float <ProperDistanceCoefSpeed>k__BackingField;

	private float <ProperDistanceCoefPow>k__BackingField;

	private float <ProperRunningStyleCoef>k__BackingField;

	private float <ProperGroundTypeCoef>k__BackingField;

	private bool <IsOverRun>k__BackingField;

	private float <OverRunTime>k__BackingField;

	private bool <IsOverrideFacial>k__BackingField;

	private FacialDrivenKeyID <OverrideFacial>k__BackingField;

	private bool <IsForceStartSetMotion>k__BackingField;

	private int <PrevOrder>k__BackingField;

	private int <CurOrder>k__BackingField;

	private int <LastSpurtOrder>k__BackingField;

	private int <LastStraightOrder>k__BackingField;

	private int <FinalCornerEndOrder>k__BackingField;

	private float <LastOrderTime>k__BackingField;

	protected IHorseOrderChangeCounter _orderChangeCounterUp;

	protected IHorseOrderChangeCounter _orderChangeCounterDown;

	private bool _isFinished;

	protected SkillManager _skillManager;

	private bool <IsSkillInitialized>k__BackingField;

	protected readonly SkillModifierReceiver SkillModifierReceiver;

	private Dictionary<HorsePhase, int> _activateSkillCountByPhase;

	private int[] _activateSkillCountByRarity;

	private float[] <DirtEnergy>k__BackingField;

	protected float _moveDistance;

	private bool <IsHpEmptyOnRace>k__BackingField;

	private RaceParamDefine <ParamDefine>k__BackingField;

	private bool <IsEmptyInMove>k__BackingField;

	private bool <IsGoodStart>k__BackingField;

	private bool <IsBadStart>k__BackingField;

	private bool <IsCompleteFirstUpdate>k__BackingField;

	protected float _lastSelfSpeed;

	private Dictionary<HorsePhase, float> <BlockSideMaxContinueTimeByPhase>k__BackingField;

	private int <PositionKeepCount>k__BackingField;

	private float _lastLaneMoveSpeed;

	private int <GutsOrder>k__BackingField;

	private int <WizOrder>k__BackingField;

	private bool <IsStartDash>k__BackingField;

	private float <LaneDistanceMin>k__BackingField;

	private float <LaneDistanceMax>k__BackingField;

	private int <CurCorner>k__BackingField;

	private float <CornerEndDistance>k__BackingField;

	private bool <IsCornerEventPassed>k__BackingField;

	private StraightFrontType <CurStraightFrontType>k__BackingField;

	private int <CurStraightTypeNumber>k__BackingField;

	private bool <IsLastStraightCourseEvent>k__BackingField;

	private bool <IsStraight>k__BackingField;

	private bool <IsClog>k__BackingField;

	private bool <IsCompeteFight>k__BackingField;

	private int <CompeteFightCount>k__BackingField;

	private int <CompeteFightGroup>k__BackingField;

	private readonly List<AroundHorse> <CompeteFightNearList>k__BackingField;

	private bool <IsCompeteTop>k__BackingField;

	private int <CompeteTopCount>k__BackingField;

	private float <CompeteTopRemainTime>k__BackingField;

	private int <CompeteTopGroup>k__BackingField;

	[SpecialName]
	protected static float get_RaceBaseSpeed()
	{
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		return raceInfo._baseSpeed;
	}

	[SpecialName]
	public bool get_EpisodeRaceMode()
	{
		return _episodeRaceMode;
	}

	[SpecialName]
	public void set_EpisodeRaceMode(bool value)
	{
		_episodeRaceMode = value;
	}

	[SpecialName]
	public GroundType get_GroundType()
	{
		return <GroundType>k__BackingField;
	}

	[SpecialName]
	public void set_GroundType(GroundType value)
	{
		<GroundType>k__BackingField = value;
	}

	[SpecialName]
	public HorseData get_HorseData()
	{
		return _horseData;
	}

	[SpecialName]
	public int get_HorseIndex()
	{
		HorseData horseData = _horseData;
		return horseData.horseIndex;
	}

	[SpecialName]
	public string get_CharaName()
	{
		HorseData horseData = _horseData;
		return horseData.<charaName>k__BackingField;
	}

	[SpecialName]
	public int get_CardId()
	{
		HorseData horseData = _horseData;
		return horseData.get_CardId();
	}

	[SpecialName]
	public int get_CharaId()
	{
		HorseData horseData = _horseData;
		return horseData.charaId;
	}

	[SpecialName]
	public long get_ViewerId()
	{
		HorseData horseData = _horseData;
		return horseData.get_ViewerId();
	}

	[SpecialName]
	public int get_SingleModeCharaId()
	{
		HorseData horseData = _horseData;
		return horseData.get_SingleModeCharaId();
	}

	[SpecialName]
	public RaceNpcType get_NpcType()
	{
		HorseData horseData = _horseData;
		return horseData.get_NpcType();
	}

	[SpecialName]
	public int get_FinalGrade()
	{
		HorseData horseData = _horseData;
		return horseData.get_FinalGrade();
	}

	[SpecialName]
	public bool get_IsMob()
	{
		HorseData horseData = _horseData;
		return horseData.get_IsMob();
	}

	[SpecialName]
	public int get_MobId()
	{
		HorseData horseData = _horseData;
		return horseData.<MobId>k__BackingField;
	}

	[SpecialName]
	public int get_Popularity()
	{
		HorseData horseData = _horseData;
		return horseData.<Popularity>k__BackingField;
	}

	[SpecialName]
	public int get_PopularityRankLeft()
	{
		HorseData horseData = _horseData;
		return horseData.<PopularityRankLeft>k__BackingField;
	}

	[SpecialName]
	public int get_PopularityRankCenter()
	{
		HorseData horseData = _horseData;
		return horseData.<PopularityRankCenter>k__BackingField;
	}

	[SpecialName]
	public int get_PopularityRankRight()
	{
		HorseData horseData = _horseData;
		return horseData.<PopularityRankRight>k__BackingField;
	}

	[SpecialName]
	public float get_MinSpeed()
	{
		return _minSpeed;
	}

	[SpecialName]
	public float get_MaxSpeedInRace()
	{
		return _maxSpeedInRace;
	}

	[SpecialName]
	public bool get_IsParamInitialized()
	{
		return <IsParamInitialized>k__BackingField;
	}

	[SpecialName]
	private void set_IsParamInitialized(bool value)
	{
		<IsParamInitialized>k__BackingField = value;
	}

	[SpecialName]
	public float get_MoveLaneContinueTime()
	{
		return <MoveLaneContinueTime>k__BackingField;
	}

	[SpecialName]
	private void set_MoveLaneContinueTime(float value)
	{
		<MoveLaneContinueTime>k__BackingField = value;
	}

	[SpecialName]
	public LaneDirection get_MoveLaneContinueDirection()
	{
		return <MoveLaneContinueDirection>k__BackingField;
	}

	[SpecialName]
	private void set_MoveLaneContinueDirection(LaneDirection value)
	{
		<MoveLaneContinueDirection>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsFinalCorner()
	{
		return _finalCorner;
	}

	[SpecialName]
	public void set_IsFinalCorner(bool value)
	{
		_finalCorner = value;
	}

	[SpecialName]
	protected float get_StartDashSpeedThreshold()
	{
		return _raceDefaultMinSpeed;
	}

	[SpecialName]
	public float get_PrevLaneDistance()
	{
		return <PrevLaneDistance>k__BackingField;
	}

	[SpecialName]
	private void set_PrevLaneDistance(float value)
	{
		<PrevLaneDistance>k__BackingField = value;
	}

	[SpecialName]
	public SlopeType get_SlopeType()
	{
		return <SlopeType>k__BackingField;
	}

	[SpecialName]
	public void set_SlopeType(SlopeType value)
	{
		<SlopeType>k__BackingField = value;
	}

	[SpecialName]
	public float get_SlopeAngle()
	{
		return <SlopeAngle>k__BackingField;
	}

	[SpecialName]
	protected void set_SlopeAngle(float value)
	{
		<SlopeAngle>k__BackingField = value;
	}

	[SpecialName]
	public float get_SlopePer()
	{
		return <SlopePer>k__BackingField;
	}

	[SpecialName]
	public void set_SlopePer(float value)
	{
		<SlopePer>k__BackingField = value;
	}

	[SpecialName]
	public float get_SlopeEndDistance()
	{
		return <SlopeEndDistance>k__BackingField;
	}

	[SpecialName]
	public void set_SlopeEndDistance(float value)
	{
		<SlopeEndDistance>k__BackingField = value;
	}

	[SpecialName]
	public float get_DelayTime()
	{
		return <DelayTime>k__BackingField;
	}

	[SpecialName]
	protected void set_DelayTime(float value)
	{
		<DelayTime>k__BackingField = value;
	}

	[SpecialName]
	public float get_DelayTimeSaved()
	{
		return <DelayTimeSaved>k__BackingField;
	}

	[SpecialName]
	protected void set_DelayTimeSaved(float value)
	{
		<DelayTimeSaved>k__BackingField = value;
	}

	[SpecialName]
	public float get_ProperDistanceCoefSpeed()
	{
		return <ProperDistanceCoefSpeed>k__BackingField;
	}

	[SpecialName]
	private void set_ProperDistanceCoefSpeed(float value)
	{
		<ProperDistanceCoefSpeed>k__BackingField = value;
	}

	[SpecialName]
	public float get_ProperDistanceCoefPow()
	{
		return <ProperDistanceCoefPow>k__BackingField;
	}

	[SpecialName]
	private void set_ProperDistanceCoefPow(float value)
	{
		<ProperDistanceCoefPow>k__BackingField = value;
	}

	[SpecialName]
	public float get_ProperRunningStyleCoef()
	{
		return <ProperRunningStyleCoef>k__BackingField;
	}

	[SpecialName]
	private void set_ProperRunningStyleCoef(float value)
	{
		<ProperRunningStyleCoef>k__BackingField = value;
	}

	[SpecialName]
	public float get_ProperGroundTypeCoef()
	{
		return <ProperGroundTypeCoef>k__BackingField;
	}

	[SpecialName]
	private void set_ProperGroundTypeCoef(float value)
	{
		<ProperGroundTypeCoef>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsOverRun()
	{
		return <IsOverRun>k__BackingField;
	}

	[SpecialName]
	private void set_IsOverRun(bool value)
	{
		<IsOverRun>k__BackingField = value;
	}

	[SpecialName]
	public float get_OverRunTime()
	{
		return <OverRunTime>k__BackingField;
	}

	[SpecialName]
	protected void set_OverRunTime(float value)
	{
		<OverRunTime>k__BackingField = value;
	}

	[SpecialName]
	public abstract float get_RunMotionRate();

	[SpecialName]
	public abstract RaceMotionId get_RaceMotion();

	[SpecialName]
	public bool get_IsOverrideFacial()
	{
		return <IsOverrideFacial>k__BackingField;
	}

	[SpecialName]
	protected void set_IsOverrideFacial(bool value)
	{
		<IsOverrideFacial>k__BackingField = value;
	}

	[SpecialName]
	public FacialDrivenKeyID get_OverrideFacial()
	{
		return <OverrideFacial>k__BackingField;
	}

	[SpecialName]
	public void set_OverrideFacial(FacialDrivenKeyID value)
	{
		<OverrideFacial>k__BackingField = value;
	}

	[SpecialName]
	public abstract float get_RunMotionSpeed();

	[SpecialName]
	public bool get_IsForceStartSetMotion()
	{
		return <IsForceStartSetMotion>k__BackingField;
	}

	[SpecialName]
	public void set_IsForceStartSetMotion(bool value)
	{
		<IsForceStartSetMotion>k__BackingField = value;
	}

	[SpecialName]
	public int get_PrevOrder()
	{
		return <PrevOrder>k__BackingField;
	}

	[SpecialName]
	public void set_PrevOrder(int value)
	{
		<PrevOrder>k__BackingField = value;
	}

	[SpecialName]
	public int get_CurOrder()
	{
		return <CurOrder>k__BackingField;
	}

	[SpecialName]
	public void set_CurOrder(int value)
	{
		<CurOrder>k__BackingField = value;
	}

	[SpecialName]
	public int get_LastSpurtOrder()
	{
		return <LastSpurtOrder>k__BackingField;
	}

	[SpecialName]
	public void set_LastSpurtOrder(int value)
	{
		<LastSpurtOrder>k__BackingField = value;
	}

	[SpecialName]
	public int get_LastStraightOrder()
	{
		return <LastStraightOrder>k__BackingField;
	}

	[SpecialName]
	public void set_LastStraightOrder(int value)
	{
		<LastStraightOrder>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsLastStraightOrderInitialized()
	{
		int num = <LastStraightOrder>k__BackingField;
		int num2 = num + 1;
		bool flag = num2 == 0;
		return !flag;
	}

	[SpecialName]
	public int get_FinalCornerEndOrder()
	{
		return <FinalCornerEndOrder>k__BackingField;
	}

	[SpecialName]
	protected void set_FinalCornerEndOrder(int value)
	{
		<FinalCornerEndOrder>k__BackingField = value;
	}

	[SpecialName]
	public float get_LastOrderTime()
	{
		return <LastOrderTime>k__BackingField;
	}

	[SpecialName]
	public void set_LastOrderTime(float value)
	{
		<LastOrderTime>k__BackingField = value;
	}

	[SpecialName]
	public int get_CurOrderUpCountDistance1()
	{
		IHorseOrderChangeCounter orderChangeCounterUp = _orderChangeCounterUp;
		return orderChangeCounterUp.get_ChangeCountDistance1();
	}

	[SpecialName]
	public int get_CurOrderDownCountDistance1()
	{
		IHorseOrderChangeCounter orderChangeCounterDown = _orderChangeCounterDown;
		return orderChangeCounterDown.get_ChangeCountDistance1();
	}

	[SpecialName]
	public SkillManager get_SkillManager()
	{
		return _skillManager;
	}

	[SpecialName]
	public bool get_IsSkillInitialized()
	{
		return <IsSkillInitialized>k__BackingField;
	}

	[SpecialName]
	private void set_IsSkillInitialized(bool value)
	{
		<IsSkillInitialized>k__BackingField = value;
	}

	[SpecialName]
	public float[] get_DirtEnergy()
	{
		return <DirtEnergy>k__BackingField;
	}

	[SpecialName]
	private void set_DirtEnergy(float[] value)
	{
		<DirtEnergy>k__BackingField = value;
	}

	[SpecialName]
	public float get_MoveDistance()
	{
		return _moveDistance;
	}

	public float GetHp()
	{
		return _hp;
	}

	public float GetMaxHp()
	{
		return _maxHp;
	}

	public void SetHp(float hp)
	{
		//IL_005f: Invalid comparison between F4 and I4
		//IL_0093: Expected F4, but got I4
		//IL_0043: Expected I4, but got F4
		float num = _maxHp;
		if (!(num < hp))
		{
			num = hp;
		}
		int num2 = ((!(hp < 0f)) ? ((int)num) : 0);
		_hp = num2;
	}

	public void AddHp(float addHp)
	{
		//IL_0080: Invalid comparison between F4 and I4
		//IL_00b4: Expected F4, but got I4
		//IL_0064: Expected I4, but got F4
		float hp = _hp;
		float maxHp = _maxHp;
		float num = hp + addHp;
		float num2 = ((!(maxHp < num)) ? num : maxHp);
		int num3 = ((!(num < 0f)) ? ((int)num2) : 0);
		_hp = num3;
	}

	public float GetHpPer()
	{
		float hp = _hp;
		float maxHp = _maxHp;
		return hp / maxHp;
	}

	[SpecialName]
	public bool get_IsHpEmptyOnRace()
	{
		return <IsHpEmptyOnRace>k__BackingField;
	}

	[SpecialName]
	protected void set_IsHpEmptyOnRace(bool value)
	{
		<IsHpEmptyOnRace>k__BackingField = value;
	}

	[SpecialName]
	public RaceParamDefine get_ParamDefine()
	{
		return <ParamDefine>k__BackingField;
	}

	[SpecialName]
	private void set_ParamDefine(RaceParamDefine value)
	{
		<ParamDefine>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsEmptyInMove()
	{
		return <IsEmptyInMove>k__BackingField;
	}

	[SpecialName]
	private void set_IsEmptyInMove(bool value)
	{
		<IsEmptyInMove>k__BackingField = value;
	}

	public abstract void CalcDelayTime(float max);

	[SpecialName]
	public bool get_IsGoodStart()
	{
		return <IsGoodStart>k__BackingField;
	}

	[SpecialName]
	protected void set_IsGoodStart(bool value)
	{
		<IsGoodStart>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsBadStart()
	{
		return <IsBadStart>k__BackingField;
	}

	[SpecialName]
	protected void set_IsBadStart(bool value)
	{
		<IsBadStart>k__BackingField = value;
	}

	protected HorseRaceInfo(global::HorseData data)
	{
		//IL_0859: Expected I, but got Obj
		//IL_0882: Expected Obj, but got I
		//IL_08ba: Expected Obj, but got I
		//IL_08f2: Expected Obj, but got I
		//IL_0a03: Expected I4, but got I8
		//IL_006a: Expected I4, but got I8
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		//IL_00cb: Expected I4, but got I8
		//IL_01f9: Expected Obj, but got I
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Expected Obj, but got Unknown
		//IL_0242: Expected Obj, but got I4
		//IL_028b: Expected I4, but got I8
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Expected Obj, but got Unknown
		//IL_0348: Expected Obj, but got I4
		//IL_05ac: Invalid comparison between F4 and I4
		//IL_0640: Invalid comparison between F4 and I4
		//IL_06d4: Invalid comparison between F4 and I4
		//IL_0768: Invalid comparison between F4 and I4
		//IL_07f2: Invalid comparison between F4 and I4
		GroundModifierParam gROUND_MODIFIER_PARAM_NULL = RaceDefine.GROUND_MODIFIER_PARAM_NULL;
		_groundModifierParam = gROUND_MODIFIER_PARAM_NULL;
		nint num = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ X8_v11 (Il2CppClass<UnityEngine.Vector3>)+B8]");
		nint num2 = 0;
		Vector3 zeroVector = Vector3.zeroVector;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ X9_v1 (Il2CppStaticFields<UnityEngine.Vector3>)+8]");
		object obj = 0;
		_laneOriginPosition = zeroVector;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ X8_v11 (Il2CppClass<UnityEngine.Vector3>)+B8]");
		nint num3 = 0;
		Vector3 zeroVector2 = Vector3.zeroVector;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ X9_v2 (Il2CppStaticFields<UnityEngine.Vector3>)+8]");
		object obj2 = 0;
		_lanePosition = zeroVector2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ X8_v11 (Il2CppClass<UnityEngine.Vector3>)+B8]");
		nint num4 = 0;
		Vector3 zeroVector3 = Vector3.zeroVector;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ X8_v12 (Il2CppStaticFields<UnityEngine.Vector3>)+8]");
		object obj3 = 0;
		_position = zeroVector3;
		Quaternion qUATERNION_IDENTITY = Math.QUATERNION_IDENTITY;
		_rotationOnLane = qUATERNION_IDENTITY;
		Quaternion qUATERNION_IDENTITY2 = Math.QUATERNION_IDENTITY;
		<OverrideFacial>k__BackingField = FacialDrivenKeyID.RunNormal;
		<FinalCornerEndOrder>k__BackingField = -1;
		_rotationFacingFront = qUATERNION_IDENTITY2;
		Dictionary<HorsePhase, int> activateSkillCountByPhase = new Dictionary<HorsePhase, int>();
		_activateSkillCountByPhase = activateSkillCountByPhase;
		_activateSkillCountByRarity = new int[EnumUtil.GetEnumElementCount<SkillRarity>()];
		<DirtEnergy>k__BackingField = new float[3];
		<BlockSideMaxContinueTimeByPhase>k__BackingField = new Dictionary<HorsePhase, float>();
		<CurStraightTypeNumber>k__BackingField = -1;
		base..ctor();
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		RaceParamDefine paramDefine = instance._paramDefine;
		object obj4 = this + 284;
		<IsCompeteTop>k__BackingField = false;
		<CompeteTopCount>k__BackingField = 0;
		<IsCompeteFight>k__BackingField = false;
		<CompeteTopGroup>k__BackingField = -1;
		<ParamDefine>k__BackingField = paramDefine;
		_ = -4294967296L;
		List<AroundHorse> list = new List<AroundHorse>();
		RaceParamDefine raceParamDefine = <ParamDefine>k__BackingField;
		<CompeteFightNearList>k__BackingField = list;
		float visibleDistance = raceParamDefine.visibleDistance;
		_baseVisibleDistance = visibleDistance;
		float raceBaseSpeed = get_RaceBaseSpeed();
		RaceParamDefine raceParamDefine2 = <ParamDefine>k__BackingField;
		SpeedParam speed = raceParamDefine2.Speed;
		float minSpeedRate = speed.MinSpeedRate;
		float raceDefaultMinSpeed = raceBaseSpeed * minSpeedRate;
		_raceDefaultMinSpeed = raceDefaultMinSpeed;
		RaceManager instance2 = MonoSingleton<RaceManager>.get_Instance();
		int num5;
		if (instance2.get_IsFirstMoveLaneIsIn())
		{
			RaceManager instance3 = MonoSingleton<RaceManager>.get_Instance();
			bool isEnableFirstMoveLane = instance3.get_IsEnableFirstMoveLane();
			num5 = (isEnableFirstMoveLane ? 1 : 0);
		}
		else
		{
			num5 = 0;
		}
		int num6 = num5 & 1;
		<IsEmptyInMove>k__BackingField = (byte)num6 != 0;
		float laneDistanceMin = RaceInfo.get_LaneDistanceMin();
		<LaneDistanceMin>k__BackingField = laneDistanceMin;
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		float num7 = raceInfo.<LaneDistanceMax>k__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [218E420]");
		object obj5 = 0;
		<LaneDistanceMax>k__BackingField = num7;
		obj4 = obj5;
		SkillModifierReceiver skillModifierReceiver = new SkillModifierReceiver();
		object obj6 = this + 401;
		SkillModifierReceiver = skillModifierReceiver;
		_horseData = (HorseData)(object)data;
		obj6 = 0;
		_distance = 0f;
		_moveDistance = 0f;
		<LastOrderTime>k__BackingField = 0f;
		<SlopeType>k__BackingField = SlopeType.Null;
		<SlopePer>k__BackingField = 0f;
		int horseIndex = (int)data.ViewerId;
		RaceInfo raceInfo2 = RaceManager.<RaceInfo>k__BackingField;
		RaceCourseSet raceCourseSet = raceInfo2.<RaceCourseSet>k__BackingField;
		int horseNum = raceInfo2.<NumRaceHorses>k__BackingField;
		float maxLaneDistance = raceInfo2.<LaneDistanceMax>k__BackingField;
		bool isHalfGate = raceInfo2.<IsHalfGate>k__BackingField;
		InitialLaneType type = raceInfo2.<InitialLaneType>k__BackingField;
		bool runOutside = raceCourseSet.RunOutside;
		_laneDistance = (<PrevLaneDistance>k__BackingField = HorseInitialLaneCalculator.CalcInitialLane(horseIndex, type, isHalfGate, maxLaneDistance, horseNum, runOutside));
		RaceInfo raceInfo3 = RaceManager.<RaceInfo>k__BackingField;
		GroundType groundType = raceInfo3.get_GroundType();
		object obj7 = this + 444;
		<GroundType>k__BackingField = (GroundType)groundType;
		obj7 = 0;
		IHorseOrderChangeCounter orderChangeCounterUp = _CreateOrderChangeCounterUp();
		_orderChangeCounterUp = orderChangeCounterUp;
		IHorseOrderChangeCounter orderChangeCounterDown = _CreateOrderChangeCounterDown();
		_orderChangeCounterDown = orderChangeCounterDown;
		_InitActivateSkillCountByPhase();
		InitBlockSideMaxContinueTimeByPhase();
		InitProperDistance();
		HorseData horseData = _horseData;
		RunningStyle runningStyle = horseData.get_RunningStyle();
		InitProperRunningStyle(runningStyle);
		InitProperGroundType();
		<PositionKeepCount>k__BackingField = 0;
		<IsHpEmptyOnRace>k__BackingField = false;
		<IsClog>k__BackingField = false;
		<IsStartDash>k__BackingField = true;
		HorseAccelCalculatorOverRun accelCalc = new HorseAccelCalculatorOverRun();
		_accelCalc = accelCalc;
		RaceInfo raceInfo4 = RaceManager.<RaceInfo>k__BackingField;
		bool flag = raceInfo4.IsUnlock(UnlockFlag.StaminaLimitBreakBuff);
		HorseData horseData2 = _horseData;
		float baseSpeed = horseData2.get_BaseSpeed();
		float baseWizAdjusted;
		if (flag)
		{
			HorseData horseData3 = _horseData;
			float baseSpeedAdjusted = System.Math.Max(baseSpeed, 1f);
			_baseSpeedAdjusted = baseSpeedAdjusted;
			float baseStamina = horseData3.get_BaseStamina();
			HorseData horseData4 = _horseData;
			float baseStaminaAdjusted = System.Math.Max(baseStamina, 1f);
			_baseStaminaAdjusted = baseStaminaAdjusted;
			float basePow = horseData4.get_BasePow();
			HorseData horseData5 = _horseData;
			float basePowAdjusted = System.Math.Max(basePow, 1f);
			_basePowAdjusted = basePowAdjusted;
			float baseGuts = horseData5.get_BaseGuts();
			HorseData horseData6 = _horseData;
			float baseGutsAdjusted = System.Math.Max(baseGuts, 1f);
			_baseGutsAdjusted = baseGutsAdjusted;
			float baseWiz = horseData6.get_BaseWiz();
			baseWizAdjusted = System.Math.Max(baseWiz, 1f);
		}
		else
		{
			HorseData horseData7 = _horseData;
			float num8 = System.Math.Min(baseSpeed, 2000f);
			float num9 = baseSpeed - 1f;
			_baseSpeedAdjusted = (float)((num9 < 0f) ? 1.0 : ((double)num8));
			float baseStamina2 = horseData7.get_BaseStamina();
			HorseData horseData8 = _horseData;
			float num10 = System.Math.Min(baseStamina2, 2000f);
			float num11 = baseStamina2 - 1f;
			_baseStaminaAdjusted = (float)((num11 < 0f) ? 1.0 : ((double)num10));
			float basePow2 = horseData8.get_BasePow();
			HorseData horseData9 = _horseData;
			float num12 = System.Math.Min(basePow2, 2000f);
			float num13 = basePow2 - 1f;
			_basePowAdjusted = (float)((num13 < 0f) ? 1.0 : ((double)num12));
			float baseGuts2 = horseData9.get_BaseGuts();
			HorseData horseData10 = _horseData;
			float num14 = System.Math.Min(baseGuts2, 2000f);
			float num15 = baseGuts2 - 1f;
			_baseGutsAdjusted = (float)((num15 < 0f) ? 1.0 : ((double)num14));
			float baseWiz2 = horseData10.get_BaseWiz();
			float num16 = System.Math.Min(baseWiz2, 2000f);
			float num17 = baseWiz2 - 1f;
			baseWizAdjusted = ((num17 < 0f) ? 1f : num16);
		}
		_baseWizAdjusted = baseWizAdjusted;
	}

	private void InitProperDistance()
	{
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		HorseData horseData = _horseData;
		MasterRaceProperDistanceRate masterRaceProperDistanceRate = instance.<masterRaceProperDistanceRate>k__BackingField;
		int id = (int)horseData.<ActiveProperDistance>k__BackingField;
		RaceProperDistanceRate raceProperDistanceRate = masterRaceProperDistanceRate.Get(id);
		if (raceProperDistanceRate != null)
		{
			int num = 0;
		}
		HorseRaceInfo horseRaceInfo = ((raceProperDistanceRate != null) ? this : null);
		double num4;
		if (raceProperDistanceRate != null)
		{
			int properRateSpeed = raceProperDistanceRate.ProperRateSpeed;
			float num2 = Math.MasterInt2Float(properRateSpeed);
			horseRaceInfo.<ProperDistanceCoefSpeed>k__BackingField = num2;
			int properRatePower = raceProperDistanceRate.ProperRatePower;
			float num3 = Math.MasterInt2Float(properRatePower);
			num4 = num3;
		}
		else
		{
			_ = 1065353216;
			num4 = 1.0;
		}
		<ProperDistanceCoefPow>k__BackingField = (float)num4;
	}

	private void InitProperRunningStyle(RunningStyle runningStyle)
	{
		//IL_00f2: Expected Obj, but got I4
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected Obj, but got Unknown
		//IL_014f: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected I4, but got Unknown
		object obj = runningStyle & (RunningStyle)0xFF;
		object obj2 = obj - 1;
		bool flag = (nint)obj2 < 3;
		bool flag2 = !flag;
		object obj3 = obj2 - 3;
		bool flag3 = obj3 == null;
		bool flag4 = !flag3;
		object obj4 = flag2 & flag4;
		if (obj4 == null)
		{
			int num = 37449728 + 943;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ X9_v5 (System.Int32)+v39 @ X8_v4]");
			object obj5 = 0;
			object obj6 = obj5 << 2;
			int num2 = 147443356 + obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v58 @ X10_v2 (System.Int32) (should have been resolved before IL gen)");
		}
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterRaceProperRunningstyleRate masterRaceProperRunningstyleRate = instance.<masterRaceProperRunningstyleRate>k__BackingField;
		RaceProperRunningstyleRate raceProperRunningstyleRate = masterRaceProperRunningstyleRate.Get(0);
		float num3;
		if (raceProperRunningstyleRate != null)
		{
			int properRate = raceProperRunningstyleRate.ProperRate;
			num3 = Math.MasterInt2Float(properRate);
		}
		else
		{
			num3 = 1f;
		}
		<ProperRunningStyleCoef>k__BackingField = num3;
	}

	private void InitProperGroundType()
	{
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		HorseData horseData = _horseData;
		MasterRaceProperGroundRate masterRaceProperGroundRate = instance.<masterRaceProperGroundRate>k__BackingField;
		int id = (int)horseData.<ActiveProperGroundType>k__BackingField;
		RaceProperGroundRate raceProperGroundRate = masterRaceProperGroundRate.Get(id);
		double num2;
		if (raceProperGroundRate != null)
		{
			int properRate = raceProperGroundRate.ProperRate;
			float num = Math.MasterInt2Float(properRate);
			num2 = num;
		}
		else
		{
			num2 = 1.0;
		}
		<ProperGroundTypeCoef>k__BackingField = (float)num2;
	}

	protected void _UpdateCornerEnd()
	{
		if (<CurCorner>k__BackingField != 0)
		{
			float distance = _distance;
			float num = <CornerEndDistance>k__BackingField;
			if (distance > num)
			{
				<CurCorner>k__BackingField = 0;
			}
		}
	}

	protected void _UpdateSlope()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected VT, but got Unknown
		//IL_0040: Expected F4, but got VT
		Quaternion rotationFacingFront = _rotationFacingFront;
		Vector3 vector = Quaternion.Internal_ToEulerRad(rotationFacingFront);
		Vector3 vector2 = (Vector3)(rotationFacingFront * 57.29578f);
		Vector3 vector3 = Quaternion.Internal_MakePositive(vector2);
		float num = HorseSlopeCalculator.ClampEulerX2SlopeAngle((float)vector2);
		SlopeType slopeType = <SlopeType>k__BackingField;
		<SlopeAngle>k__BackingField = num;
		if (slopeType != SlopeType.Null)
		{
			float distance = _distance;
			float num2 = <SlopeEndDistance>k__BackingField;
			if (distance > num2)
			{
				<SlopeType>k__BackingField = SlopeType.Null;
				<SlopePer>k__BackingField = 0f;
			}
		}
	}

	private void UpdateSlopeEnd()
	{
		if (<SlopeType>k__BackingField != SlopeType.Null)
		{
			float distance = _distance;
			float num = <SlopeEndDistance>k__BackingField;
			if (distance > num)
			{
				<SlopeType>k__BackingField = SlopeType.Null;
				<SlopePer>k__BackingField = 0f;
			}
		}
	}

	private void InitGroundConditionParam()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_00ae: Expected Obj, but got I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_00e0: Expected Obj, but got I
		//IL_012f: Expected Obj, but got I
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		object obj;
		switch (raceInfo.get_GroundType())
		{
		case GroundType.Turf:
		{
			RaceParamDefine raceParamDefine2 = <ParamDefine>k__BackingField;
			obj = raceParamDefine2 + 200;
			break;
		}
		case GroundType.Dirt:
		{
			RaceParamDefine raceParamDefine = <ParamDefine>k__BackingField;
			obj = raceParamDefine + 208;
			break;
		}
		default:
			return;
		}
		object obj2 = obj;
		RaceInfo raceInfo2 = RaceManager.<RaceInfo>k__BackingField;
		GroundCondition groundCondition = raceInfo2.<GroundCondition>k__BackingField;
		object obj3 = groundCondition - 1;
		if ((nint)obj3 >= 1)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ X22_v3+18]");
			object obj4 = 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
			{
				object obj5 = obj3 << 3;
				object obj6 = obj2 + obj5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ X8_v14+20]");
				GroundModifierParam groundModifierParam = (GroundModifierParam)0;
				_isGroundModifierParamInitialized = true;
				_groundModifierParam = groundModifierParam;
			}
		}
	}

	private void InitCourseSetStatus()
	{
		_isCourseSetStatusInitialized = true;
	}

	private void InitBaseStatusAdjust()
	{
		//IL_02a6: Invalid comparison between F4 and I4
		//IL_0349: Invalid comparison between F4 and I4
		//IL_0412: Invalid comparison between F4 and I4
		//IL_04b5: Invalid comparison between F4 and I4
		//IL_0567: Invalid comparison between F4 and I4
		_isCourseSetStatusInitialized = true;
		InitGroundConditionParam();
		GetRaceTypeAdjust(out var addSpeed, out var addStamina, out var addPow, out var addGuts, out var addWiz);
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		bool flag = raceInfo.IsUnlock(UnlockFlag.StaminaLimitBreakBuff);
		HorseData horseData = _horseData;
		float baseSpeed = horseData.get_BaseSpeed();
		GroundModifierParam groundModifierParam = _groundModifierParam;
		float baseSpeedCoef = _baseSpeedCoef;
		float addSpeed2 = groundModifierParam.addSpeed;
		float num = baseSpeed * baseSpeedCoef;
		float num2 = num + addSpeed2;
		float num3 = num2 + addSpeed;
		float baseWizAdjusted;
		if (flag)
		{
			HorseData horseData2 = _horseData;
			float baseSpeedAdjusted = System.Math.Max(num3, 1f);
			_baseSpeedAdjusted = baseSpeedAdjusted;
			float baseStamina = horseData2.get_BaseStamina();
			HorseData horseData3 = _horseData;
			float val = baseStamina + addStamina;
			float baseStaminaAdjusted = System.Math.Max(val, 1f);
			_baseStaminaAdjusted = baseStaminaAdjusted;
			float basePow = horseData3.get_BasePow();
			GroundModifierParam groundModifierParam2 = _groundModifierParam;
			float addPower = groundModifierParam2.addPower;
			HorseData horseData4 = _horseData;
			float num4 = basePow + addPower;
			float val2 = num4 + addPow;
			float basePowAdjusted = System.Math.Max(val2, 1f);
			_basePowAdjusted = basePowAdjusted;
			float baseGuts = horseData4.get_BaseGuts();
			HorseData horseData5 = _horseData;
			float val3 = baseGuts + addGuts;
			float baseGutsAdjusted = System.Math.Max(val3, 1f);
			_baseGutsAdjusted = baseGutsAdjusted;
			float baseWiz = horseData5.get_BaseWiz();
			float num5 = <ProperRunningStyleCoef>k__BackingField;
			float num6 = baseWiz * num5;
			float val4 = num6 + addWiz;
			baseWizAdjusted = System.Math.Max(val4, 1f);
		}
		else
		{
			HorseData horseData6 = _horseData;
			float num7 = System.Math.Min(num3, 2000f);
			float num8 = num3 - 1f;
			double num9 = ((num8 < 0f) ? 1.0 : ((double)num7));
			_baseSpeedAdjusted = (float)num9;
			float baseStamina2 = horseData6.get_BaseStamina();
			HorseData horseData7 = _horseData;
			float num10 = baseStamina2 + addStamina;
			float num11 = System.Math.Min(num10, 2000f);
			float num12 = num10 - 1f;
			double num13 = ((num12 < 0f) ? 1.0 : ((double)num11));
			_baseStaminaAdjusted = (float)num13;
			float basePow2 = horseData7.get_BasePow();
			GroundModifierParam groundModifierParam3 = _groundModifierParam;
			float addPower2 = groundModifierParam3.addPower;
			HorseData horseData8 = _horseData;
			float num14 = basePow2 + addPower2;
			float num15 = num14 + addPow;
			float num16 = System.Math.Min(num15, 2000f);
			float num17 = num15 - 1f;
			double num18 = ((num17 < 0f) ? 1.0 : ((double)num16));
			_basePowAdjusted = (float)num18;
			float baseGuts2 = horseData8.get_BaseGuts();
			HorseData horseData9 = _horseData;
			float num19 = baseGuts2 + addGuts;
			float num20 = System.Math.Min(num19, 2000f);
			float num21 = num19 - 1f;
			double num22 = ((num21 < 0f) ? 1.0 : ((double)num20));
			_baseGutsAdjusted = (float)num22;
			float baseWiz2 = horseData9.get_BaseWiz();
			float num23 = <ProperRunningStyleCoef>k__BackingField;
			float num24 = baseWiz2 * num23;
			float num25 = num24 + addWiz;
			float num26 = System.Math.Min(num25, 2000f);
			float num27 = num25 - 1f;
			baseWizAdjusted = ((num27 < 0f) ? 1f : num26);
		}
		_baseWizAdjusted = baseWizAdjusted;
		_isBaseStatusAdjusted = true;
	}

	private void GetRaceTypeAdjust(out float addSpeed, out float addStamina, out float addPow, out float addGuts, out float addWiz)
	{
		//IL_004e: Expected Obj, but got I8
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		RaceType raceType = raceInfo.<RaceType>k__BackingField;
		addSpeed.m_value = 0f;
		addStamina.m_value = 0f;
		addPow.m_value = 0f;
		object obj = (long)raceType & 0xFFFFFFFEL;
		addGuts.m_value = 0f;
		addWiz.m_value = 0f;
		if ((nint)obj == 6)
		{
			RaceParamDefine raceParamDefine = <ParamDefine>k__BackingField;
			RaceGlobalParam global = raceParamDefine.Global;
			float value = addSpeed.m_value;
			float singleModeAddSpeed = global.SingleModeAddSpeed;
			float value2 = value + singleModeAddSpeed;
			addSpeed.m_value = value2;
			float value3 = addStamina.m_value;
			float singleModeAddStamina = global.SingleModeAddStamina;
			float value4 = value3 + singleModeAddStamina;
			addStamina.m_value = value4;
			float value5 = addPow.m_value;
			float singleModeAddPow = global.SingleModeAddPow;
			float value6 = value5 + singleModeAddPow;
			addPow.m_value = value6;
			float value7 = addGuts.m_value;
			float singleModeAddGuts = global.SingleModeAddGuts;
			float value8 = value7 + singleModeAddGuts;
			addGuts.m_value = value8;
			float value9 = addWiz.m_value;
			float singleModeAddWiz = global.SingleModeAddWiz;
			float value10 = value9 + singleModeAddWiz;
			addWiz.m_value = value10;
		}
	}

	public void RecalcParams()
	{
		InitBaseStatusAdjust();
		RaceParamDefine raceParamDefine = <ParamDefine>k__BackingField;
		HpParam hp = raceParamDefine.Hp;
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		int courseDistanceWithRunUp = raceInfo.GetCourseDistanceWithRunUp();
		float stamina = get_Stamina();
		HorseData horseData = _horseData;
		RunningStyle runningStyle = horseData.get_RunningStyle();
		HorseData horseData2 = _horseData;
		RunningStyleEx runningStyleEx = horseData2._runningStyleEx;
		_maxHp = (_hp = HorseHpCalculator.CalcInitialHp(hp, courseDistanceWithRunUp, stamina, runningStyle, runningStyleEx));
		UpdateMinSpeed();
		RaceParamDefine raceParamDefine2 = <ParamDefine>k__BackingField;
		float num = raceParamDefine2.StartSpeed;
		float minSpeed = _minSpeed;
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		if (!(minSpeed < num))
		{
			num = minSpeed;
		}
		_lastSpeed = num;
		horseRaceAI.CalcBaseTargetSpeed();
		<IsParamInitialized>k__BackingField = true;
	}

	public abstract void UseItem();

	protected void UpdateStartDash()
	{
		if (<IsStartDash>k__BackingField)
		{
			float lastSpeed = _lastSpeed;
			float raceDefaultMinSpeed = _raceDefaultMinSpeed;
			if (!(lastSpeed < raceDefaultMinSpeed))
			{
				<IsStartDash>k__BackingField = false;
			}
		}
	}

	public abstract void RecalcParamsPost();

	public void CreateSkill()
	{
		SkillManager skillManager = _CreateSkillManager();
		_skillManager = skillManager;
		AddSkills();
		<IsSkillInitialized>k__BackingField = true;
	}

	public void InitSkillEffect(ISkillEffectPool effectPool)
	{
		SkillManager skillManager = _skillManager;
		skillManager.InitSkillEffect(effectPool);
	}

	public abstract void CreateAI(IHorseRaceInfo[] horseRaceInfos, IHorsePaseMakerCalculator paseMakerCalculator);

	[SpecialName]
	public bool get_IsCompleteFirstUpdate()
	{
		return <IsCompleteFirstUpdate>k__BackingField;
	}

	[SpecialName]
	private void set_IsCompleteFirstUpdate(bool value)
	{
		<IsCompleteFirstUpdate>k__BackingField = value;
	}

	public void SetUpdateFirst(bool isCompleteFirstUpdate)
	{
		<IsCompleteFirstUpdate>k__BackingField = isCompleteFirstUpdate;
	}

	protected abstract SkillManager _CreateSkillManager();

	public void InitStartPosition()
	{
		float laneDistance = _laneDistance;
		float distance = _distance;
		RaceUtil.CalcWorldTransform(distance, laneDistance, out var posLaneOrigin, out var posWorld, out var rot);
		SetTransform(posWorld, rot);
		_laneOriginPosition = posLaneOrigin;
		_ = 0;
	}

	protected abstract IHorseOrderChangeCounter _CreateOrderChangeCounterUp();

	protected abstract IHorseOrderChangeCounter _CreateOrderChangeCounterDown();

	public bool IsPlayerHorse()
	{
		HorseData horseData = _horseData;
		int horseIndex = horseData.horseIndex;
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		int playerHorseIndex = raceInfo.get_PlayerHorseIndex();
		int num = horseIndex - playerHorseIndex;
		return num == 0;
	}

	public void UpdateWorldTransformByDistance()
	{
		float laneDistance = _laneDistance;
		float distance = _distance;
		RaceUtil.CalcWorldTransform(distance, laneDistance, out var posLaneOrigin, out var posWorld, out var rot);
		_laneOriginPosition = posLaneOrigin;
		_ = 0;
		SetTransform(posWorld, rot);
	}

	public void SetTransform(Vector3 position, Quaternion rotationOnLane)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_002d: Expected Obj, but got VT
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_0054: Expected Obj, but got VT
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected Obj, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected Obj, but got Unknown
		//IL_0158: Expected VT, but got Obj
		_position = position;
		_rotationOnLane = rotationOnLane;
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		Quaternion courseLaneInvRotationFix = instance.get_CourseLaneInvRotationFix();
		object obj2 = default;
		object obj = obj2 * position;
		object obj3 = rotationOnLane * rotationOnLane;
		object obj5 = default;
		object obj4 = obj2 * obj5;
		object obj7 = default;
		object obj6 = obj7 * rotationOnLane;
		object obj8 = rotationOnLane * position;
		object obj10 = default;
		object obj9 = obj2 * obj10;
		object obj11 = obj2 * rotationOnLane;
		object obj13 = default;
		object obj12 = obj13 * rotationOnLane;
		object obj14 = obj7 * obj10;
		object obj15 = obj13 * obj5;
		object obj16 = obj13 * position;
		object obj17 = rotationOnLane * obj5;
		object obj18 = obj7 * obj5;
		object obj19 = obj + obj3;
		object obj20 = obj4 + obj6;
		object obj21 = obj9 + obj12;
		object obj22 = obj11 - obj8;
		object obj23 = rotationOnLane * obj10;
		object obj24 = obj7 * position;
		object obj25 = obj13 * obj10;
		object obj26 = obj14 + obj19;
		object obj27 = obj16 + obj20;
		object obj28 = obj17 + obj21;
		object obj29 = obj22 - obj18;
		Quaternion rotationFacingFront = (Quaternion)(obj26 - obj15);
		object obj30 = obj27 - obj23;
		object obj31 = obj28 - obj24;
		object obj32 = obj29 - obj25;
		_rotationFacingFront = rotationFacingFront;
	}

	public Vector3 GetPosition()
	{
		//IL_0002: Expected VT, but got Obj
		return (Vector3)this;
	}

	public Quaternion GetRotationOnLane()
	{
		//IL_0002: Expected VT, but got Obj
		return (Quaternion)this;
	}

	public Quaternion GetRotationFacingFront()
	{
		//IL_0002: Expected VT, but got Obj
		return (Quaternion)this;
	}

	public HorsePhase GetPhase()
	{
		return _phase;
	}

	public abstract void PreUpdate(float deltaTime);

	public abstract bool Update(float deltaTime);

	protected abstract float UpdateAI(float elapsedTime);

	protected void MoveLane(float elapsedTime)
	{
		//IL_09ee: Invalid comparison between F4 and I4
		//IL_09fd: Invalid comparison between F4 and I4
		//IL_0a10: Expected Obj, but got F4
		//IL_0a1d: Expected Obj, but got F4
		//IL_0a5f: Expected Obj, but got I4
		//IL_064e: Invalid comparison between F4 and I4
		//IL_065d: Invalid comparison between F4 and I4
		//IL_0670: Expected Obj, but got F8
		//IL_067d: Expected Obj, but got F4
		//IL_06bf: Expected Obj, but got I4
		//IL_0161: Invalid comparison between F4 and I4
		//IL_0170: Invalid comparison between F4 and I4
		//IL_0183: Expected Obj, but got F4
		//IL_0190: Expected Obj, but got F4
		//IL_0077: Invalid comparison between F4 and I4
		//IL_0086: Invalid comparison between F4 and I4
		//IL_0099: Expected Obj, but got F4
		//IL_00a6: Expected Obj, but got F4
		//IL_00e8: Expected Obj, but got I4
		//IL_0221: Expected F4, but got I4
		//IL_02ed: Expected Obj, but got F4
		//IL_071a: Invalid comparison between F4 and I4
		//IL_034a: Invalid comparison between F4 and I4
		//IL_0359: Invalid comparison between F4 and I4
		//IL_036c: Expected Obj, but got F8
		//IL_0379: Expected Obj, but got F4
		//IL_03bb: Expected Obj, but got I4
		//IL_07d4: Invalid comparison between F4 and I4
		//IL_07e3: Invalid comparison between F4 and I4
		//IL_07f6: Expected Obj, but got F4
		//IL_0803: Expected Obj, but got F4
		//IL_0845: Expected Obj, but got I4
		//IL_0874: Invalid comparison between F4 and I4
		//IL_0add: Invalid comparison between F4 and I4
		//IL_0aec: Invalid comparison between F4 and I4
		//IL_0aff: Expected Obj, but got F4
		//IL_0b0c: Expected Obj, but got F4
		//IL_0b4e: Expected Obj, but got I4
		//IL_0908: Invalid comparison between F4 and I4
		//IL_0917: Invalid comparison between F4 and I4
		//IL_092a: Expected Obj, but got F8
		//IL_0937: Expected Obj, but got F4
		//IL_0979: Expected Obj, but got I4
		float laneDistance = _laneDistance;
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		<PrevLaneDistance>k__BackingField = laneDistance;
		float targetLane = horseRaceAI.GetTargetLane();
		float value = <PrevLaneDistance>k__BackingField;
		float num = System.Math.Abs(value);
		float num2 = System.Math.Abs(laneDistance);
		float num3 = num - num2;
		bool flag = num3 < 0f;
		bool flag2 = num3 == 0f;
		object obj = num ^ num2;
		object obj2 = num ^ num3;
		object obj3 = obj & obj2;
		bool flag3 = (nint)obj3 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		object obj4 = flag4 & flag5;
		object obj5 = ~obj4;
		if (obj5 != null)
		{
			num = num2;
		}
		float num4 = num * 1E-06f;
		float epsilon = Mathf.Epsilon;
		double num5 = (double)epsilon * 8.0;
		float num6 = num4 - (float)num5;
		bool flag6 = num6 < 0f;
		bool flag7 = num6 == 0f;
		object obj6 = (double)num4 ^ num5;
		object obj7 = num4 ^ num6;
		object obj8 = obj6 & obj7;
		bool flag8 = (nint)obj8 < 0;
		bool flag9 = flag6 == flag8;
		bool flag10 = !flag7;
		object obj9 = flag9 & flag10;
		object obj10 = ~obj9;
		double num7 = ((obj10 != null) ? num5 : ((double)num4));
		float num8 = System.Math.Abs(laneDistance);
		if ((double)num8 < num7)
		{
			float laneDistance2 = _laneDistance;
			float num9 = <LaneDistanceMax>k__BackingField;
			float num10 = <LaneDistanceMin>k__BackingField;
			<MoveLaneContinueTime>k__BackingField = 0f;
			float num11 = laneDistance2 - num9;
			bool flag11 = num11 < 0f;
			bool flag12 = num11 == 0f;
			object obj11 = laneDistance2 ^ num9;
			object obj12 = laneDistance2 ^ num11;
			object obj13 = obj11 & obj12;
			bool flag13 = (nint)obj13 < 0;
			bool flag14 = flag11 == flag13;
			bool flag15 = !flag12;
			object obj14 = flag14 & flag15;
			object obj15 = ~obj14;
			if (obj15 != null)
			{
				num9 = laneDistance2;
			}
			float num12 = laneDistance2 - num10;
			float laneDistance3 = ((num12 < 0f) ? num10 : num9);
			_laneDistance = laneDistance3;
			return;
		}
		float num13 = <PrevLaneDistance>k__BackingField;
		bool isFinished = _isFinished;
		LaneDirection laneDirection = <MoveLaneContinueDirection>k__BackingField;
		float num14 = num13 - laneDistance;
		bool flag16 = num14 < 0f;
		bool flag17 = num14 == 0f;
		object obj16 = num13 ^ laneDistance;
		object obj17 = num13 ^ num14;
		object obj18 = obj16 & obj17;
		bool flag18 = (nint)obj18 < 0;
		bool flag19 = flag16 == flag18;
		bool flag20 = !flag19;
		LaneDirection laneDirection2 = ((flag20 | flag17) ? LaneDirection.Out : LaneDirection.In);
		<MoveLaneContinueDirection>k__BackingField = laneDirection2;
		float num15;
		if (isFinished)
		{
			bool flag21 = RaceUtil.IsPlayingDynamicCamera();
			bool flag22 = !flag21;
			bool flag23 = !flag22;
			num15 = 0f;
			if (flag23)
			{
				goto IL_0753;
			}
			if (_isFinished)
			{
				IHorseRaceAI horseRaceAI2 = _horseRaceAI;
				if (horseRaceAI2.get_IsOverRunSpeedDownMode())
				{
					float num16 = <PrevLaneDistance>k__BackingField;
					bool flag24 = !(num16 > laneDistance);
					num15 = elapsedTime;
					if (!flag24)
					{
						num15 = 0f - elapsedTime;
					}
					goto IL_0753;
				}
			}
		}
		float num17 = _CalcLaneMoveSpeed(elapsedTime);
		float num18 = <PrevLaneDistance>k__BackingField;
		bool flag25 = !(num18 > laneDistance);
		num15 = num17;
		if (!flag25)
		{
			object obj19 = 0f - num17;
			double num19 = (double)num18 + 1.0;
			num15 = (float)num19 * (float)obj19;
		}
		goto IL_0753;
		IL_07a8:
		float num20 = <LaneDistanceMax>k__BackingField;
		float num21 = <LaneDistanceMin>k__BackingField;
		float num23;
		float num22 = num23 - num20;
		bool flag26 = num22 < 0f;
		bool flag27 = num22 == 0f;
		object obj20 = num23 ^ num20;
		object obj21 = num23 ^ num22;
		object obj22 = obj20 & obj21;
		bool flag28 = (nint)obj22 < 0;
		bool flag29 = flag26 == flag28;
		bool flag30 = !flag27;
		object obj23 = flag29 & flag30;
		object obj24 = ~obj23;
		if (obj24 != null)
		{
			num20 = num23;
		}
		float num24 = num23 - num21;
		float num25 = ((num24 < 0f) ? num21 : num20);
		float num26;
		if (num26 < num25)
		{
			if (!get_IsEnableOutMove())
			{
				return;
			}
		}
		else if (num26 > num25 && !get_IsEnableInMove())
		{
			return;
		}
		LaneDirection laneDirection3 = <MoveLaneContinueDirection>k__BackingField;
		_laneDistance = num25;
		if (laneDirection == laneDirection3)
		{
			float num27 = <MoveLaneContinueTime>k__BackingField;
			float num28 = num27 + elapsedTime;
			<MoveLaneContinueTime>k__BackingField = num28;
		}
		float num29 = System.Math.Abs(num25);
		float num30 = num29 - num2;
		bool flag31 = num30 < 0f;
		bool flag32 = num30 == 0f;
		object obj25 = num29 ^ num2;
		object obj26 = num29 ^ num30;
		object obj27 = obj25 & obj26;
		bool flag33 = (nint)obj27 < 0;
		bool flag34 = flag31 == flag33;
		bool flag35 = !flag32;
		object obj28 = flag34 & flag35;
		object obj29 = ~obj28;
		if (obj29 != null)
		{
			num29 = num2;
		}
		float num31 = num29 * 1E-06f;
		float epsilon2 = Mathf.Epsilon;
		double num32 = (double)epsilon2 * 8.0;
		float num33 = num31 - (float)num32;
		bool flag36 = num33 < 0f;
		bool flag37 = num33 == 0f;
		object obj30 = (double)num31 ^ num32;
		object obj31 = num31 ^ num33;
		object obj32 = obj30 & obj31;
		bool flag38 = (nint)obj32 < 0;
		bool flag39 = flag36 == flag38;
		bool flag40 = !flag37;
		object obj33 = flag39 & flag40;
		object obj34 = ~obj33;
		double num34 = ((obj34 != null) ? num32 : ((double)num31));
		float num35 = System.Math.Abs(laneDistance);
		if ((double)num35 < num34)
		{
			_lastLaneMoveSpeed = 0f;
		}
		return;
		IL_0753:
		_laneMoveSpeed = num15;
		float val = System.Math.Abs(num15);
		float num36 = System.Math.Max(val, 0f);
		float num37 = num36 * 1E-06f;
		float num38 = System.Math.Abs(0f);
		float epsilon3 = Mathf.Epsilon;
		double num39 = (double)epsilon3 * 8.0;
		float num40 = num37 - (float)num39;
		bool flag41 = num40 < 0f;
		bool flag42 = num40 == 0f;
		object obj35 = (double)num37 ^ num39;
		object obj36 = num37 ^ num40;
		object obj37 = obj35 & obj36;
		bool flag43 = (nint)obj37 < 0;
		bool flag44 = flag41 == flag43;
		bool flag45 = !flag42;
		object obj38 = flag44 & flag45;
		object obj39 = ~obj38;
		double num41 = ((obj39 != null) ? num39 : ((double)num37));
		if ((double)num38 < num41)
		{
			return;
		}
		float laneMoveSpeed = _laneMoveSpeed;
		num26 = <PrevLaneDistance>k__BackingField;
		float num42 = laneMoveSpeed * elapsedTime;
		num23 = num26 + num42;
		if (num26 > laneDistance)
		{
			if (num23 < laneDistance)
			{
				goto IL_047d;
			}
		}
		else if (num23 > laneDistance)
		{
			goto IL_047d;
		}
		goto IL_07a8;
		IL_047d:
		num23 = laneDistance;
		goto IL_07a8;
	}

	private float _CalcLaneMoveSpeed(float deltaTime)
	{
		//IL_00f2: Invalid comparison between F4 and I4
		//IL_0110: Expected Obj, but got I4
		//IL_0285: Invalid comparison between F4 and I4
		//IL_02b9: Expected F4, but got I4
		RaceParamDefine raceParamDefine = <ParamDefine>k__BackingField;
		float laneMoveSpeedBase = raceParamDefine.laneMoveSpeedBase;
		float laneMoveSpeedAdd = raceParamDefine.laneMoveSpeedAdd;
		float pow = get_Pow();
		RaceParamDefine raceParamDefine2 = <ParamDefine>k__BackingField;
		float laneMoveSpeedPowCoef = raceParamDefine2.laneMoveSpeedPowCoef;
		HorsePhase phase = _phase;
		float num = pow * laneMoveSpeedPowCoef;
		float num2 = laneMoveSpeedAdd + num;
		float num3 = laneMoveSpeedBase * num2;
		if (phase < HorsePhase.End)
		{
			float distance = _distance;
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			float firstMoveLanePointDistance = instance.get_FirstMoveLanePointDistance();
			bool flag = distance < firstMoveLanePointDistance;
			bool flag2 = !flag;
			float num4 = distance - firstMoveLanePointDistance;
			bool flag3 = num4 == 0f;
			bool flag4 = !flag3;
			object obj = flag2 & flag4;
			if (obj == null)
			{
				float num5 = StandaloneSimulator.RaceUtil.CalcLaneMoveSpeedBeforeFirstMoveLanePoint(this, num3);
				num3 = num5;
			}
		}
		else
		{
			int num6 = <CurOrder>k__BackingField;
			float num7 = (float)num6 * 0.01f;
			float num8 = num7 + 1f;
			num3 *= num8;
		}
		RaceManager instance2 = MonoSingleton<RaceManager>.get_Instance();
		RaceParamDefine paramDefine = instance2._paramDefine;
		float num9 = StandaloneSimulator.RaceUtil.CalcMoveLaneAccelPerSec(paramDefine);
		float num10 = _lastLaneMoveSpeed;
		if (num10 < num3)
		{
			float num11 = num9 * deltaTime;
			num10 += num11;
			if (num10 > num3)
			{
				goto IL_0259;
			}
		}
		else if (num10 > num3)
		{
			float num12 = num9 * deltaTime;
			num10 -= num12;
			if (num10 < num3)
			{
				goto IL_0259;
			}
		}
		goto IL_02db;
		IL_0259:
		num10 = num3;
		goto IL_02db;
		IL_02db:
		SkillModifierReceiver skillModifierReceiver = SkillModifierReceiver;
		float lastLaneMoveSpeed = System.Math.Max(num10, 0f);
		_lastLaneMoveSpeed = lastLaneMoveSpeed;
		float num13 = skillModifierReceiver.ApplyModifier(SkillModifierParam.LaneMoveSpeed, num10);
		if (!(num13 < 0f))
		{
			return System.Math.Min(num13, 0.6f);
		}
		return 0f;
	}

	protected float _UpdateSelfSpeed(float deltaTime, float maxSpeed)
	{
		//IL_02ae: Invalid comparison between F4 and I4
		//IL_02bd: Invalid comparison between F4 and I4
		//IL_02d0: Expected Obj, but got F4
		//IL_02dd: Expected Obj, but got F4
		//IL_031f: Expected Obj, but got I4
		//IL_034e: Invalid comparison between F4 and I4
		//IL_0112: Expected Obj, but got I4
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		float lastSelfSpeed = _lastSelfSpeed;
		float targetSpeed = horseRaceAI.GetTargetSpeed();
		SkillModifierReceiver skillModifierReceiver = SkillModifierReceiver;
		float num = skillModifierReceiver.ApplyOneTimeSkillModifier(SkillModifierParam.CurrentSpeedWithNaturalDeceleration, 0f);
		float num2 = lastSelfSpeed + num;
		if (deltaTime > num2)
		{
			HorseAccelCalculatorOverRun accelCalc = _accelCalc;
			float num3 = accelCalc.CalcAccelPerSec();
			float num4 = num3 * deltaTime;
			num2 += num4;
			if (num2 > deltaTime)
			{
				goto IL_01bd;
			}
		}
		else if (deltaTime < num2)
		{
			int isPaseDown;
			if (get_IsPositionKeep())
			{
				PositionKeepMode positionKeepMode = get_PositionKeepMode();
				object obj = positionKeepMode - 4;
				bool flag = obj == null;
				isPaseDown = (flag ? 1 : 0);
			}
			else
			{
				isPaseDown = 0;
			}
			HorsePhase phase = _phase;
			float hp = _hp;
			bool isFinished = _isFinished;
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			RaceParamDefine paramDefine = instance._paramDefine;
			bool flag2 = !isFinished;
			bool isFinished2 = !flag2;
			float num5 = StandaloneSimulator.RaceUtil.CalcDeclPerSec(phase, hp, isFinished2, (byte)isPaseDown != 0, paramDefine);
			float num6 = num5 * deltaTime;
			num2 -= num6;
			if (num2 < deltaTime)
			{
				goto IL_01bd;
			}
		}
		goto IL_023d;
		IL_01bd:
		num2 = deltaTime;
		goto IL_023d;
		IL_023d:
		if (<IsStartDash>k__BackingField)
		{
			float raceDefaultMinSpeed = _raceDefaultMinSpeed;
			if (num2 > raceDefaultMinSpeed)
			{
				num2 = raceDefaultMinSpeed;
			}
		}
		float num7 = _minSpeed;
		float num9 = default;
		float num8 = num2 - num9;
		bool flag3 = num8 < 0f;
		bool flag4 = num8 == 0f;
		object obj2 = num2 ^ num9;
		object obj3 = num2 ^ num8;
		object obj4 = obj2 & obj3;
		bool flag5 = (nint)obj4 < 0;
		bool flag6 = flag3 == flag5;
		bool flag7 = !flag4;
		object obj5 = flag6 & flag7;
		object obj6 = ~obj5;
		if (obj6 == null)
		{
		}
		float num10 = num2 - num7;
		if (!(num10 < 0f))
		{
			num7 = num2;
		}
		_lastSelfSpeed = num7;
		return num7;
	}

	protected float CalcMaxSpeed()
	{
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		AroundHorse blockHorse = horseRaceAI.GetBlockHorse();
		float num;
		if (blockHorse != null)
		{
			num = StandaloneSimulator.RaceUtil.CalcMaxSpeedBlock(blockHorse);
			float minSpeed = _minSpeed;
			if (num < minSpeed)
			{
				num = minSpeed;
			}
		}
		else
		{
			num = 30f;
		}
		return num;
	}

	protected void UpdatePhase()
	{
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		float distance = _distance;
		HorsePhase phaseByDistance = raceInfo.GetPhaseByDistance(distance);
		_phase = phaseByDistance;
	}

	public void UpdateOrderChangeCount(float deltaTime)
	{
		IHorseOrderChangeCounter orderChangeCounterUp = _orderChangeCounterUp;
		orderChangeCounterUp.Update(deltaTime);
		IHorseOrderChangeCounter orderChangeCounterDown = _orderChangeCounterDown;
		orderChangeCounterDown.Update(deltaTime);
	}

	public void AddDistance(float realMovedDistance)
	{
		float distance = _distance;
		float distance2 = distance + realMovedDistance;
		_distance = distance2;
	}

	[SpecialName]
	public bool get_IsEnableInMove()
	{
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		return horseRaceAI.get_IsEnableInMove();
	}

	[SpecialName]
	public bool get_IsEnableOutMove()
	{
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		return horseRaceAI.get_IsEnableOutMove();
	}

	public bool IsBlockAll()
	{
		int num;
		if (IsBlockFront())
		{
			IHorseRaceAI horseRaceAI = _horseRaceAI;
			if (!horseRaceAI.get_IsEnableInMove())
			{
				IHorseRaceAI horseRaceAI2 = _horseRaceAI;
				bool isEnableOutMove = horseRaceAI2.get_IsEnableOutMove();
				num = (isEnableOutMove ? 1 : 0) ^ 1;
				goto IL_008c;
			}
		}
		num = 0;
		goto IL_008c;
		IL_008c:
		return (byte)(num & 1) != 0;
	}

	public bool IsBlockFront()
	{
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		return horseRaceAI.IsBlockFront();
	}

	public bool IsBlockSide()
	{
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		return horseRaceAI.IsBlockSide();
	}

	public IHorseRaceInfo GetBlockHorseFront()
	{
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		AroundHorse blockHorse = horseRaceAI.GetBlockHorse();
		bool flag = blockHorse == null;
		IHorseRaceInfo result = (IHorseRaceInfo)blockHorse;
		if (!flag)
		{
			IHorseRaceAI horseRaceAI2 = _horseRaceAI;
			AroundHorse blockHorse2 = horseRaceAI2.GetBlockHorse();
			result = blockHorse2.info;
		}
		return result;
	}

	public IHorseRaceInfo GetBlockHorseIn()
	{
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		AroundHorse blockHorseIn = horseRaceAI.GetBlockHorseIn();
		bool flag = blockHorseIn == null;
		IHorseRaceInfo result = (IHorseRaceInfo)blockHorseIn;
		if (!flag)
		{
			IHorseRaceAI horseRaceAI2 = _horseRaceAI;
			AroundHorse blockHorseIn2 = horseRaceAI2.GetBlockHorseIn();
			result = blockHorseIn2.info;
		}
		return result;
	}

	public IHorseRaceInfo GetBlockHorseOut()
	{
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		AroundHorse blockHorseOut = horseRaceAI.GetBlockHorseOut();
		bool flag = blockHorseOut == null;
		IHorseRaceInfo result = (IHorseRaceInfo)blockHorseOut;
		if (!flag)
		{
			IHorseRaceAI horseRaceAI2 = _horseRaceAI;
			AroundHorse blockHorseOut2 = horseRaceAI2.GetBlockHorseOut();
			result = blockHorseOut2.info;
		}
		return result;
	}

	[SpecialName]
	public Dictionary<HorsePhase, float> get_BlockSideMaxContinueTimeByPhase()
	{
		return <BlockSideMaxContinueTimeByPhase>k__BackingField;
	}

	[SpecialName]
	protected void set_BlockSideMaxContinueTimeByPhase(Dictionary<HorsePhase, float> value)
	{
		<BlockSideMaxContinueTimeByPhase>k__BackingField = value;
	}

	private void InitBlockSideMaxContinueTimeByPhase()
	{
		//IL_0016: Expected Obj, but got I
		//IL_003a: Expected VT, but got Obj
		Dictionary<HorsePhase, float> dictionary = <BlockSideMaxContinueTimeByPhase>k__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B29F288]");
		object obj = 0;
		dictionary.Clear();
		HorsePhase[] array = new HorsePhase[4];
		RuntimeFieldHandle fldHandle = (RuntimeFieldHandle)obj;
		RuntimeHelpers.InitializeArray(array, fldHandle);
		int num = array.Length;
		if (num >= 1)
		{
			int num2 = 0;
			int num3;
			do
			{
				Dictionary<HorsePhase, float> dictionary2 = <BlockSideMaxContinueTimeByPhase>k__BackingField;
				HorsePhase key = array[num2];
				dictionary2.Add(key, 0f);
				num3 = array.Length;
				num2++;
			}
			while (num2 < num3);
		}
	}

	[SpecialName]
	public float get_VisibleDistance()
	{
		SkillModifierReceiver skillModifierReceiver = SkillModifierReceiver;
		float baseVisibleDistance = _baseVisibleDistance;
		float val = skillModifierReceiver.ApplyModifier(SkillModifierParam.VisibleDistance, baseVisibleDistance);
		return System.Math.Max(val, 0f);
	}

	public AroundHorse[] GetAroundHorses()
	{
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		return horseRaceAI.GetAroundHorses();
	}

	public float GetTargetSpeed()
	{
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		return horseRaceAI.GetTargetSpeed();
	}

	public float GetTargetSpeedWithSkill()
	{
		float targetSpeed = GetTargetSpeed();
		SkillModifierReceiver skillModifierReceiver = SkillModifierReceiver;
		return skillModifierReceiver.ApplyModifier(SkillModifierParam.CurrentSpeed, targetSpeed);
	}

	public float GetTargetLane()
	{
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		return horseRaceAI.GetTargetLane();
	}

	public void LotTemptation()
	{
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		horseRaceAI.LotTemptation();
	}

	[SpecialName]
	public abstract bool get_IsTemptation();

	[SpecialName]
	public abstract int get_TemptationCount();

	public bool IsOvertake()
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
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		nint num = (nint)horseRaceAI;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<StandaloneSimulator.IHorseRaceAI>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ X10_v7-8]");
			object obj4 = 0;
			if (obj4 == typeof(IHorseRaceAI))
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
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v154 @ X0_v3+8]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v111 @ X2_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public List<AroundHorse> GetOverTakeHorseList()
	{
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		return horseRaceAI.GetOverTakeHorse();
	}

	public abstract bool IsOrderInContinue(OrderInType type);

	public abstract bool IsOrderOutContinue(OrderOutType type);

	[SpecialName]
	public abstract bool get_IsLastSpurt();

	[SpecialName]
	public abstract float get_LastSpurtStartDistance();

	[SpecialName]
	public bool get_IsPositionKeep()
	{
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		return horseRaceAI.get_IsPositionKeep();
	}

	[SpecialName]
	public PositionKeepMode get_PositionKeepMode()
	{
		IHorseRaceAI horseRaceAI = _horseRaceAI;
		return horseRaceAI.get_PositionKeepMode();
	}

	[SpecialName]
	public int get_PositionKeepCount()
	{
		return <PositionKeepCount>k__BackingField;
	}

	[SpecialName]
	public void set_PositionKeepCount(int value)
	{
		<PositionKeepCount>k__BackingField = value;
	}

	[SpecialName]
	public RunningStyle get_RunningStyle()
	{
		HorseData horseData = _horseData;
		return horseData.get_RunningStyle();
	}

	[SpecialName]
	public RunningStyleEx get_RunningStyleEx()
	{
		HorseData horseData = _horseData;
		return horseData._runningStyleEx;
	}

	public bool IsFinished()
	{
		return _isFinished;
	}

	protected void CheckFinished()
	{
		//IL_0080: Invalid comparison between F4 and I4
		//IL_009c: Expected I, but got Obj
		//IL_00b7: Expected Obj, but got I
		//IL_00c7: Expected Obj, but got I
		if (!_isFinished && !_episodeRaceMode)
		{
			RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
			int courseDistanceWithRunUp = raceInfo.GetCourseDistanceWithRunUp();
			float distance = _distance;
			if (distance > (float)courseDistanceWithRunUp)
			{
				nint num = (nint)this;
				_isFinished = true;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ X8_v10 (Il2CppClass<Gallop.HorseRaceInfo>)+DE8]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ X8_v10 (Il2CppClass<Gallop.HorseRaceInfo>)+DF0]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v68 @ X2_v1 (should have been resolved before IL gen)");
			}
		}
	}

	protected virtual void OnFinish()
	{
	}

	public virtual void OnSkip()
	{
	}

	public void ResetDirtEnergy()
	{
		Array array = <DirtEnergy>k__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ X0_v1 (System.Array)+18]");
		int length = 0;
		Array.Clear(array, 0, length);
	}

	protected void UpdateMinSpeed()
	{
		if (_isFinished)
		{
			_minSpeed = 5f;
			return;
		}
		float num;
		if (<IsStartDash>k__BackingField)
		{
			RaceParamDefine raceParamDefine = <ParamDefine>k__BackingField;
			num = raceParamDefine.StartSpeed;
		}
		else
		{
			float raceDefaultMinSpeed = _raceDefaultMinSpeed;
			float guts = get_Guts();
			RaceParamDefine raceParamDefine2 = <ParamDefine>k__BackingField;
			SpeedParam speed = raceParamDefine2.Speed;
			float minSpeedGutsCoefSqrt = speed.MinSpeedGutsCoefSqrt;
			float minSpeedGutsCoef = speed.MinSpeedGutsCoef;
			float num2 = guts * minSpeedGutsCoefSqrt;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FSQRT not yet implemented.\"");
			float num3 = minSpeedGutsCoef * num2;
			num = (_minSpeed = raceDefaultMinSpeed + num3);
			IHorseRaceInfo blockHorseFront = GetBlockHorseFront();
			if (blockHorseFront == null)
			{
				return;
			}
			float minSpeed = _minSpeed;
			float minSpeed2 = blockHorseFront.get_MinSpeed();
			if (minSpeed < num)
			{
				num = minSpeed;
			}
		}
		_minSpeed = num;
	}

	[SpecialName]
	public abstract int get_FinishOrder();

	[SpecialName]
	public abstract void set_FinishOrder(int value);

	[SpecialName]
	public abstract float get_FinishTimeScaled();

	[SpecialName]
	public abstract void set_FinishTimeScaled(float value);

	[SpecialName]
	public abstract double get_FinishTimeScaledForFinishOrderCalc();

	[SpecialName]
	public abstract void set_FinishTimeScaledForFinishOrderCalc(double value);

	[SpecialName]
	public abstract float get_FinishTimeRaw();

	[SpecialName]
	public abstract void set_FinishTimeRaw(float value);

	[SpecialName]
	public abstract float get_FinishTimeDiffFromPrevHorse();

	[SpecialName]
	public abstract void set_FinishTimeDiffFromPrevHorse(float value);

	public float GetLastSpeed()
	{
		return _lastSpeed;
	}

	public void SetLastSpeed(float spd)
	{
		float minSpeed = _minSpeed;
		float num = default;
		if (minSpeed < num)
		{
		}
		_lastSpeed = minSpeed;
	}

	[SpecialName]
	public float get_LastSelfLaneMoveSpeedPerSec()
	{
		return _lastLaneMoveSpeed;
	}

	[SpecialName]
	public void set_LastSelfLaneMoveSpeedPerSec(float value)
	{
		float lastLaneMoveSpeed = System.Math.Max(value, 0f);
		_lastLaneMoveSpeed = lastLaneMoveSpeed;
	}

	[SpecialName]
	public float get_MotivationCoef()
	{
		HorseData horseData = _horseData;
		return horseData.get_MotivationCoef();
	}

	[SpecialName]
	public int get_RawSpeed()
	{
		HorseData horseData = _horseData;
		return horseData.get_RawSpeed();
	}

	[SpecialName]
	public float get_BaseSpeed()
	{
		HorseData horseData = _horseData;
		return horseData.get_BaseSpeed();
	}

	[SpecialName]
	public float get_Speed()
	{
		SkillModifierReceiver skillModifierReceiver = SkillModifierReceiver;
		float baseSpeedAdjusted = _baseSpeedAdjusted;
		float num = skillModifierReceiver.ApplyModifier(SkillModifierParam.Speed, baseSpeedAdjusted);
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		float result;
		if (raceInfo.IsUnlock(UnlockFlag.StaminaLimitBreakBuff))
		{
			result = System.Math.Max(num, 1f);
		}
		else
		{
			bool flag = (double)num < 1.0;
			result = 1f;
			if (!flag)
			{
				result = System.Math.Min(num, 2000f);
			}
		}
		return result;
	}

	[SpecialName]
	public int get_RawStamina()
	{
		HorseData horseData = _horseData;
		return horseData.get_RawStamina();
	}

	[SpecialName]
	public float get_BaseStamina()
	{
		HorseData horseData = _horseData;
		return horseData.get_BaseStamina();
	}

	[SpecialName]
	public float get_Stamina()
	{
		SkillModifierReceiver skillModifierReceiver = SkillModifierReceiver;
		float baseStaminaAdjusted = _baseStaminaAdjusted;
		float num = skillModifierReceiver.ApplyModifier(SkillModifierParam.Stamina, baseStaminaAdjusted);
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		float result;
		if (raceInfo.IsUnlock(UnlockFlag.StaminaLimitBreakBuff))
		{
			result = System.Math.Max(num, 1f);
		}
		else
		{
			bool flag = (double)num < 1.0;
			result = 1f;
			if (!flag)
			{
				result = System.Math.Min(num, 2000f);
			}
		}
		return result;
	}

	[SpecialName]
	public int get_RawPow()
	{
		HorseData horseData = _horseData;
		return horseData.get_RawPow();
	}

	[SpecialName]
	public float get_BasePow()
	{
		HorseData horseData = _horseData;
		return horseData.get_BasePow();
	}

	[SpecialName]
	public float get_Pow()
	{
		SkillModifierReceiver skillModifierReceiver = SkillModifierReceiver;
		float basePowAdjusted = _basePowAdjusted;
		float num = skillModifierReceiver.ApplyModifier(SkillModifierParam.Power, basePowAdjusted);
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		float result;
		if (raceInfo.IsUnlock(UnlockFlag.StaminaLimitBreakBuff))
		{
			result = System.Math.Max(num, 1f);
		}
		else
		{
			bool flag = (double)num < 1.0;
			result = 1f;
			if (!flag)
			{
				result = System.Math.Min(num, 2000f);
			}
		}
		return result;
	}

	[SpecialName]
	public int get_RawGuts()
	{
		HorseData horseData = _horseData;
		return horseData.get_RawGuts();
	}

	[SpecialName]
	public float get_BaseGuts()
	{
		HorseData horseData = _horseData;
		return horseData.get_BaseGuts();
	}

	[SpecialName]
	public float get_Guts()
	{
		SkillModifierReceiver skillModifierReceiver = SkillModifierReceiver;
		float baseGutsAdjusted = _baseGutsAdjusted;
		float num = skillModifierReceiver.ApplyModifier(SkillModifierParam.Guts, baseGutsAdjusted);
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		float result;
		if (raceInfo.IsUnlock(UnlockFlag.StaminaLimitBreakBuff))
		{
			result = System.Math.Max(num, 1f);
		}
		else
		{
			bool flag = (double)num < 1.0;
			result = 1f;
			if (!flag)
			{
				result = System.Math.Min(num, 2000f);
			}
		}
		return result;
	}

	[SpecialName]
	public int get_RawWiz()
	{
		HorseData horseData = _horseData;
		return horseData.get_RawWiz();
	}

	[SpecialName]
	public float get_BaseWiz()
	{
		HorseData horseData = _horseData;
		return horseData.get_BaseWiz();
	}

	[SpecialName]
	public float get_Wiz()
	{
		SkillModifierReceiver skillModifierReceiver = SkillModifierReceiver;
		float baseWizAdjusted = _baseWizAdjusted;
		float num = skillModifierReceiver.ApplyModifier(SkillModifierParam.Wiz, baseWizAdjusted);
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		float result;
		if (raceInfo.IsUnlock(UnlockFlag.StaminaLimitBreakBuff))
		{
			result = System.Math.Max(num, 1f);
		}
		else
		{
			bool flag = (double)num < 1.0;
			result = 1f;
			if (!flag)
			{
				result = System.Math.Min(num, 2000f);
			}
		}
		return result;
	}

	[SpecialName]
	public Motivation get_Motivation()
	{
		HorseData horseData = _horseData;
		return horseData.get_Motivation();
	}

	[SpecialName]
	public int get_GutsOrder()
	{
		return <GutsOrder>k__BackingField;
	}

	[SpecialName]
	public void set_GutsOrder(int value)
	{
		<GutsOrder>k__BackingField = value;
	}

	[SpecialName]
	public int get_WizOrder()
	{
		return <WizOrder>k__BackingField;
	}

	[SpecialName]
	public void set_WizOrder(int value)
	{
		<WizOrder>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsStartDash()
	{
		return <IsStartDash>k__BackingField;
	}

	[SpecialName]
	private void set_IsStartDash(bool value)
	{
		<IsStartDash>k__BackingField = value;
	}

	[SpecialName]
	public int[] get_WinSaddleIdArray()
	{
		HorseData horseData = _horseData;
		return horseData.get_WinSaddleIdArray();
	}

	[SpecialName]
	public bool get_IsUndefeated()
	{
		HorseData horseData = _horseData;
		return horseData.get_IsUndefeated();
	}

	[SpecialName]
	public List<int> get_WinRaceInstanceIdList()
	{
		HorseData horseData = _horseData;
		return horseData.get_WinRaceInstanceIdList();
	}

	public bool IsWinRace(int raceInstanceId)
	{
		HorseData horseData = _horseData;
		return horseData.IsWinRace(raceInstanceId);
	}

	[SpecialName]
	public int get_TeamId()
	{
		HorseData horseData = _horseData;
		return horseData.get_TeamId();
	}

	[SpecialName]
	public int get_TeamMemberId()
	{
		HorseData horseData = _horseData;
		return horseData.get_TeamMemberId();
	}

	[SpecialName]
	public bool get_IsTeamAce()
	{
		HorseData horseData = _horseData;
		return horseData.get_IsTeamAce();
	}

	public float GetDistance()
	{
		return _distance;
	}

	public void SetDistance(float distance)
	{
		float distance2 = System.Math.Max(distance, 0f);
		_distance = distance2;
	}

	[SpecialName]
	public LaneType get_Lane()
	{
		float laneDistance = _laneDistance;
		return StandaloneSimulator.RaceUtil.CalcLane(laneDistance);
	}

	[SpecialName]
	public LaneType get_LaneFromLaneMax()
	{
		float laneDistance = _laneDistance;
		return RaceUtil.CalcLaneFromLaneMax(laneDistance);
	}

	public float GetLaneDistance()
	{
		return _laneDistance;
	}

	public void SetLaneDistance(float lanePosition)
	{
		_laneDistance = lanePosition;
	}

	[SpecialName]
	public float get_LaneDistanceMin()
	{
		return <LaneDistanceMin>k__BackingField;
	}

	[SpecialName]
	public void set_LaneDistanceMin(float value)
	{
		<LaneDistanceMin>k__BackingField = value;
	}

	[SpecialName]
	public float get_LaneDistanceMax()
	{
		return <LaneDistanceMax>k__BackingField;
	}

	[SpecialName]
	public void set_LaneDistanceMax(float value)
	{
		<LaneDistanceMax>k__BackingField = value;
	}

	public float GetCurLaneMoveSpeed()
	{
		return _laneMoveSpeed;
	}

	public Vector3 GetLanePosition()
	{
		//IL_0024: Expected VT, but got F4
		//IL_0026: Expected VT, but got Obj
		float laneDistance = _laneDistance;
		float num = laneDistance * 1.0939269E+09f;
		_lanePosition = (Vector3)num;
		return (Vector3)this;
	}

	public void SetLaneOriginPosition(Vector3 lanePos)
	{
		_laneOriginPosition = lanePos;
	}

	public Vector3 GetLaneOriginPosition()
	{
		//IL_0002: Expected VT, but got Obj
		return (Vector3)this;
	}

	public void SetOverRunMode(bool isOverRun)
	{
		bool flag = <IsOverRun>k__BackingField;
		bool flag2 = !flag;
		bool flag3 = !flag2;
		if (flag3 != isOverRun)
		{
			<IsOverRun>k__BackingField = isOverRun;
			<OverRunTime>k__BackingField = 0f;
		}
	}

	[SpecialName]
	public bool get_IsCorner()
	{
		int num = <CurCorner>k__BackingField;
		bool flag = num == 0;
		return !flag;
	}

	[SpecialName]
	public int get_CurCorner()
	{
		return <CurCorner>k__BackingField;
	}

	[SpecialName]
	public void set_CurCorner(int value)
	{
		<CurCorner>k__BackingField = value;
	}

	[SpecialName]
	public float get_CornerEndDistance()
	{
		return <CornerEndDistance>k__BackingField;
	}

	[SpecialName]
	public void set_CornerEndDistance(float value)
	{
		<CornerEndDistance>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsCornerEventPassed()
	{
		return <IsCornerEventPassed>k__BackingField;
	}

	[SpecialName]
	public void set_IsCornerEventPassed(bool value)
	{
		<IsCornerEventPassed>k__BackingField = value;
	}

	[SpecialName]
	public StraightFrontType get_CurStraightFrontType()
	{
		return <CurStraightFrontType>k__BackingField;
	}

	[SpecialName]
	public void set_CurStraightFrontType(StraightFrontType value)
	{
		<CurStraightFrontType>k__BackingField = value;
	}

	[SpecialName]
	public int get_CurStraightTypeNumber()
	{
		return <CurStraightTypeNumber>k__BackingField;
	}

	[SpecialName]
	public void set_CurStraightTypeNumber(int value)
	{
		<CurStraightTypeNumber>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsStraightLast()
	{
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		bool flag;
		if (instance.get_IsExistLastStraightEvent())
		{
			flag = <IsLastStraightCourseEvent>k__BackingField;
		}
		else
		{
			if (!<IsStraight>k__BackingField)
			{
				return false;
			}
			flag = _finalCorner;
		}
		bool flag2 = !flag;
		return !flag2;
	}

	[SpecialName]
	public bool get_IsLastStraightCourseEvent()
	{
		return <IsLastStraightCourseEvent>k__BackingField;
	}

	[SpecialName]
	public void set_IsLastStraightCourseEvent(bool value)
	{
		<IsLastStraightCourseEvent>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsStraight()
	{
		return <IsStraight>k__BackingField;
	}

	[SpecialName]
	public void set_IsStraight(bool value)
	{
		<IsStraight>k__BackingField = value;
	}

	public abstract float GetCurveRotZ();

	public abstract float GetRotY();

	public abstract float GetRotZ();

	[SpecialName]
	public bool get_IsClog()
	{
		return <IsClog>k__BackingField;
	}

	[SpecialName]
	protected void set_IsClog(bool value)
	{
		<IsClog>k__BackingField = value;
	}

	public abstract void SetCurveRotZ(float courseBankAngleZ, float deltaTime);

	private void _InitActivateSkillCountByPhase()
	{
		//IL_0016: Expected Obj, but got I
		//IL_003a: Expected VT, but got Obj
		Dictionary<HorsePhase, int> activateSkillCountByPhase = _activateSkillCountByPhase;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B29F288]");
		object obj = 0;
		activateSkillCountByPhase.Clear();
		HorsePhase[] array = new HorsePhase[4];
		RuntimeFieldHandle fldHandle = (RuntimeFieldHandle)obj;
		RuntimeHelpers.InitializeArray(array, fldHandle);
		int num = array.Length;
		if (num >= 1)
		{
			int num2 = 0;
			int num3;
			do
			{
				Dictionary<HorsePhase, int> activateSkillCountByPhase2 = _activateSkillCountByPhase;
				HorsePhase key = array[num2];
				activateSkillCountByPhase2.Add(key, 0);
				num3 = array.Length;
				num2++;
			}
			while (num2 < num3);
		}
	}

	public int GetActivateSkillCountByPhase(HorsePhase phase)
	{
		Dictionary<HorsePhase, int> activateSkillCountByPhase = _activateSkillCountByPhase;
		if (activateSkillCountByPhase.TryGetValue(phase, out var value))
		{
			return value;
		}
		return 0;
	}

	public int[] GetActivateSkillCountByRarityArray()
	{
		return _activateSkillCountByRarity;
	}

	public float ApplyModifier(SkillModifierParam type, float value)
	{
		SkillModifierReceiver skillModifierReceiver = SkillModifierReceiver;
		return skillModifierReceiver.ApplyModifier(type, value);
	}

	public bool ApplyModifier(SkillModifierParam type, bool value)
	{
		SkillModifierReceiver skillModifierReceiver = SkillModifierReceiver;
		return skillModifierReceiver.ApplyModifier(type, value);
	}

	public float ApplyOneTimeSkillModifier(SkillModifierParam type, float value)
	{
		SkillModifierReceiver skillModifierReceiver = SkillModifierReceiver;
		return skillModifierReceiver.ApplyOneTimeSkillModifier(type, value);
	}

	private void AddSkills()
	{
		HorseData horseData = _horseData;
		SkillData[] skillDataArray = horseData.get_SkillDataArray();
		if (skillDataArray != null)
		{
			HorseData horseData2 = _horseData;
			SkillData[] skillDataArray2 = horseData2.get_SkillDataArray();
			int num = skillDataArray2.Length;
			if (num >= 1)
			{
				int num2 = 0;
				int num3;
				do
				{
					SkillData skillData = skillDataArray2[num2];
					int skill_id = skillData.skill_id;
					int level = skillData.level;
					_AddSkillOne(skill_id, level);
					num3 = skillDataArray2.Length;
					num2++;
				}
				while (num2 < num3);
			}
		}
		SkillManager skillManager = _skillManager;
		skillManager.CreateSkillArray();
	}

	private void _AddSkillOne(int skillId, int level)
	{
		SkillBuildInfo skillBuildInfo = default;
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterSkillData masterSkillData = instance.<masterSkillData>k__BackingField;
		global::SkillData skillData = masterSkillData.Get(skillId);
		if (skillData != null)
		{
			skillBuildInfo = new SkillBuildInfo(skillData, level);
			SkillManager skillManager = _skillManager;
			skillManager.AddSkill(ref skillBuildInfo);
		}
	}

	public void ClearSkills()
	{
		SkillManager skillManager = _skillManager;
		skillManager.ClearSkills();
	}

	public void UpdateSkillFirstGroup(float elapsedTime)
	{
		//IL_0053: Expected I, but got Obj
		//IL_0063: Expected Obj, but got I
		//IL_0073: Expected Obj, but got I
		SkillManager skillManager = _skillManager;
		if (skillManager == null || _isFinished)
		{
			return;
		}
		nint num = (nint)skillManager;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ X8_v4 (Il2CppClass<Gallop.SkillManager>)+188]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ X8_v4 (Il2CppClass<Gallop.SkillManager>)+190]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v9 @ X2_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void UpdateSkillSecondGroup(float elapsedTime)
	{
		//IL_0053: Expected I, but got Obj
		//IL_0063: Expected Obj, but got I
		//IL_0073: Expected Obj, but got I
		SkillManager skillManager = _skillManager;
		if (skillManager == null || _isFinished)
		{
			return;
		}
		nint num = (nint)skillManager;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ X8_v4 (Il2CppClass<Gallop.SkillManager>)+198]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ X8_v4 (Il2CppClass<Gallop.SkillManager>)+1A0]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v9 @ X2_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public SkillBase GetSkill(int skillID)
	{
		SkillManager skillManager = _skillManager;
		return skillManager.GetSkill(skillID);
	}

	public SkillBase[] GetSkills()
	{
		SkillManager skillManager = _skillManager;
		return skillManager._skillArray;
	}

	public List<int> GetUsedSkillIdList()
	{
		SkillManager skillManager = _skillManager;
		return skillManager._usedSkillIdList;
	}

	public virtual void ForceStartSetMotion(bool enable)
	{
	}

	[SpecialName]
	public bool get_IsCompeteFight()
	{
		return <IsCompeteFight>k__BackingField;
	}

	[SpecialName]
	public void set_IsCompeteFight(bool value)
	{
		<IsCompeteFight>k__BackingField = value;
	}

	[SpecialName]
	public int get_CompeteFightCount()
	{
		return <CompeteFightCount>k__BackingField;
	}

	[SpecialName]
	public void set_CompeteFightCount(int value)
	{
		<CompeteFightCount>k__BackingField = value;
	}

	[SpecialName]
	public int get_CompeteFightGroup()
	{
		return <CompeteFightGroup>k__BackingField;
	}

	[SpecialName]
	public void set_CompeteFightGroup(int value)
	{
		<CompeteFightGroup>k__BackingField = value;
	}

	[SpecialName]
	public List<AroundHorse> get_CompeteFightNearList()
	{
		return <CompeteFightNearList>k__BackingField;
	}

	[SpecialName]
	public bool get_IsCompeteTop()
	{
		return <IsCompeteTop>k__BackingField;
	}

	[SpecialName]
	public void set_IsCompeteTop(bool value)
	{
		<IsCompeteTop>k__BackingField = value;
	}

	[SpecialName]
	public int get_CompeteTopCount()
	{
		return <CompeteTopCount>k__BackingField;
	}

	[SpecialName]
	public void set_CompeteTopCount(int value)
	{
		<CompeteTopCount>k__BackingField = value;
	}

	[SpecialName]
	public float get_CompeteTopRemainTime()
	{
		return <CompeteTopRemainTime>k__BackingField;
	}

	[SpecialName]
	public void set_CompeteTopRemainTime(float value)
	{
		<CompeteTopRemainTime>k__BackingField = value;
	}

	[SpecialName]
	public int get_CompeteTopGroup()
	{
		return <CompeteTopGroup>k__BackingField;
	}

	[SpecialName]
	public void set_CompeteTopGroup(int value)
	{
		<CompeteTopGroup>k__BackingField = value;
	}

	public abstract void Release();

	public virtual void UpdateForceGoal(float deltaTime)
	{
	}
}

