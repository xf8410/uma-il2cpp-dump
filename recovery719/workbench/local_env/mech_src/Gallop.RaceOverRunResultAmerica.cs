public class RaceOverRunResultAmerica : global::RaceOverRunResultBase
{
	private const string UNOFFICIAL_TO_OFFICIAL_MOT_OBJ_NAME_SAP = "MOT_mc_txt_unofficial_official00";

	private const string UNOFFICIAL_TO_OFFICIAL_MOT_OBJ_NAME_DELMER = "MOT_mc_txt_unofficial_official01";

	private const string UNOFFICIAL_MOTION_OBJ_NAME_SAP = "MOT_mc_txt_unofficial00";

	private const string UNOFFICIAL_MOTION_OBJ_NAME_DELMER = "MOT_mc_txt_unofficial01";

	private AnMotion _unofficialToOfficialMotionObj;

	private AnMotion _unofficialMotionObj;

	private bool _isEnableNearGoalBlinkAnimation;

	private readonly string _unOfficialToOfficialMotObjName;

	private readonly string _unOfficialMotObjName;

	[SpecialName]
	protected virtual extern string get_IN_LABEL_PORTRAIT();

	[SpecialName]
	protected virtual extern string get_IN_LABEL_LANDSCAPE();

	public extern RaceOverRunResultAmerica(ResultBoardEnum resultBoardType);

	public virtual extern bool IsContentsRootChild();

	protected virtual extern void SetupAnimationObj(RaceInfo raceInfo);

	protected virtual extern void SetupCallbacks();

	private extern void SetupCallbackInOfficial();

	private extern void SetupCallbackResultEnd();

	private extern void SetupCallbackStartBlinkUnOfficial();

	private extern void SetupCallbackOfficial();

	private extern void SetupCallbackUnOfficialLoopStart();

	public virtual extern void PlayArrivalOrderAnimation();

	private extern void PlayNearGoalOrderAnimation(bool isInMotion);

	private extern void SetupCharacterNameText(RaceInfo raceInfo);

	protected virtual extern AnMotion GetNearGoalMotionObj(int order);

	private extern void SetVisibleNearGoalFinishDiffObj(bool isVisible);

	protected virtual extern string GetHorseLengthStr(HorseLength horseLengthType);

	private extern void <SetupCallbackInOfficial>b__17_0(object _);

	private extern void <SetupCallbackInOfficial>g__OnPlayInOfficialAnimation|17_1();

	private extern void <SetupCallbackStartBlinkUnOfficial>b__19_0(object _);

	private extern void <SetupCallbackOfficial>b__20_0(object _);

	private extern void <SetupCallbackOfficial>g__OnStartOfficialAnimation|20_1();

	private extern void <SetupCallbackUnOfficialLoopStart>b__21_0(object _);

	private extern void <SetupCallbackUnOfficialLoopStart>g__PlayNearGoalOrderAnimationIfNeed|21_1();
}

