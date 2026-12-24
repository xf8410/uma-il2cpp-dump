public class SkillTriggerPhase
{
	private Dictionary<, > PHASE_2_TAG_DIC;

	static SkillTriggerPhase()
	{
		SkillTriggerPhase.static_0 = new Dictionary<HorsePhase, SkillTriggerTag>
		{
			{
				HorsePhase.Start,
				SkillTriggerTag.PhaseStart
			},
			{
				HorsePhase.MiddleRun,
				SkillTriggerTag.PhaseMiddle
			},
			{
				HorsePhase.End,
				SkillTriggerTag.PhaseEnd
			},
			{
				HorsePhase.Last,
				SkillTriggerTag.PhaseEnd
			}
		};
	}
}

