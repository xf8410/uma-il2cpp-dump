public class RaceUIStatusPlateController : IRaceUIStatusPlateController
{
	private const int PLATE_MAX = 2;

	private const float PLATE_OFFSET_Y = 80f;

	private const float PLATE_OFFSET_Y_LANDSCAPE = 41.6f;

	private RaceUIRank _rankUI;

	private Queue<global::Model> _waitQueue;

	private RaceUIStatusPlate[] _plateInstanceArray;

	private List<RaceUIStatusPlate> _playingList;

	private bool _isPause;

	private float _speed;

	private float _plateOffsetY;

	[SpecialName]
	public extern int get_HorseIndex();

	public extern void Setup(RectTransform parent, GameObject prefab, RaceUIRank rankUI, GameObject effect);

	public extern void Show(global::Model model);

	private extern bool TryUpdatePlayingPlate(global::Model model, System.Action onSuccess);

	private extern bool IsEnableUpdatePlayingPlateType(MessagePlateType type);

	private extern RaceUIStatusPlate GetEmpty();

	private extern void RequestHideOldest();

	private extern bool IsHideImmediate(RaceUIStatusPlate plate);

	public extern void HideAll();

	public extern void Update(float deltaTime);

	private extern bool TryShowPlate(global::Model model);

	private extern bool IsAllowRequestHideOldest(MessagePlateType messagePlateType);

	public extern void SetVisible(bool isVisible);

	public extern void Pause();

	public extern void Resume();

	public extern void SetSpeed(float speed);

	public extern RaceUIStatusPlateController();

	private extern void <Update>b__21_0();
}

