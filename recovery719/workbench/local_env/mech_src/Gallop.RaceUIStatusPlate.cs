public class RaceUIStatusPlate : MonoBehaviour
{
	private const float SHOW_DELAY_TIME = 0.033f;

	private const Ease SHOW_EASE_TYPE = default(Ease);

	private const float SHOW_ANIM_TIME = 0.1f;

	private const float HIDE_ANIM_TIME = 0.5f;

	private const Ease HIDE_EASE_TYPE = default(Ease);

	private const float HIDE_Y_OFFSET = 30f;

	private const float MESSAGE_DISPLAYTIME = 5f;

	private const float SLIDE_ANIM_TIME = 0.13f;

	private const string TAT_NAME_COUNTUP = "icon_countup";

	private const string TAT_NAME_COUNTUP_MAX = "icon_max";

	private const int SORT_ORDER_OFFSET_ICON_EFFECT = 10;

	private const float ICON_ANIMATION_COOL_TIME_MAX = 0.233f;

	private CanvasGroup _canvasGroup;

	private TextCommon _statusText;

	private ImageCommon _statusIcon;

	private RectTransform _statusIconRect;

	private Transform _iconEffectRoot;

	private CountupModifier _countupModifier;

	private TweenAnimationTimelineComponent _iconTat;

	private RectTransform _cachedRect;

	private float _time;

	private bool <IsUsing>k__BackingField;

	private bool <IsStartPlaying>k__BackingField;

	private bool <IsHidePlaying>k__BackingField;

	private float _speed;

	private float _pauseCachedSpeed;

	private bool _isPause;

	private Sequence _showTween;

	private Sequence _hideTween;

	private Tweener _moveYTween;

	private GameObject _iconEffectObj;

	private List<ParticleSystem> _iconEffectParticleList;

	private Dictionary<ParticleSystem, float> _iconEffectParticleTimeDict;

	private MessagePlateType <MessagePlateType>k__BackingField;

	private IconType <IconType>k__BackingField;

	private IconEffectType <IconEffectType>k__BackingField;

	private Priority <DispPriority>k__BackingField;

	private float _iconAnimationCoolTime;

	private int <DispIndex>k__BackingField;

	[SpecialName]
	public extern bool get_IsUsing();

	[SpecialName]
	private extern void set_IsUsing(bool value);

	[SpecialName]
	public extern bool get_IsStartPlaying();

	[SpecialName]
	private extern void set_IsStartPlaying(bool value);

	[SpecialName]
	public extern bool get_IsHidePlaying();

	[SpecialName]
	private extern void set_IsHidePlaying(bool value);

	[SpecialName]
	public extern MessagePlateType get_MessagePlateType();

	[SpecialName]
	private extern void set_MessagePlateType(MessagePlateType value);

	[SpecialName]
	private extern IconType get_IconType();

	[SpecialName]
	private extern void set_IconType(IconType value);

	[SpecialName]
	private extern IconEffectType get_IconEffectType();

	[SpecialName]
	private extern void set_IconEffectType(IconEffectType value);

	[SpecialName]
	public extern Priority get_DispPriority();

	[SpecialName]
	public extern void set_DispPriority(Priority value);

	[SpecialName]
	public extern int get_DispIndex();

	[SpecialName]
	private extern void set_DispIndex(int value);

	private extern void Awake();

	public extern void Setup(GameObject effectPrefab);

	private extern void SetupIconEffect(GameObject effectPrefab);

	private extern void SetIconSprite(IconType iconType, MessagePlateType plateType);

	public static extern Priority GetPriority(MessagePlateType messagePlateType);

	public extern void Show(global::Model model, float speed);

	private extern void PlayDisplayAudio(global::Model model);

	private extern void UpdateInfo(global::Model model);

	private extern void ApplyTextScale();

	public extern void TryHide(Func<RaceUIStatusPlate, bool> getIsImmediate);

	public extern void ForceHide(Func<RaceUIStatusPlate, bool> getIsImmediate);

	private extern void HideInternal(bool isImmediate);

	private extern void HideImmediate();

	private extern void HideWithAnimation();

	public extern void MoveAnchorY(float anchorY, int index);

	public extern bool AlterUpdate(float deltaTime);

	private extern void SetTextDispType();

	private extern void SetTextStatic(string text);

	public extern void UpdateDisp(global::Model model);

	private extern void UpdateTextWithCountUpIfNeed(global::Model model);

	private extern string GetTatName();

	private extern void PlayIconEffect();

	public extern bool TryResetTimer();

	public extern void SetVisible(bool isVisible);

	public extern void Pause();

	public extern void Resume();

	public extern void SetSpeed(float speed);

	public extern RaceUIStatusPlate();

	private extern float <Show>b__69_0();

	private extern void <Show>b__69_1(float a);

	private extern void <Show>b__69_2();

	private extern float <HideWithAnimation>b__77_0();

	private extern void <HideWithAnimation>b__77_1(float a);

	private extern void <HideWithAnimation>b__77_2();

	private extern void <MoveAnchorY>b__78_0();
}

