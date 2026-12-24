public abstract class TargetLaneStrategyBase : ITargetLaneStrategy
{
	protected const float MOVE_LANE_DIRECTION_DELTA = 0.05f;

	protected readonly IHorseRaceInfo _ownerHorse;

	protected readonly IHorseRaceAI _ownerAI;

	protected readonly IHorseTargetLaneCalculator _ownerLaneCalc;

	protected readonly RaceParamDefine _paramDefine;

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
	protected HorsePhase get_OwnerPhase()
	{
		IHorseRaceInfo ownerHorse = _ownerHorse;
		return ownerHorse.GetPhase();
	}

	public TargetLaneStrategyBase(IHorseRaceInfo ownerHorse, IHorseRaceAI ownerAI, IHorseTargetLaneCalculator ownerLaneCalc, RaceParamDefine paramDefine)
	{
		_ownerHorse = ownerHorse;
		_ownerAI = ownerAI;
		_ownerLaneCalc = ownerLaneCalc;
		_paramDefine = paramDefine;
	}

	public abstract float Search();

	protected float AddLaneByDirection(bool isIn, float targetLane)
	{
		//IL_0090: Invalid comparison between F4 and I4
		//IL_009f: Invalid comparison between F4 and I4
		//IL_00b2: Expected Obj, but got F4
		//IL_00bf: Expected Obj, but got F4
		//IL_0101: Expected Obj, but got I4
		float ownerLane = get_OwnerLane();
		float num2 = default;
		if (isIn)
		{
			float num = ownerLane + -0.05f;
			if (!(num < num2))
			{
				return num;
			}
		}
		else
		{
			float num3 = ownerLane + 0.05f;
			float num4 = num3 - num2;
			bool flag = num4 < 0f;
			bool flag2 = num4 == 0f;
			object obj = num3 ^ num2;
			object obj2 = num3 ^ num4;
			object obj3 = obj & obj2;
			bool flag3 = (nint)obj3 < 0;
			bool flag4 = flag == flag3;
			bool flag5 = !flag2;
			object obj4 = flag4 & flag5;
			object obj5 = ~obj4;
			if (obj5 != null)
			{
				return num3;
			}
		}
		return num2;
	}
}

