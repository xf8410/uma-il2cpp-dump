public abstract class HorseRaceAIBase : IHorseRaceAI
{
	private const float AFTER_GOAL_SPEED_DOWN_TIME = 1f;

	private const float DOWN_SLOPE_CHECK_SEC = 1f;

	protected IHorseRaceInfo _ownerHorse;

	private float _targetSpeed;

	private float _targetLane;

	private float _afterGoalTime;

	protected AroundHorse[] _aroundHorses;

	protected AroundHorse _blockHorse;

	protected AroundHorse _blockHorseIn;

	protected AroundHorse _blockHorseOut;

	private bool _isAroundHorseInitialized;

	private float <InLaneSpace>k__BackingField;

	private float <OutLaneSpace>k__BackingField;

	private float _overTakeCoolDownTime;

	private bool <IsDownSlopeAccelMode>k__BackingField;

	private float _downSlopeAccelCheckSec;

	protected RaceParamDefine _paramDefine;

	private float <SlopeUpSpeed>k__BackingField;

	private int <CongestionCount>k__BackingField;

	private IHorsePositionKeepCalculator _positionKeepCalc;

	private IHorseTemptationCalculator _temptationCalc;

	private HorseOvertakeTargetCalculator _overtakeCalc;

	private IHorseTargetLaneCalculator _curLaneCalc;

	private IHorseTargetLaneCalculator _targetLaneCalcRace;

	private IHorseTargetLaneCalculator _targetLaneCalcOverRun;

	protected IHorseBaseTargetSpeedCalculator _baseTargetSpeedCalc;

	private IHorseTargetSpeedCalculator _targetSpeedCalcRace;

	private IHorseTargetSpeedCalculator _targetSpeedCalcOverRun;

	private IHorseVisibleCalculator _visibleCalculator;

	private IHorseConservePowerCalculator _conservePowerCalculator;

	private IHorseStaminaLimitBreakBuffCalculator _staminaLimitBreakBuffCalculator;

	private IHorseWizLimitBreakBuffCalculator _wizLimitBreakBuffCalculator;

	private IHorseConsumeStaminaCalculator _competeBeforeSpurtCalculator;

	private IHorseConsumeStaminaCalculator _secureLeadCalculator;

	private float <ExtraTargetSpeed>k__BackingField;

	private float <ExtraTotalSpeed>k__BackingField;

	private bool <IsForceSpeedDownByLane>k__BackingField;

	private bool <IsReqCalcLastSpurt>k__BackingField;

	private bool <IsForceInMoveEnable>k__BackingField;

	[SpecialName]
	protected float get_OwnerDistance()
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		return ownerHorse.GetDistance();
	}

	[SpecialName]
	protected float get_OwnerLane()
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		return ownerHorse.GetLaneDistance();
	}

	[SpecialName]
	protected RunningStyle get_OwnerRunningStyle()
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		return ownerHorse.get_RunningStyle();
	}

	[SpecialName]
	protected RunningStyleEx get_OwnerRunningStyleEx()
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		return ownerHorse.get_RunningStyleEx();
	}

	[SpecialName]
	protected HorsePhase get_OwnerPhase()
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		return ownerHorse.GetPhase();
	}

	[SpecialName]
	public AroundHorse[] get_VisibleHorses()
	{
		IHorseVisibleCalculator visibleCalculator = _visibleCalculator;
		return visibleCalculator.get_VisibleHorses();
	}

	[SpecialName]
	public int get_VisibleHorseCount()
	{
		IHorseVisibleCalculator visibleCalculator = _visibleCalculator;
		return visibleCalculator.get_VisibleHorseCount();
	}

	[SpecialName]
	public abstract AroundHorse[] get_NearHorses();

	[SpecialName]
	public abstract void set_NearHorses(AroundHorse[] value);

	[SpecialName]
	public abstract int get_NearHorseCount();

	[SpecialName]
	public abstract void set_NearHorseCount(int value);

	[SpecialName]
	public float get_InLaneSpace()
	{
		return <InLaneSpace>k__BackingField;
	}

	[SpecialName]
	private void set_InLaneSpace(float value)
	{
		<InLaneSpace>k__BackingField = value;
	}

	[SpecialName]
	public float get_OutLaneSpace()
	{
		return <OutLaneSpace>k__BackingField;
	}

	[SpecialName]
	private void set_OutLaneSpace(float value)
	{
		<OutLaneSpace>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsEnableInMove()
	{
		//IL_00ad: Invalid comparison between Obj and F4
		AroundHorse blockHorseIn = _blockHorseIn;
		if (blockHorseIn == null)
		{
			IHorseRaceInfo ownerHorse = _ownerHorse;
			float laneDistance = ownerHorse.GetLaneDistance();
			IHorseRaceInfo ownerHorse2 = _ownerHorse;
			float laneDistanceMin = ownerHorse2.get_LaneDistanceMin();
			object obj = default;
			float num = (float)obj + 0.0001f;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num))
			{
				return true;
			}
		}
		return false;
	}

	[SpecialName]
	public bool get_IsEnableOutMove()
	{
		AroundHorse blockHorseOut = _blockHorseOut;
		if (blockHorseOut == null)
		{
			IHorseRaceInfo ownerHorse = _ownerHorse;
			float laneDistance = ownerHorse.GetLaneDistance();
			IHorseRaceInfo ownerHorse2 = _ownerHorse;
			float laneDistanceMax = ownerHorse2.get_LaneDistanceMax();
			object obj = default;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
			{
				return true;
			}
		}
		return false;
	}

	[SpecialName]
	public bool get_IsDownSlopeAccelMode()
	{
		return <IsDownSlopeAccelMode>k__BackingField;
	}

	[SpecialName]
	private void set_IsDownSlopeAccelMode(bool value)
	{
		<IsDownSlopeAccelMode>k__BackingField = value;
	}

	[SpecialName]
	public float get_SlopeUpSpeed()
	{
		return <SlopeUpSpeed>k__BackingField;
	}

	[SpecialName]
	public void set_SlopeUpSpeed(float value)
	{
		<SlopeUpSpeed>k__BackingField = value;
	}

	[SpecialName]
	public int get_CongestionCount()
	{
		return <CongestionCount>k__BackingField;
	}

	[SpecialName]
	private void set_CongestionCount(int value)
	{
		<CongestionCount>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsCongestion()
	{
		RaceParamDefine paramDefine = _paramDefine;
		int num = <CongestionCount>k__BackingField;
		int congestionHorseCntThreshold = paramDefine.CongestionHorseCntThreshold;
		int num2 = num - congestionHorseCntThreshold;
		bool flag = num2 < 0;
		int num3 = num ^ congestionHorseCntThreshold;
		int num4 = num ^ num2;
		int num5 = num3 & num4;
		bool flag2 = num5 < 0;
		return flag == flag2;
	}

	[SpecialName]
	public PositionKeepMode get_PositionKeepMode()
	{
		IHorsePositionKeepCalculator positionKeepCalc = _positionKeepCalc;
		return positionKeepCalc.get_PositionKeepMode();
	}

	[SpecialName]
	public bool get_IsPositionKeepSection()
	{
		IHorsePositionKeepCalculator positionKeepCalc = _positionKeepCalc;
		return positionKeepCalc.get_IsPositionKeepSection();
	}

	[SpecialName]
	public bool get_IsPositionKeep()
	{
		IHorsePositionKeepCalculator positionKeepCalc = _positionKeepCalc;
		return positionKeepCalc.get_IsPositionKeep();
	}

	[SpecialName]
	public float get_PositionKeepBaseTargetSpeedMultiply()
	{
		IHorsePositionKeepCalculator positionKeepCalc = _positionKeepCalc;
		return positionKeepCalc.get_BaseTargetSpeedMultiply();
	}

	[SpecialName]
	public bool get_IsTemptation()
	{
		IHorseTemptationCalculator temptationCalc = _temptationCalc;
		return temptationCalc.get_IsTemptation();
	}

	[SpecialName]
	public TemptationMode get_TemptationMode()
	{
		IHorseTemptationCalculator temptationCalc = _temptationCalc;
		return temptationCalc.get_Mode();
	}

	[SpecialName]
	public int get_TemptationCount()
	{
		IHorseTemptationCalculator temptationCalc = _temptationCalc;
		return temptationCalc.get_TemptationCount();
	}

	[SpecialName]
	public bool get_IsTemptationStartEnable()
	{
		IHorseTemptationCalculator temptationCalc = _temptationCalc;
		return temptationCalc.get_IsTemptationStartEnable();
	}

	[SpecialName]
	public float get_ExtraTargetSpeed()
	{
		return <ExtraTargetSpeed>k__BackingField;
	}

	[SpecialName]
	public void set_ExtraTargetSpeed(float value)
	{
		<ExtraTargetSpeed>k__BackingField = value;
	}

	[SpecialName]
	public float get_ExtraTotalSpeed()
	{
		return <ExtraTotalSpeed>k__BackingField;
	}

	[SpecialName]
	public void set_ExtraTotalSpeed(float value)
	{
		<ExtraTotalSpeed>k__BackingField = value;
	}

	public HorseRaceAIBase()
	{
		<IsForceInMoveEnable>k__BackingField = false;
	}

	public virtual void Init(IHorseRaceInfo owner, IHorseRaceInfo[] horses, System.Action onTemptationStart, IHorsePaseMakerCalculator paseMakerCalculator)
	{
		_ownerHorse = owner;
		RaceParamDefine paramDefine = owner.get_ParamDefine();
		_paramDefine = paramDefine;
		int num = horses.Length;
		int num2 = num - 1;
		AroundHorse[] array = (_aroundHorses = new AroundHorse[num2]);
		int num3 = horses.Length;
		if (num3 >= 1)
		{
			int num4 = 0;
			int num5 = 0;
			AroundHorse[] array2 = array;
			do
			{
				IHorseRaceInfo ownerHorse = _ownerHorse;
				IHorseRaceInfo horseRaceInfo = horses[num5];
				if (ownerHorse != horseRaceInfo)
				{
					AroundHorse aroundHorse = new AroundHorse();
					if (aroundHorse != null)
					{
					}
					array2[num4] = aroundHorse;
					array2 = _aroundHorses;
					num3 = horses.Length;
					AroundHorse aroundHorse2 = array2[num4];
					IHorseRaceInfo info = horses[num5];
					num4++;
					aroundHorse2.info = info;
				}
				num5++;
			}
			while (num5 < num3);
		}
		IHorsePositionKeepCalculator positionKeepCalc = CreatePositionKeepCalculator(paseMakerCalculator);
		_positionKeepCalc = positionKeepCalc;
		IHorseTemptationCalculator temptationCalc = CreateTemptationCalculator(onTemptationStart);
		_temptationCalc = temptationCalc;
		HorseOvertakeTargetCalculator overtakeCalc = CreateOvertakeCalculator();
		_overtakeCalc = overtakeCalc;
		IHorseTargetLaneCalculator targetLaneCalcRace = CreateTargetLaneCalculator();
		_targetLaneCalcRace = targetLaneCalcRace;
		IHorseTargetSpeedCalculator targetSpeedCalcRace = ((HorseRaceAIBase)(_targetLaneCalcOverRun = CreateTargetLaneCalculatorOverRun())).CreateTargetSpeedCalculator();
		_targetSpeedCalcRace = targetSpeedCalcRace;
		IHorseTargetSpeedCalculator targetSpeedCalcOverRun = CreateTargetSpeedCalculatorOverRun();
		_targetSpeedCalcOverRun = targetSpeedCalcOverRun;
		IHorseVisibleCalculator visibleCalculator = CreateVisibleCalculator();
		_visibleCalculator = visibleCalculator;
		IHorseBaseTargetSpeedCalculator baseTargetSpeedCalc = CreateBaseTargetSpeedCalculator();
		_baseTargetSpeedCalc = baseTargetSpeedCalc;
		HorseConservePowerCalculatorNull conservePowerCalculator = new HorseConservePowerCalculatorNull();
		_conservePowerCalculator = conservePowerCalculator;
		HorseStaminaLimitBreakBuffCalculatorNull staminaLimitBreakBuffCalculator = new HorseStaminaLimitBreakBuffCalculatorNull();
		_staminaLimitBreakBuffCalculator = staminaLimitBreakBuffCalculator;
		IHorseConsumeStaminaCalculator competeBeforeSpurtCalculator = CreateCompeteBeforeSpurtCalculator();
		_competeBeforeSpurtCalculator = competeBeforeSpurtCalculator;
		IHorseConsumeStaminaCalculator secureLeadCalculator = CreateSecureLeadCalculator();
		IHorseRaceInfo ownerHorse2 = _ownerHorse;
		_secureLeadCalculator = secureLeadCalculator;
		float lastSpeed = ownerHorse2.GetLastSpeed();
		IHorseRaceInfo ownerHorse3 = _ownerHorse;
		float num6 = default;
		_targetSpeed = num6;
		float laneDistance = ownerHorse3.GetLaneDistance();
		IHorseTargetLaneCalculator targetLaneCalcRace2 = _targetLaneCalcRace;
		_targetLane = num6;
		_curLaneCalc = targetLaneCalcRace2;
	}

	public void Release()
	{
		_aroundHorses = null;
		_temptationCalc = null;
		_overtakeCalc = null;
		_positionKeepCalc = null;
		_targetLaneCalcRace = null;
		_baseTargetSpeedCalc = null;
		_targetSpeedCalcOverRun = null;
		_conservePowerCalculator = null;
	}

	public void LotTemptation()
	{
		IHorseTemptationCalculator temptationCalc = _temptationCalc;
		temptationCalc.LotTemptationStartEnable();
	}

	protected abstract IHorsePositionKeepCalculator CreatePositionKeepCalculator(IHorsePaseMakerCalculator paseMakerCalculator);

	protected abstract IHorseTemptationCalculator CreateTemptationCalculator(System.Action onTemptationStart);

	private HorseOvertakeTargetCalculator CreateOvertakeCalculator()
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		RaceParamDefine paramDefine = _paramDefine;
		return new HorseOvertakeTargetCalculator(ownerHorse, this, paramDefine);
	}

	protected abstract IHorseTargetLaneCalculator CreateTargetLaneCalculator();

	protected abstract IHorseTargetLaneCalculator CreateTargetLaneCalculatorOverRun();

	private IHorseTargetSpeedCalculator CreateTargetSpeedCalculator()
	{
		return new HorseTargetSpeedCalculatorNull();
	}

	protected abstract IHorseTargetSpeedCalculator CreateTargetSpeedCalculatorOverRun();

	protected abstract IHorseVisibleCalculator CreateVisibleCalculator();

	protected abstract IHorseBaseTargetSpeedCalculator CreateBaseTargetSpeedCalculator();

	protected abstract IHorseConservePowerCalculator CreateConservePowerCalculator();

	protected abstract IHorseStaminaLimitBreakBuffCalculator CreateStaminaLimitBreakBuffCalculator();

	protected abstract IHorseWizLimitBreakBuffCalculator CreateWizLimitBreakBuffCalculator();

	protected abstract IHorseConsumeStaminaCalculator CreateCompeteBeforeSpurtCalculator();

	protected abstract IHorseConsumeStaminaCalculator CreateSecureLeadCalculator();

	public abstract void Update(float elapsedTime);

	public void UpdateAfterGoalTime(float deltaTime)
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		if (ownerHorse.IsFinished())
		{
			float afterGoalTime = _afterGoalTime;
			float num = (_afterGoalTime = afterGoalTime + deltaTime);
			if ((double)afterGoalTime < 1.0 && !((double)num < 1.0))
			{
				IHorseTargetLaneCalculator targetLaneCalcOverRun = _targetLaneCalcOverRun;
				_curLaneCalc = targetLaneCalcOverRun;
			}
		}
	}

	[SpecialName]
	public bool get_IsOverRunSpeedDownMode()
	{
		//IL_0027: Invalid comparison between F4 and I4
		//IL_003f: Expected Obj, but got F8
		//IL_004c: Expected Obj, but got F4
		float afterGoalTime = _afterGoalTime;
		float num = afterGoalTime - 1f;
		bool flag = num < 0f;
		object obj = (double)afterGoalTime ^ 1.0;
		object obj2 = afterGoalTime ^ num;
		object obj3 = obj & obj2;
		bool flag2 = (nint)obj3 < 0;
		return flag == flag2;
	}

	protected abstract void UpdateSurrounded();

	[SpecialName]
	public abstract bool get_IsSurrounded();

	public void UpdateAroundHorsesParam(float deltaTime)
	{
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Expected Obj, but got Unknown
		//IL_06eb: Expected Obj, but got I4
		//IL_06fb: Expected Obj, but got I
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_00b0: Expected I, but got Obj
		//IL_00c0: Expected Obj, but got I
		//IL_0722: Expected Obj, but got I
		//IL_00ed: Expected Obj, but got I
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_0153: Expected I, but got Obj
		//IL_0163: Expected Obj, but got I
		//IL_0770: Expected Obj, but got I
		//IL_0190: Expected Obj, but got I
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected Obj, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_01f6: Expected I, but got Obj
		//IL_0206: Expected Obj, but got I
		//IL_07be: Expected Obj, but got I
		//IL_0233: Expected Obj, but got I
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Expected Obj, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected Obj, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected Obj, but got Unknown
		//IL_0816: Expected Obj, but got I
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Expected Obj, but got Unknown
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Expected Obj, but got Unknown
		//IL_06ad: Expected I, but got Obj
		//IL_06bd: Expected Obj, but got I
		//IL_06cd: Expected Obj, but got I
		//IL_08cf: Invalid comparison between F4 and I4
		//IL_0933: Invalid comparison between F4 and I4
		//IL_0997: Invalid comparison between F4 and I4
		//IL_03f1: Expected I4, but got F4
		//IL_043b: Invalid comparison between F4 and I4
		//IL_044a: Invalid comparison between F4 and I4
		//IL_045d: Expected Obj, but got F4
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Expected Obj, but got Unknown
		//IL_049f: Expected Obj, but got I4
		//IL_0628: Invalid comparison between F4 and I4
		//IL_0646: Expected Obj, but got I4
		//IL_051c: Invalid comparison between F4 and I4
		//IL_0581: Invalid comparison between F4 and I4
		//IL_066a: Invalid comparison between F4 and I4
		while (true)
		{
			object obj = this + 48;
			obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ X22_v2-20]");
			IHorseRaceInfo horseRaceInfo = (IHorseRaceInfo)0;
			_ = 1;
			_ = 0;
			_ = 0;
			nint num = (nint)horseRaceInfo;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ X8_v7 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
			object obj2 = 0;
			if (obj2 == null)
			{
				goto IL_0099;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ X8_v7 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
			object obj3 = 0;
			object obj4 = obj3 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v430 @ X10_v50-8]");
				object obj5 = 0;
				if (obj5 == typeof(IHorseRaceInfo))
				{
					break;
				}
				obj2--;
				obj4 += 16;
				if ((nint)obj2 != 1)
				{
					continue;
				}
				goto IL_0099;
			}
			goto IL_0744;
			IL_0282:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
			goto IL_0838;
			IL_0838:
			IHorseRaceInfo ownerHorse;
			float laneDistanceMax = ownerHorse.get_LaneDistanceMax();
			float num2 = (<OutLaneSpace>k__BackingField = deltaTime - deltaTime);
			ClearVisible();
			ClearNearHorse();
			IHorseRaceInfo ownerHorse2 = _ownerHorse;
			<CongestionCount>k__BackingField = 0;
			RaceParamDefine paramDefine = _paramDefine;
			float visibleDistance = ownerHorse2.get_VisibleDistance();
			AroundHorse[] aroundHorses = _aroundHorses;
			float num3 = num2;
			int num4 = 2139095039;
			int num5 = 0;
			while (true)
			{
				int num6 = aroundHorses.Length;
				if (num5 >= num6)
				{
					break;
				}
				AroundHorse aroundHorse = aroundHorses[num5];
				IHorseRaceInfo info = aroundHorse.info;
				float distance = info.GetDistance();
				float num7 = num3 - deltaTime;
				float distanceGapAbs = 0f - num7;
				if (!(num7 < 0f))
				{
					distanceGapAbs = num7;
				}
				aroundHorse.distanceGap = num7;
				aroundHorse.distanceGapAbs = distanceGapAbs;
				float laneDistance = info.GetLaneDistance();
				float num8 = num7 - deltaTime;
				float laneGapAbs = 0f - num8;
				if (!(num8 < 0f))
				{
					laneGapAbs = num8;
				}
				aroundHorse.laneGap = num8;
				aroundHorse.laneGapAbs = laneGapAbs;
				float lastSpeed = info.GetLastSpeed();
				float num9 = deltaTime - num8;
				float speedGapAbs = 0f - num9;
				if (!(num9 < 0f))
				{
					speedGapAbs = num9;
				}
				aroundHorse.speedGap = num9;
				aroundHorse.speedGapAbs = speedGapAbs;
				_CheckNearHorse(aroundHorse);
				CheckCompeteFightNear(deltaTime, aroundHorse);
				RaceParamDefine paramDefine2 = _paramDefine;
				BlockParam block = paramDefine2.Block;
				float sideBlockDistanceGap = block.SideBlockDistanceGap;
				num3 = aroundHorse.distanceGap;
				float num10 = 0f - sideBlockDistanceGap;
				if (num3 < num10)
				{
					aroundHorse.isBack = true;
				}
				else
				{
					float laneGapAbs2 = aroundHorse.laneGapAbs;
					aroundHorse.isBack = false;
					if (_CheckFrontBlock(num3, laneGapAbs2))
					{
						int num11 = (int)aroundHorse.distanceGap;
						if (num11 < num4)
						{
							obj = aroundHorse;
							num4 = num11;
						}
					}
					float distanceGapAbs2 = aroundHorse.distanceGapAbs;
					float laneGapAbs3 = aroundHorse.laneGapAbs;
					if (_CheckSideBlock(distanceGapAbs2, laneGapAbs3))
					{
						float laneGap = aroundHorse.laneGap;
						bool flag = laneGap < 0f;
						bool flag2 = laneGap == 0f;
						object obj6 = laneGap ^ laneGap;
						object obj7 = laneGap & obj6;
						bool flag3 = (nint)obj7 < 0;
						bool flag4 = flag == flag3;
						bool flag5 = !flag2;
						object obj8 = flag4 & flag5;
						object obj9 = ~obj8;
						if (obj9 != null)
						{
						}
					}
					RaceParamDefine paramDefine3 = _paramDefine;
					BlockParam block2 = paramDefine3.Block;
					float distanceGapAbs3 = aroundHorse.distanceGapAbs;
					float sideBlockDistanceGap2 = block2.SideBlockDistanceGap;
					if (distanceGapAbs3 < sideBlockDistanceGap2)
					{
						float laneGap2 = aroundHorse.laneGap;
						if (laneGap2 < 0f)
						{
							float num12 = <InLaneSpace>k__BackingField;
							float laneGapAbs4 = aroundHorse.laneGapAbs;
							if (num12 > laneGapAbs4)
							{
								<InLaneSpace>k__BackingField = laneGapAbs4;
							}
						}
						else if (laneGap2 > 0f)
						{
							float num13 = <OutLaneSpace>k__BackingField;
							float laneGapAbs5 = aroundHorse.laneGapAbs;
							if (num13 > laneGapAbs5)
							{
								<OutLaneSpace>k__BackingField = laneGapAbs5;
							}
						}
					}
					float laneGapAbs6 = aroundHorse.laneGapAbs;
					num10 = paramDefine.CongestionLaneGapAbs;
					bool flag6 = laneGapAbs6 < num10;
					bool flag7 = !flag6;
					float num14 = laneGapAbs6 - num10;
					bool flag8 = num14 == 0f;
					bool flag9 = !flag8;
					object obj10 = flag7 & flag9;
					if (obj10 == null)
					{
						float distanceGap = aroundHorse.distanceGap;
						if (distanceGap > 0f)
						{
							int num15 = <CongestionCount>k__BackingField;
							int num16 = num15 + 1;
							<CongestionCount>k__BackingField = num16;
						}
					}
					CheckVisible(num2, aroundHorse);
					num3 = num2;
				}
				aroundHorses = _aroundHorses;
				num5++;
			}
			nint num17 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v399 @ X8_v5 (Il2CppClass<Gallop.HorseRaceAIBase>)+758]");
			object obj11 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v399 @ X8_v5 (Il2CppClass<Gallop.HorseRaceAIBase>)+760]");
			object obj12 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v405 @ X2_v2 (should have been resolved before IL gen)");
			continue;
			IL_0099:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
			goto IL_0744;
			IL_0744:
			float lastSpeed2 = horseRaceInfo.GetLastSpeed();
			IHorseRaceInfo ownerHorse3 = _ownerHorse;
			nint num18 = (nint)ownerHorse3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v490 @ X8_v10 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
			object obj13 = 0;
			if (obj13 == null)
			{
				goto IL_013c;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v490 @ X8_v10 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
			object obj14 = 0;
			object obj15 = obj14 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v533 @ X10_v45-8]");
				object obj16 = 0;
				if (obj16 == typeof(IHorseRaceInfo))
				{
					break;
				}
				obj13--;
				obj15 += 16;
				if ((nint)obj13 != 1)
				{
					continue;
				}
				goto IL_013c;
			}
			goto IL_0792;
			IL_01df:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
			goto IL_07e0;
			IL_07e0:
			IHorseRaceInfo ownerHorse4;
			float laneDistance2 = ownerHorse4.GetLaneDistance();
			ownerHorse = _ownerHorse;
			<InLaneSpace>k__BackingField = deltaTime;
			nint num19 = (nint)ownerHorse;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v616 @ X8_v16 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
			object obj17 = 0;
			if (obj17 == null)
			{
				goto IL_0282;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v616 @ X8_v16 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
			object obj18 = 0;
			object obj19 = obj18 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v659 @ X10_v35-8]");
				object obj20 = 0;
				if (obj20 != typeof(IHorseRaceInfo))
				{
					obj17--;
					obj19 += 16;
					if ((nint)obj17 != 1)
					{
						continue;
					}
					goto IL_0282;
				}
				break;
			}
			goto IL_0838;
			IL_013c:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
			goto IL_0792;
			IL_0792:
			float distance2 = ownerHorse3.GetDistance();
			ownerHorse4 = _ownerHorse;
			nint num20 = (nint)ownerHorse4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v553 @ X8_v13 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
			object obj21 = 0;
			if (obj21 == null)
			{
				goto IL_01df;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v553 @ X8_v13 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
			object obj22 = 0;
			object obj23 = obj22 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v596 @ X10_v40-8]");
				object obj24 = 0;
				if (obj24 == typeof(IHorseRaceInfo))
				{
					break;
				}
				obj21--;
				obj23 += 16;
				if ((nint)obj21 != 1)
				{
					continue;
				}
				goto IL_01df;
			}
			goto IL_07e0;
		}
	}

	private bool _CheckFrontBlock(float distanceGap, float laneGapAbs)
	{
		//IL_0009: Invalid comparison between F4 and I4
		//IL_00d4: Invalid comparison between F4 and I4
		if (distanceGap > 0f)
		{
			RaceParamDefine paramDefine = _paramDefine;
			BlockParam block = paramDefine.Block;
			float frontBlockDistanceGap = block.FrontBlockDistanceGap;
			if (frontBlockDistanceGap > distanceGap)
			{
				float num = distanceGap / frontBlockDistanceGap;
				float frontBlockLaneGap = block.FrontBlockLaneGap;
				float num2 = num * -0.6f;
				float num3 = num2 + 1f;
				float num4 = num3 * frontBlockLaneGap;
				float num5 = num4 - laneGapAbs;
				bool flag = num5 < 0f;
				return !flag;
			}
		}
		return false;
	}

	private bool _CheckSideBlock(float distanceGapAbs, float laneGapAbs)
	{
		//IL_0082: Invalid comparison between F4 and I4
		//IL_0091: Invalid comparison between F4 and I4
		//IL_00a4: Expected Obj, but got F4
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00e6: Expected Obj, but got I4
		RaceParamDefine paramDefine = _paramDefine;
		BlockParam block = paramDefine.Block;
		float sideBlockDistanceGap = block.SideBlockDistanceGap;
		if (sideBlockDistanceGap > distanceGapAbs)
		{
			float sideBlockLaneGap = block.SideBlockLaneGap;
			if (sideBlockLaneGap > laneGapAbs)
			{
				bool flag = laneGapAbs < 0f;
				bool flag2 = laneGapAbs == 0f;
				object obj = laneGapAbs ^ laneGapAbs;
				object obj2 = laneGapAbs & obj;
				bool flag3 = (nint)obj2 < 0;
				bool flag4 = flag == flag3;
				bool flag5 = !flag4;
				object obj3 = flag5 | flag2;
				object obj4 = ~obj3;
				if (obj4 == null)
				{
					return flag;
				}
				return true;
			}
		}
		return false;
	}

	protected void ClearVisible()
	{
		IHorseVisibleCalculator visibleCalculator = _visibleCalculator;
		visibleCalculator.Clear();
	}

	protected virtual void CheckVisible(float visibleDistanceMax, AroundHorse horse)
	{
		IHorseVisibleCalculator visibleCalculator = _visibleCalculator;
		visibleCalculator.CheckVisible(visibleDistanceMax, horse);
	}

	protected abstract void ClearNearHorse();

	protected abstract void _CheckNearHorse(AroundHorse horse);

	private void CheckCompeteFightNear(float deltaTime, AroundHorse aroundHorse)
	{
		//IL_0294: Invalid comparison between F4 and I4
		//IL_033d: Invalid comparison between F4 and I4
		//IL_035b: Expected Obj, but got I4
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected I4, but got Unknown
		RaceParamDefine paramDefine = _paramDefine;
		CompeteFightParam competeFight = paramDefine.CompeteFight;
		IHorseRaceInfo ownerHorse = _ownerHorse;
		float distanceGapAbs = aroundHorse.distanceGapAbs;
		float laneGapAbs = aroundHorse.laneGapAbs;
		float distanceGap = competeFight.DistanceGap;
		float laneGap = competeFight.LaneGap;
		bool isStraightLast = ownerHorse.get_IsStraightLast();
		bool flag = distanceGapAbs < distanceGap;
		bool flag2 = !flag;
		float num = distanceGapAbs - distanceGap;
		bool flag3 = num == 0f;
		bool flag4 = !flag2;
		int num2 = ((flag4 | flag3) ? 1 : 0);
		int num3 = ((!isStraightLast) ? num2 : 0);
		int num4;
		if (isStraightLast)
		{
			num4 = 0;
			num3 = num2;
		}
		else
		{
			IHorseRaceInfo info = aroundHorse.info;
			bool isStraightLast2 = info.get_IsStraightLast();
			num4 = (isStraightLast2 ? 1 : 0) ^ 1;
		}
		IHorseRaceInfo ownerHorse2 = _ownerHorse;
		bool flag5 = laneGapAbs < laneGap;
		bool flag6 = !flag5;
		float num5 = laneGapAbs - laneGap;
		bool flag7 = num5 == 0f;
		bool flag8 = !flag7;
		object obj = flag6 & flag8;
		bool flag9 = num3 == 0;
		List<AroundHorse> competeFightNearList = ownerHorse2.get_CompeteFightNearList();
		object obj2 = obj | flag9;
		int num6 = num4 | obj2;
		if ((num6 & 1) != 0)
		{
			bool flag10 = competeFightNearList.Remove(aroundHorse);
			aroundHorse.CompeteFightCandidateContinueTime = 0f;
			return;
		}
		if (competeFightNearList.Contains(aroundHorse))
		{
			float competeFightCandidateContinueTime = aroundHorse.CompeteFightCandidateContinueTime;
			float competeFightCandidateContinueTime2 = competeFightCandidateContinueTime + deltaTime;
			aroundHorse.CompeteFightCandidateContinueTime = competeFightCandidateContinueTime2;
			return;
		}
		IHorseRaceInfo ownerHorse3 = _ownerHorse;
		List<AroundHorse> competeFightNearList2 = ownerHorse3.get_CompeteFightNearList();
		int version = competeFightNearList2._version;
		AroundHorse[] items = competeFightNearList2._items;
		int version2 = version + 1;
		competeFightNearList2._version = version2;
		int size = competeFightNearList2._size;
		int num7 = items.Length;
		if (size < num7)
		{
			int size2 = size + 1;
			competeFightNearList2._size = size2;
			items[size] = aroundHorse;
		}
		else
		{
			competeFightNearList2.AddWithResize(aroundHorse);
		}
	}

	public AroundHorse[] GetAroundHorses()
	{
		return _aroundHorses;
	}

	public bool IsBlockFront()
	{
		AroundHorse blockHorse = _blockHorse;
		bool flag = blockHorse == null;
		return !flag;
	}

	public bool IsBlockSide()
	{
		AroundHorse blockHorseIn = _blockHorseIn;
		if (blockHorseIn != null)
		{
			return true;
		}
		AroundHorse blockHorseOut = _blockHorseOut;
		bool flag = blockHorseOut == null;
		return !flag;
	}

	public AroundHorse GetBlockHorse()
	{
		return _blockHorse;
	}

	public AroundHorse GetBlockHorseIn()
	{
		return _blockHorseIn;
	}

	public AroundHorse GetBlockHorseOut()
	{
		return _blockHorseOut;
	}

	[SpecialName]
	public bool get_IsForceSpeedDownByLane()
	{
		return <IsForceSpeedDownByLane>k__BackingField;
	}

	[SpecialName]
	protected void set_IsForceSpeedDownByLane(bool value)
	{
		<IsForceSpeedDownByLane>k__BackingField = value;
	}

	public void CalcBaseTargetSpeed()
	{
	}

	public float GetBaseTargetSpeed()
	{
		IHorseBaseTargetSpeedCalculator baseTargetSpeedCalc = _baseTargetSpeedCalc;
		float ownerDistance = get_OwnerDistance();
		return baseTargetSpeedCalc.GetBaseTargetSpeed(ownerDistance);
	}

	public float GetBaseTargetSpeedWithoutRandom(HorsePhase phase)
	{
		IHorseBaseTargetSpeedCalculator baseTargetSpeedCalc = _baseTargetSpeedCalc;
		return baseTargetSpeedCalc.GetBaseTargetSpeedWithoutRandom(phase);
	}

	[SpecialName]
	public abstract bool get_IsLastSpurt();

	[SpecialName]
	public abstract float get_LastSpurtStartDistance();

	[SpecialName]
	public abstract LastSpurtCalcResult get_LastSpurtCalcResult();

	[SpecialName]
	public abstract float get_FirstCalcLastSpurtTargetSpeed();

	[SpecialName]
	public abstract float get_LastSpurtTargetSpeed();

	[SpecialName]
	public bool get_IsReqCalcLastSpurt()
	{
		return <IsReqCalcLastSpurt>k__BackingField;
	}

	[SpecialName]
	public void set_IsReqCalcLastSpurt(bool value)
	{
		<IsReqCalcLastSpurt>k__BackingField = value;
	}

	[SpecialName]
	public abstract bool get_IsCalcLastSpurt();

	[SpecialName]
	public abstract bool get_IsRunAtFullSpeed();

	[SpecialName]
	public bool get_IsForceInMoveEnable()
	{
		return <IsForceInMoveEnable>k__BackingField;
	}

	[SpecialName]
	protected void set_IsForceInMoveEnable(bool value)
	{
		<IsForceInMoveEnable>k__BackingField = value;
	}

	public void UpdateActivateStatusConservePower()
	{
		IHorseConservePowerCalculator conservePowerCalculator = CreateConservePowerCalculator();
		_conservePowerCalculator = conservePowerCalculator;
	}

	public void IncreaseConservePower(IncreaseConservePowerMode mode)
	{
		IHorseConservePowerCalculator conservePowerCalculator = _conservePowerCalculator;
		conservePowerCalculator.IncreaseConservePower(mode);
	}

	public void DecreaseConservePower(DecreaseConservePowerMode mode)
	{
		IHorseConservePowerCalculator conservePowerCalculator = _conservePowerCalculator;
		conservePowerCalculator.DecreaseConservePower(mode);
	}

	public void DecreaseConservePower(List<DecreaseConservePowerMode> modeList)
	{
		IHorseConservePowerCalculator conservePowerCalculator = _conservePowerCalculator;
		conservePowerCalculator.DecreaseConservePower(modeList);
	}

	[SpecialName]
	public float get_ConservePowerAddAccel()
	{
		IHorseConservePowerCalculator conservePowerCalculator = _conservePowerCalculator;
		return conservePowerCalculator.get_AccelValue();
	}

	public void UpdateCompeteBeforeSpurtCalculator(float deltaTime)
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		if (!ownerHorse.IsFinished())
		{
			IHorseConsumeStaminaCalculator competeBeforeSpurtCalculator = _competeBeforeSpurtCalculator;
			competeBeforeSpurtCalculator.UpdateStates(deltaTime);
		}
	}

	[SpecialName]
	public float get_CompeteBeforeSpurtAddSpeed()
	{
		IHorseConsumeStaminaCalculator competeBeforeSpurtCalculator = _competeBeforeSpurtCalculator;
		return competeBeforeSpurtCalculator.get_AddSpeedValue();
	}

	public float GetCompeteBeforeSpurtConsumeStamina()
	{
		IHorseConsumeStaminaCalculator competeBeforeSpurtCalculator = _competeBeforeSpurtCalculator;
		return competeBeforeSpurtCalculator.GetAndResetConsumeStaminaValue();
	}

	public void UpdateSecureLeadCalculator(float deltaTime)
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		if (!ownerHorse.IsFinished())
		{
			IHorseConsumeStaminaCalculator secureLeadCalculator = _secureLeadCalculator;
			secureLeadCalculator.UpdateStates(deltaTime);
		}
	}

	[SpecialName]
	public float get_SecureLeadAddSpeed()
	{
		IHorseConsumeStaminaCalculator secureLeadCalculator = _secureLeadCalculator;
		return secureLeadCalculator.get_AddSpeedValue();
	}

	public float GetSecureLeadConsumeStamina()
	{
		IHorseConsumeStaminaCalculator secureLeadCalculator = _secureLeadCalculator;
		return secureLeadCalculator.GetAndResetConsumeStaminaValue();
	}

	public void UpdateActivateStatusStaminaLimitBreakBuff()
	{
		IHorseStaminaLimitBreakBuffCalculator staminaLimitBreakBuffCalculator = CreateStaminaLimitBreakBuffCalculator();
		_staminaLimitBreakBuffCalculator = staminaLimitBreakBuffCalculator;
	}

	[SpecialName]
	public float get_StaminaLimitBreakBuffAddTargetSpeed()
	{
		IHorseStaminaLimitBreakBuffCalculator staminaLimitBreakBuffCalculator = _staminaLimitBreakBuffCalculator;
		return staminaLimitBreakBuffCalculator.get_TargetSpeed();
	}

	public void UpdateActivateStatusWizLimitBreakBuff()
	{
		IHorseWizLimitBreakBuffCalculator wizLimitBreakBuffCalculator = CreateWizLimitBreakBuffCalculator();
		_wizLimitBreakBuffCalculator = wizLimitBreakBuffCalculator;
	}

	public float GetWizLimitBreakBuffValue()
	{
		IHorseWizLimitBreakBuffCalculator wizLimitBreakBuffCalculator = _wizLimitBreakBuffCalculator;
		return wizLimitBreakBuffCalculator.GetValue();
	}

	[SpecialName]
	public IHorseWizLimitBreakBuffCalculator get_WizLimitBreakBuffCalculator()
	{
		return _wizLimitBreakBuffCalculator;
	}

	protected void UpdateTargetSpeed(float deltaTime)
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		if (ownerHorse.IsFinished())
		{
			_UpdateTargetSpeedAfterGoal(deltaTime);
		}
		else
		{
			_UpdateTargetSpeedRace(deltaTime);
		}
	}

	private void _UpdateTargetSpeedRace(float deltaTime)
	{
		IHorseTargetSpeedCalculator targetSpeedCalcRace = _targetSpeedCalcRace;
		targetSpeedCalcRace.Update(deltaTime);
		IHorseTargetSpeedCalculator targetSpeedCalcRace2 = _targetSpeedCalcRace;
		float targetSpeed = targetSpeedCalcRace2.get_TargetSpeed();
		_targetSpeed = deltaTime;
	}

	private void _UpdateTargetSpeedAfterGoal(float deltaTime)
	{
		float afterGoalTime = _afterGoalTime;
		if (!((double)afterGoalTime < 1.0))
		{
			IHorseTargetSpeedCalculator targetSpeedCalcOverRun = _targetSpeedCalcOverRun;
			targetSpeedCalcOverRun.Update(deltaTime);
			IHorseTargetSpeedCalculator targetSpeedCalcOverRun2 = _targetSpeedCalcOverRun;
			float targetSpeed = targetSpeedCalcOverRun2.get_TargetSpeed();
			_targetSpeed = deltaTime;
		}
	}

	public float GetTargetSpeed()
	{
		return _targetSpeed;
	}

	protected void UpdateMoveLane(float deltaTime)
	{
		IHorseTargetLaneCalculator curLaneCalc = _curLaneCalc;
		curLaneCalc.Update(deltaTime);
		IHorseTargetLaneCalculator curLaneCalc2 = _curLaneCalc;
		float targetLane = curLaneCalc2.get_TargetLane();
		_targetLane = deltaTime;
	}

	[SpecialName]
	public bool get_IsForceCheckNextLaneOneTime()
	{
		IHorseTargetLaneCalculator curLaneCalc = _curLaneCalc;
		return curLaneCalc.get_IsForceCheckNextLaneOneTime();
	}

	[SpecialName]
	public void set_IsForceCheckNextLaneOneTime(bool value)
	{
		IHorseTargetLaneCalculator curLaneCalc = _curLaneCalc;
		curLaneCalc.set_IsForceCheckNextLaneOneTime(value);
	}

	public float GetTargetLane()
	{
		return _targetLane;
	}

	protected void UpdateOverTake(float deltaTime)
	{
		HorseOvertakeTargetCalculator overtakeCalc = _overtakeCalc;
		overtakeCalc.CollectOvertakeTarget();
		if (UpdateCoolDownTime(deltaTime))
		{
			set_IsForceCheckNextLaneOneTime(value: true);
		}
	}

	private bool UpdateCoolDownTime(float deltaTime)
	{
		//IL_0076: Invalid comparison between F4 and I4
		//IL_00a5: Invalid comparison between F4 and I4
		//IL_00bf: Invalid comparison between F4 and I4
		HorseOvertakeTargetCalculator overtakeCalc = _overtakeCalc;
		float num;
		int result;
		if (overtakeCalc.HasOverTakeTarget())
		{
			RaceParamDefine paramDefine = _paramDefine;
			num = paramDefine.overTakeCoolDownTime;
			result = 0;
		}
		else
		{
			float overTakeCoolDownTime = _overTakeCoolDownTime;
			if (!(overTakeCoolDownTime > 0f))
			{
				return false;
			}
			num = overTakeCoolDownTime - deltaTime;
			bool flag = num < 0f;
			bool flag2 = !flag;
			bool flag3 = num == 0f;
			bool flag4 = !flag2;
			int num2 = ((flag4 | flag3) ? 1 : 0);
			result = num2;
		}
		_overTakeCoolDownTime = num;
		return (byte)result != 0;
	}

	public bool IsOverTake()
	{
		HorseOvertakeTargetCalculator overtakeCalc = _overtakeCalc;
		return overtakeCalc.HasOverTakeTarget();
	}

	public bool IsOverTakeOrCoolDown()
	{
		//IL_005a: Invalid comparison between F4 and I4
		//IL_0069: Invalid comparison between F4 and I4
		//IL_007c: Expected Obj, but got F4
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		HorseOvertakeTargetCalculator overtakeCalc = _overtakeCalc;
		if (overtakeCalc.HasOverTakeTarget())
		{
			return true;
		}
		float overTakeCoolDownTime = _overTakeCoolDownTime;
		bool flag = overTakeCoolDownTime < 0f;
		bool flag2 = overTakeCoolDownTime == 0f;
		object obj = overTakeCoolDownTime ^ overTakeCoolDownTime;
		object obj2 = overTakeCoolDownTime & obj;
		bool flag3 = (nint)obj2 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		return flag4 & flag5;
	}

	public List<AroundHorse> GetOverTakeHorse()
	{
		HorseOvertakeTargetCalculator overtakeCalc = _overtakeCalc;
		return overtakeCalc.<OverTakeHorseList>k__BackingField;
	}

	public bool CheckLaneSpace(float laneGapRange)
	{
		//IL_0009: Invalid comparison between F4 and I4
		//IL_005f: Invalid comparison between F4 and I4
		//IL_0072: Expected Obj, but got F4
		//IL_007f: Expected Obj, but got F4
		float num = default;
		float num2;
		if (num < 0f)
		{
			num2 = <InLaneSpace>k__BackingField;
			num = 0f - num;
		}
		else
		{
			num2 = <OutLaneSpace>k__BackingField;
		}
		float num3 = num2 - num;
		bool flag = num3 < 0f;
		object obj = num2 ^ num;
		object obj2 = num2 ^ num3;
		object obj3 = obj & obj2;
		bool flag2 = (nint)obj3 < 0;
		return flag == flag2;
	}

	public bool CheckMoveToSideEnable()
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		if (ownerHorse.get_IsEnableInMove())
		{
			float num = <InLaneSpace>k__BackingField;
			if (!(num < 1f / 12f))
			{
				goto IL_0080;
			}
		}
		IHorseRaceInfo ownerHorse2 = _ownerHorse;
		if (ownerHorse2.get_IsEnableOutMove())
		{
			float num2 = <OutLaneSpace>k__BackingField;
			if (!(num2 < 1f / 12f))
			{
				goto IL_0080;
			}
		}
		return false;
		IL_0080:
		return true;
	}

	protected void _UpdateDownSlopeAccel(float deltaTime)
	{
		if (<IsDownSlopeAccelMode>k__BackingField)
		{
			_CheckDownSlopeAccelEnd(deltaTime);
		}
		else
		{
			_CheckDownSlopeAccelStart(deltaTime);
		}
	}

	private void _CheckDownSlopeAccelStart(float deltaTime)
	{
		//IL_001d: Invalid comparison between F4 and I4
		IHorseRaceInfo ownerHorse = _ownerHorse;
		SlopeType slopeType = ownerHorse.get_SlopeType();
		if (slopeType != SlopeType.Down)
		{
			return;
		}
		float downSlopeAccelCheckSec = _downSlopeAccelCheckSec;
		if (downSlopeAccelCheckSec > 0f)
		{
			float downSlopeAccelCheckSec2 = downSlopeAccelCheckSec - deltaTime;
			_downSlopeAccelCheckSec = downSlopeAccelCheckSec2;
			return;
		}
		RaceParamDefine paramDefine = _paramDefine;
		_downSlopeAccelCheckSec = 1f;
		IHorseRaceInfo ownerHorse2 = _ownerHorse;
		SlopeParam slope = paramDefine.Slope;
		float wiz = ownerHorse2.get_Wiz();
		float num = HorseSlopeCalculator.CalcDownSlopeAccelStartPer(slope, downSlopeAccelCheckSec);
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		float random = instance.GetRandom(100f);
		if (random < num)
		{
			<IsDownSlopeAccelMode>k__BackingField = true;
			_downSlopeAccelCheckSec = 1f;
		}
	}

	private void _CheckDownSlopeAccelEnd(float deltaTime)
	{
		//IL_001d: Invalid comparison between F4 and I4
		IHorseRaceInfo ownerHorse = _ownerHorse;
		SlopeType slopeType = ownerHorse.get_SlopeType();
		if (slopeType == SlopeType.Down)
		{
			float downSlopeAccelCheckSec = _downSlopeAccelCheckSec;
			if (downSlopeAccelCheckSec > 0f)
			{
				float downSlopeAccelCheckSec2 = downSlopeAccelCheckSec - deltaTime;
				_downSlopeAccelCheckSec = downSlopeAccelCheckSec2;
				return;
			}
			RaceParamDefine paramDefine = _paramDefine;
			_downSlopeAccelCheckSec = 1f;
			SlopeParam slope = paramDefine.Slope;
			float downSlopeAddSpeedEndPer = slope.DownSlopeAddSpeedEndPer;
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			float random = instance.GetRandom(100f);
			if (!(random < downSlopeAddSpeedEndPer))
			{
				return;
			}
		}
		<IsDownSlopeAccelMode>k__BackingField = false;
		_downSlopeAccelCheckSec = 1f;
	}

	private void _StartDownSlopeAccel()
	{
		<IsDownSlopeAccelMode>k__BackingField = true;
		_downSlopeAccelCheckSec = 1f;
	}

	private void _EndDownSlopeAccel()
	{
		<IsDownSlopeAccelMode>k__BackingField = false;
		_downSlopeAccelCheckSec = 1f;
	}
}

