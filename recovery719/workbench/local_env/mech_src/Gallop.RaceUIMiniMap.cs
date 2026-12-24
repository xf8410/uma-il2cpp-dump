public class RaceUIMiniMap : MonoBehaviour
{
	private const int MINIMAP_BAR_POOL_MAX = 2;

	private const int MINIMAP_BAR_INTERVAL = 200;

	private const int MINIMAP_BAR_MARGIN = 250;

	private const float MINIMAP_X_MIN = -360f;

	private const float MINIMAP_X_MAX = 360f;

	private const float MINIMAP_Y_MIN = -6f;

	private const float MINIMAP_Y_MAX = 10f;

	private const float MINIMAP_W_MAX = 720f;

	private const float BELT_MARKER_X_MIN = 168f;

	private const float BELT_MARKER_X_MAX = 714f;

	private const float BELT_MARKER_W = 714f;

	private const float BELT_MARKER_X_OFFSET_R = 48f;

	private const float BELT_MARKER_CROSS_FADE_END_RATE = 0.7f;

	private CanvasGroup _miniMapGroup;

	private bool _isEnableMinimapGroup;

	private RectTransform _miniMapTransform;

	private bool _hasMiniMapShown;

	private bool _hasMiniMapHidden;

	private RaceManager _raceManager;

	private float _courseOnlyDistance;

	private float _runUpDistance;

	private bool _isLeftRotation;

	private int _horseNum;

	private float _showMoveTime;

	private float _hideMoveTime;

	private float _showDistance;

	private Vector2 _showPos;

	private RectTransform _imageBeltMarkerTransform;

	private Image _imageBeltMarker;

	private Image _imageBeltMarkerOver;

	private float _beltMarkerOverAlpha;

	private GameObject _imagePlayerHorseMarker;

	private CanvasGroup _imagePlayerHorseMarkerGroup;

	private PartsRaceHorseIcon[] _horseIconArray;

	private RectTransform _miniMapBar;

	private MiniMapBarInfo[] _miniMapBarPool;

	private GameObject _mapBarPrefab;

	private ImageCommon[] _imagePhaseMarker;

	private RectTransform[] _imagePhaseMarkerTransform;

	private Image _imageMapStart;

	private Image _imageMapGoal;

	private extern void Awake();

	public extern void SetupUI(float showDistance, float showMoveTime, float hideMoveTime);

	public extern void Release();

	private extern void InitStartAndGoal();

	private extern void InitBeltMarker();

	private extern void ShowMiniMap();

	private extern void HideMiniMap();

	public extern void SetVisible(bool isVisible);

	public extern bool IsVisible();

	public extern void AlterUpdate();

	private extern void InitHorseIcon();

	private extern void InitPlayerHorseMarker();

	private extern void InitMiniMapPhaseMarker();

	private extern float GetRestBarPosition(float distance, float maxDistance, float distanceRange);

	private extern void InitMiniMapBarPool();

	private extern MiniMapBarInfo CreateMiniMapBarInfo();

	private extern void ClearMiniMapBarUsedFlag();

	private extern void DisableUnusedMiniMapBar();

	private extern MiniMapBar GetMiniMapBar(int restDistance);

	public extern RaceUIMiniMap();

	private extern void <HideMiniMap>b__48_0();
}

