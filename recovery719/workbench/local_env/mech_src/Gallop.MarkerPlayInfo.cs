public class MarkerPlayInfo
{
	private const float LOOP_TIME = default(float);

	private const float MaxColorRate = default(float);

	public const float StartScale = default(float);

	private const float FinalScale = default(float);

	private float _startTime;

	private float _deltaTime;

	private Image _targetImage;

	private Color _color;

	private Vector3 _localScale;

	public extern void Initialize(float startTime, Image image);

	public extern void Update(float deltaTime);

	public extern MarkerPlayInfo();
}

