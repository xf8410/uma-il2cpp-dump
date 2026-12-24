public abstract class RaceOverRunResultBase : IRaceOverRunResult
{
	private const int FIRST_ORDER = 1;

	private const int MAX_ORDER_NUM = 5;

	private const string FINISH_TIME_OBJ = "TXT_txt_num_race_time00";

	private const string RESULT_TIME_FORMAT = "{0:D1}:{1:D2}.{2:D2}";

	protected const string RESULT_END_LABEL = "result_end";

	protected FlashPlayer _flashPlayer;

	protected DiffOrderInfo[] _diffOrderInfoArray;

	protected AnMotion[] _nearGoalOrderObjArray;

	[SpecialName]
	protected virtual extern string get_IN_LABEL_PORTRAIT();

	[SpecialName]
	protected virtual extern string get_IN_LABEL_LANDSCAPE();

	[SpecialName]
	public virtual extern Vector2 get_GetRootAnchoredPosition();

	public abstract bool IsContentsRootChild();

	public virtual extern void Setup(GameObject flashPrefab, Transform parent, RaceInfo raceInfo);

	protected virtual extern void SetupAnimationObj(RaceInfo raceInfo);

	protected virtual extern void SetupCallbacks();

	public extern void Release();

	public extern void SetVisible(bool isVisible);

	public extern bool IsVisible();

	public extern void Play();

	public virtual extern void PlayArrivalOrderAnimation();

	public extern void Pause();

	public extern void Resume();

	protected extern void SetupOrderText(RaceInfo raceInfo);

	protected extern void SetupFinishDiffText(RaceInfo raceInfo);

	protected extern void SetupFinishTime(RaceInfo raceInfo);

	private extern void CreateNearGoalMotionObjList();

	protected abstract AnMotion GetNearGoalMotionObj(int order);

	private extern void CreateDiffOrderInfoArray(RaceInfo raceInfo);

	private extern bool IsNearGoalPrevOrder(int order, RaceInfo raceInfo);

	protected abstract string GetHorseLengthStr(HorseLength horseLengthType);

	protected extern RaceOverRunResultBase();
}

