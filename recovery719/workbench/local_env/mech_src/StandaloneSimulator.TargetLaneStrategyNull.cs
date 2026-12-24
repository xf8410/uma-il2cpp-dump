public class TargetLaneStrategyNull : TargetLaneStrategyBase
{
	public TargetLaneStrategyNull(IHorseRaceInfo ownerHorse, IHorseRaceAI ownerAI, IHorseTargetLaneCalculator ownerLaneCalc, RaceParamDefine paramDefine)
	{
		_ownerHorse = ownerHorse;
		_ownerAI = ownerAI;
		_ownerLaneCalc = ownerLaneCalc;
		_paramDefine = paramDefine;
	}

	public override float Search()
	{
		return get_OwnerLane();
	}
}

