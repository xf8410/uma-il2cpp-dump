public class TeamStadiumScoreEffect : MonoBehaviour
{
	private const float MOVE_IMAGE_ALPHA_DEFAULT = 0f;

	private const float MOVE_IMAGE_ANIM_1_TIME = 0.33f;

	private const float MOVE_IMAGE_ANIM_1_OFFSET_Y = -20f;

	private const float MOVE_IMAGE_ANIM_1_ALPHA = 1f;

	private const Ease MOVE_IMAGE_ANIM_1_EASE = default(Ease);

	private const float MOVE_EFFECT_PLAY_DELAY = 0f;

	private const float MOVE_EFFECT_EMITTER_WAIT_TIME = 1f;

	private const float MOVETO_ICON_TIME = 0.3f;

	public bool IsUsing;

	private Transform _getObjectRoot;

	private GameObject _getEffectObj;

	private ParticleSystem _getEffectParticle;

	private ParticlePauseController _getParticlePause;

	private RectTransform _moveObjectRoot;

	private GameObject _moveEffectObj;

	private ParticleSystem _moveEffectParticle;

	private ParticlePauseController _moveParticlePause;

	private ImageCommon _moveImage;

	private Sequence _moveImageSequence;

	private Sequence _moveTailSequence;

	private AnimationCurve _moveCurve;

	private bool _isPlayingGet;

	private bool _isPlayingMove;

	private System.Action _onMoveEnd;

	[SpecialName]
	public extern AnimationCurve get_MoveCurve();

	public extern void Setup(GameObject getEffectRoot, GameObject moveEffectRoot);

	public extern void PlayGetEffect(Vector3 startWorldPos, float speed);

	public extern void StopGetEffect();

	public extern void PlayMove(Vector3 startWorldPos, Vector3 targetWorldPos, float speed, System.Action onMoveEnd);

	private extern void OnMoveEnd();

	public extern void StopMove();

	private extern void PlayMoveEffect();

	public extern void Stop();

	private extern void OnAnimationComplete();

	public extern void Pause();

	public extern void Resume();

	public extern void SetSpeed(float speed);

	public extern void SetVisible(bool isVisible);

	public extern TeamStadiumScoreEffect();

	private extern float <PlayMove>b__29_0();

	private extern void <PlayMove>b__29_1(float a);
}

