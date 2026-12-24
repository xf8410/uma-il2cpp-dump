internal sealed class <>c__DisplayClass2_0
{
	public IServingPracticeFeelingCountAccessor feelingCountAccessor;

	public FeelingCountVO notUseFeelingCount;

	public CommandFeelingEntity commandFeeling;

	public extern <>c__DisplayClass2_0();

	internal extern bool <ChangeTargetFeeling>b__0(FeelingVO x);

	internal extern int <ChangeTargetFeeling>b__1(FeelingVO x);

	internal extern int <ChangeTargetFeeling>b__2(FeelingVO x);

	internal extern int <ChangeTargetFeeling>b__3(FeelingVO x);
}

internal sealed class <>c__DisplayClass2_0
{
	public RamenStoryChoiceAction <>4__this;

	private List<> acquiredSkillList;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetPreferenceTargetSkillIdList>b__0(int x);
}

internal sealed class <>c__DisplayClass2_0
{
	public StoryChoiceAction <>4__this;

	private Action<> onChoice;

	public extern <>c__DisplayClass2_0();

	internal extern void <RequestChoice>b__0(IReadOnlyList<> elementList);
}

internal sealed class <>c__DisplayClass2_0
{
	private IReadOnlyList<> veryRecommendedSkillList;

	private IReadOnlyList<> recommendedSkillList;

	private IReadOnlyList<> preferenceSkillIdList;

	public extern <>c__DisplayClass2_0();

	internal extern bool <CalcScoreWithTargetRaceFitAssistanceEventInfo>g__IsVeryRecommendedSkill|0(int skillId);

	internal extern bool <CalcScoreWithTargetRaceFitAssistanceEventInfo>g__IsRecommendedSkill|1(int skillId);

	internal extern int <CalcScoreWithTargetRaceFitAssistanceEventInfo>b__2(SkillTipsInfo x);

	internal extern int <CalcScoreWithTargetRaceFitAssistanceEventInfo>b__3(SkillTipsInfo x);
}

