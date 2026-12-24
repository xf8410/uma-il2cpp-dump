public class RaceUIRank : MonoBehaviour
{
	public const float MOVE_TIME = 0.6f;

	private const float SHOW_ANCHOR_POS_OFFSET_X = 360f;

	private const float HIDE_ANCHOR_Y = -50f;

	public const float SHOW_HIDE_TIME = 0.26f;

	public const float SHOW_DELAY_TIME = 0.067f;

	private const float FADE_IN_TARGET_ALPHA = 1f;

	private const float FADE_OUT_TARGET_ALPHA = 0f;

	private const Ease SHOW_EASE_TYPE = default(Ease);

	private const Ease HIDE_EASE_TYPE = default(Ease);

	private const float CHANGE_RANK_TIME_SCALE = 3f;

	private const float SHOW_ANCHOR_POS_X_LANDSCAPE = -17f;

	private const float SHOW_ANCHOR_POS_Y_LANDSCAPE = 5f;

	private const float SHOW_ANCHOR_POS_OFFSET_Y_LANDSCAPE = 190f;

	private Image _curRankImage;

	private RectTransform _curRankRect;

	private Image _horseNumImage;

	private RectTransform _numRootRect;

	private CanvasGroup _numCanvasGroup;

	private RectTransform <StatusPlateRoot>k__BackingField;

	private RaceUICharacterIcon _uiCharacterIcon;

	private bool _isVisible;

	private Sprite[] _rankingNumBigSprites;

	private Sprite[] _rankingNumSmallSprites;

	private List<IHorseRaceInfo> _displayTargetList;

	private IHorseRaceInfo _currentDisplayTarget;

	private IHorseRaceInfo _distanceCheckTarget;

	private int _currentRank;

	private Vector2 _curRankDefaultPos;

	private bool _isRankingShown;

	private bool _isRankingHidden;

	private float _showDistance;

	private float _hideDistance;

	private Tween _fadeInTween;

	private Sequence _rankUpTweenSeq;

	private Sequence _rankDownTweenSeq;

	private bool _isLandscape;

	private bool _isInitialize;

	private bool _isMultiPlayDisplayTarget;

	private int _index;

	private int _indexMax;

	[SpecialName]
	public extern RectTransform get_StatusPlateRoot();

	[SpecialName]
	private extern void set_StatusPlateRoot(RectTransform value);

	[SpecialName]
	public extern int get_DisplayTargetHorseIndex();

	[SpecialName]
	public extern bool get_IsShownCharacterIcon();

	[SpecialName]
	public extern Vector3 get_CharaIconWorldPos();

	public extern void Setup(int index, int indexMax, List<IHorseRaceInfo> displayTargetList, IHorseRaceInfo distanceCheckTarget, int horseNum, float showDistance, float hideDistance, RaceType raceType, GameObject conservePowerFlashPrefab);

	public extern void Destroy();

	private extern Vector2 CalcShowPos();

	public extern void AlterUpdate();

	public extern void SetVisible(bool isVisible);

	public extern bool IsVisible();

	public extern void ShowRank();

	public extern void HideRank();

	private extern void PlayPlayerRankUp();

	private extern void PlayPlayerRankDown();

	private extern void ResetPlayerRankTransform();

	private extern void InitSprites();

	private extern void UpdateCurrentDisplayTarget();

	public extern void PlayReleaseConservePowerFlash();

	public extern void PauseConservePowerFlash();

	public extern void ResumeConservePowerFlash();

	public extern RaceUIRank();

	private extern float <ShowRank>b__55_0();

	private extern void <ShowRank>b__55_1(float a);

	private extern float <HideRank>b__56_0();

	private extern void <HideRank>b__56_1(float a);
}

