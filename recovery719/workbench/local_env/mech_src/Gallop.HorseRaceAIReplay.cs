public class HorseRaceAIReplay : HorseRaceAIBase
{
	public HorseRaceAIReplay()
	{
		base.<IsForceInMoveEnable>k__BackingField = false;
	}

	protected override IHorsePositionKeepCalculator CreatePositionKeepCalculator(IHorsePaseMakerCalculator paseMakerCalculator)
	{
		return new HorsePositionKeepCalculatorNull();
	}

	protected override IHorseTemptationCalculator CreateTemptationCalculator(System.Action onTemptationStart)
	{
		return new HorseTemptationCalculatorNull();
	}

	protected override IHorseTargetLaneCalculator CreateTargetLaneCalculator()
	{
		return new HorseTargetLaneCalculatorNull(this);
	}

	protected override IHorseVisibleCalculator CreateVisibleCalculator()
	{
		AroundHorse[] aroundHorses = _aroundHorses;
		int horseNum = default;
		HorseVisibleCalculator result = new HorseVisibleCalculator(horseNum);
		horseNum = aroundHorses.Length;
		return result;
	}

	protected override IHorseBaseTargetSpeedCalculator CreateBaseTargetSpeedCalculator()
	{
		return new HorseBaseTargetSpeedCalculatorNull();
	}

	protected override IHorseConservePowerCalculator CreateConservePowerCalculator()
	{
		return new HorseConservePowerCalculatorNull();
	}

	protected override IHorseStaminaLimitBreakBuffCalculator CreateStaminaLimitBreakBuffCalculator()
	{
		return new HorseStaminaLimitBreakBuffCalculatorNull();
	}

	protected override IHorseWizLimitBreakBuffCalculator CreateWizLimitBreakBuffCalculator()
	{
		return new HorseWizLimitBreakBuffCalculatorNull();
	}

	protected override IHorseConsumeStaminaCalculator CreateCompeteBeforeSpurtCalculator()
	{
		return new HorseCompeteBeforeSpurtCalculatorNull();
	}

	protected override IHorseConsumeStaminaCalculator CreateSecureLeadCalculator()
	{
		return new HorseCompeteBeforeSpurtCalculatorNull();
	}

	[SpecialName]
	public override AroundHorse[] get_NearHorses()
	{
		return null;
	}

	[SpecialName]
	public override void set_NearHorses(AroundHorse[] value)
	{
	}

	[SpecialName]
	public override int get_NearHorseCount()
	{
		return 0;
	}

	[SpecialName]
	public override void set_NearHorseCount(int value)
	{
	}

	protected override void UpdateSurrounded()
	{
	}

	[SpecialName]
	public override bool get_IsSurrounded()
	{
		return false;
	}

	public override void Update(float elapsedTime)
	{
		UpdateOverTake(elapsedTime);
		UpdateMoveLane(elapsedTime);
		UpdateTargetSpeed(elapsedTime);
	}

	protected override void CheckVisible(float visibleDistanceMax, AroundHorse horse)
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		if (ownerHorse.IsFinished())
		{
			base.CheckVisible(visibleDistanceMax, horse);
		}
	}

	protected override void ClearNearHorse()
	{
	}

	protected override void _CheckNearHorse(AroundHorse horse)
	{
	}

	[SpecialName]
	public override bool get_IsLastSpurt()
	{
		return false;
	}

	[SpecialName]
	public override float get_LastSpurtStartDistance()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	[SpecialName]
	public override LastSpurtCalcResult get_LastSpurtCalcResult()
	{
		return LastSpurtCalcResult.True;
	}

	[SpecialName]
	public override float get_FirstCalcLastSpurtTargetSpeed()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	[SpecialName]
	public override float get_LastSpurtTargetSpeed()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	[SpecialName]
	public override bool get_IsCalcLastSpurt()
	{
		return false;
	}

	[SpecialName]
	public override bool get_IsRunAtFullSpeed()
	{
		return false;
	}

	protected override IHorseTargetSpeedCalculator CreateTargetSpeedCalculatorOverRun()
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		IHorseRaceInfo playerHorseInfo = instance.GetPlayerHorseInfo();
		return new HorseTargetSpeedCalculatorOverRun();
	}

	protected override IHorseTargetLaneCalculator CreateTargetLaneCalculatorOverRun()
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		RaceParamDefine paramDefine = _paramDefine;
		float laneDistance = ownerHorse.GetLaneDistance();
		float initLane = default;
		return new HorseTargetLaneCalculatorOverRun(ownerHorse, this, paramDefine, initLane);
	}
}

