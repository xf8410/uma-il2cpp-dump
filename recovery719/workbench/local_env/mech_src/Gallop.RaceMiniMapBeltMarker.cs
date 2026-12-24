public class RaceMiniMapBeltMarker : MonoBehaviour
{
	private const float TIMING = 0.375f;

	private const float FADE_TIME = 1.15f;

	private Image[] _stars;

	private int _playIndex;

	private float _deltaTime;

	private Animator[] _starAnimator;

	private FadeInfo[] _fadeInfo;

	private int _starsNum;

	private extern void Start();

	private extern void Play();

	private extern void OnUpdateCrossFade();

	private extern void Update();

	public extern RaceMiniMapBeltMarker();
}

