public class RaceResultBoardCamera : MonoBehaviour
{
	private const float VIEWPORT_OFFSET_Y_DEST = -0.5f;

	private const float VIEWPORT_OFFSET_Y_DEFAULT = -1f;

	private const float VIEWPORT_X_LANDSCAPE = 0.5f;

	private const float VIEWPORT_Y_LANDSCAPE = 0f;

	private const float VIEWPORT_W_LANDSCAPE = 0.5f;

	private const int RESULT_BOARD_CAMERA_DEPTH = 2;

	private Camera _camera;

	private bool _isMoveCamera;

	private extern void Start();

	private extern void OnDestroy();

	private extern void Update();

	public extern void UpdateMove();

	public extern void SetActive(bool isActive);

	public extern void StartMoveCamera();

	private extern void SetViewportOffset(Vector2 offset);

	private extern void SetViewport(Rect rect);

	private extern Rect GetViewport();

	private extern Vector2 GetViewportOffset();

	public extern RaceResultBoardCamera();
}

