public class RaceUIChallengeMatchPoint : MonoBehaviour, IRaceUIChallengeMatchPoint
{
	private const int POINT_ADD_TAT_MAX = 5;

	private const float COUNT_UP_COOL_TIME = 0.5f;

	private CountupModifier _countUp;

	private float _countUpCoolTime;

	private int _countUpSuffixLen;

	private GameObject <PointEffectTarget>k__BackingField;

	private Vector3 <PointEffectTargetWldPos>k__BackingField;

	private RectTransform _pointIcon;

	private TweenAnimationTimelineComponent _pointIconTAT;

	private Sequence _pointIconDelayPlayTween;

	private Sequence _pointIconTween;

	private GameObject[] _pointIconEffectArray;

	private AddPointTATParam[] _addPointTATParamArray;

	private IRaceTimeAccessor _timeAccessor;

	private int _point;

	private bool _isVisible;

	private bool _isInitialized;

	private AudioPlayback _countUpSe;

	private bool _isUseAddPointTAT;

	private bool _isUsePointIconTAT;

	[SpecialName]
	public extern GameObject get_PointEffectTarget();

	[SpecialName]
	private extern void set_PointEffectTarget(GameObject value);

	[SpecialName]
	public extern Vector3 get_PointEffectTargetWldPos();

	[SpecialName]
	private extern void set_PointEffectTargetWldPos(Vector3 value);

	public extern void Setup(GameObject pointAddTAT, IRaceTimeAccessor timeAccessor, bool isUseAddPointTAT, bool isUsePointIconTAT);

	private extern void SetupCountUp();

	public extern void OnDestroy();

	public extern void SetPoint(int point, AnimType animType);

	public extern void AddPoint(int point, AnimType animType);

	public extern void AddPointCountUp(int point);

	public extern void LateUpdate();

	private extern void UpadteCountUpCoolTime();

	private extern void UpdatePointIconPos();

	private extern int CalcDigit();

	private extern void SetupAddPointTAT(GameObject addPointTAT);

	private extern void PlayAddPointTAT();

	private extern void PlayPointIconTAT();

	public extern void SetVisible(bool isVisible);

	public extern bool IsVisible();

	public extern void SetSpeed(float speed);

	public extern void Pause();

	public extern void Resume();

	public extern void Stop();

	public extern RaceUIChallengeMatchPoint();

	private extern void <SetPoint>b__31_0();

	private extern void <PlayPointIconTAT>b__40_0();
}

