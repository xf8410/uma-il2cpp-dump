public class RaceOverRunResultLongChamp : global::RaceOverRunResultBase
{
	private string _logoAnimationLabel;

	[SpecialName]
	protected virtual extern string get_IN_LABEL_PORTRAIT();

	[SpecialName]
	protected virtual extern string get_IN_LABEL_LANDSCAPE();

	[SpecialName]
	public virtual extern Vector2 get_GetRootAnchoredPosition();

	public virtual extern bool IsContentsRootChild();

	public virtual extern void Setup(GameObject flashPrefab, Transform parent, RaceInfo raceInfo);

	protected virtual extern void SetupAnimationObj(RaceInfo raceInfo);

	protected virtual extern void SetupCallbacks();

	public virtual extern void PlayArrivalOrderAnimation();

	private extern void PlayLogoAnimation();

	private extern void PlayFinishDiffAnimation(int index);

	private extern void PlayNearGoalOrderAnimation();

	private extern void SetupCallbackInLogoAnimation();

	private extern void SetupCallbackOnPlayRootAnimation();

	private extern void SetupCallbackResultEnd();

	private extern void SetupCallbackInOfficial();

	private extern void SetupOrderObjColor();

	protected virtual extern AnMotion GetNearGoalMotionObj(int order);

	protected virtual extern string GetHorseLengthStr(HorseLength horseLengthType);

	public extern RaceOverRunResultLongChamp();

	private extern void <SetupCallbackInOfficial>b__18_0(object _);
}

