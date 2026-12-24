public class SkillTriggerAllPhaseRandom
{
	public static readonly HorsePhase[] RANDOM_PHASES;

	static SkillTriggerAllPhaseRandom()
	{
		RANDOM_PHASES = new HorsePhase[3]
		{
			HorsePhase.Start,
			HorsePhase.MiddleRun,
			HorsePhase.End
		};
	}
}

