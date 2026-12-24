public class CourseCamera : MonoBehaviour
{
	private Camera _camera;

	private Vector3 _startPosition;

	private Vector3 _endPosition;

	private Quaternion _startRotation;

	private Quaternion _endRotation;

	private float _deltaTime;

	private Transform _transform;

	public const float TotalLoopTime = 94f;

	private const float LoopTime = 47f;

	[SpecialName]
	public extern Camera get_CameraComponent();

	public extern void Initialize(Transform parent, bool isStoryRace);

	public extern void SetMemberListPosition(Vector3 startPos, Quaternion startRot, Vector3 endPos, Quaternion endRot);

	public extern void Set();

	public extern void Unset();

	private extern void Update();

	public extern void AddDeltaTime(float dt);

	public static extern void UpdateCamera(Transform target, Vector3 startPos, Quaternion startRot, Vector3 endPos, Quaternion endRot, float time);

	public extern CourseCamera();
}

