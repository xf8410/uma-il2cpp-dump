public class TeamStadiumScorePlate : MonoBehaviour
{
	private const float ENTER_ANIM_1_TIME = 0.1f;

	private const Ease ENTER_ANIM_1_EASE = default(Ease);

	private const float ENTER_ANIM_2_TIME = 0.266f;

	private const Ease ENTER_ANIM_2_EASE = default(Ease);

	private const float ENTER_ANIM_3_TIME = 0.33f;

	private const Ease ENTER_ANIM_3_EASE = default(Ease);

	private const float ENTER_ANIM_3_OFFSET_Y = -20f;

	private RawImageCommon _scoreNameRawImage;

	private ImageCommon[] _scoreValueImageArray;

	private ImageCommon _scoreValueCommaImage;

	private RectTransform _cachedRect;

	private bool _isVisible;

	private Sprite[] _numberSpriteArray;

	private TeamStadiumScoreEffect _effect;

	private Vector3 _effectTargetPos;

	private System.Action _onEffectMoveEnd;

	private Sequence _sequence;

	private bool <IsUsing>k__BackingField;

	[SpecialName]
	public extern bool get_IsUsing();

	[SpecialName]
	private extern void set_IsUsing(bool value);

	public extern void Setup();

	public extern void Play(Texture2D nameTexture, int score, Vector2 pos, Vector3 effectTargetPos, float speed, TeamStadiumScoreEffect effect, System.Action onEffectMoveEnd);

	public extern void Stop();

	private extern void InitScoreNameTexutre(Texture2D nameTexture);

	private extern void InitScoreValueSprite(int score);

	private extern void PlayEnterAnimation(float speed);

	private extern void OnAnim1End();

	private extern void OnAnim2End();

	private extern void OnAnimationComplete();

	public extern void Pause();

	public extern void Resume();

	public extern void SetSpeed(float speed);

	public extern void SetVisible(bool isVisible);

	public extern bool IsVisible();

	private extern void InitSprites();

	public extern TeamStadiumScorePlate();
}

