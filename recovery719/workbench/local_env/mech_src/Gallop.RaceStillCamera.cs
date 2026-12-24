public class RaceStillCamera
{
	private const int STILL_RENDERER_SLOT_COUNT = 2;

	private const int INVALID_ID = -1;

	private const int CHARA_BACK_RENDERQUE_OFFSET = -100;

	private const int CHARA_BACK_OFFSET_Z = 30;

	private RaceCameraManager _cameraManager;

	private NoSpineStillRenderer[] _noSpineStillRendererArray;

	private int[] _stillIdArray;

	private bool _isCharaBack;

	public extern void Initialize(RaceCameraManager cameraManager);

	public extern void OnFinish();

	public extern void Show(int id);

	public extern void Hide();

	private extern bool IsVisibleStill(int slot, int id);

	private extern bool IsVisibleAny(int slot);

	private extern int GetSlot(int id);

	private extern void SetStillRenderQueue(int slot, int queueOffset);

	private extern void LoadStillTexture(int slot, int id);

	private extern void UnloadStillTexture(int slot);

	private extern void UpdateStill(int slot);

	public extern void UpdatePadding(int id, float padding, Color paddingColor);

	public extern void UpdateBackGroundColor(Color backColor);

	public extern void CrossFade(int oldId, int newId, float fadeRate);

	private extern void LoadStillTextureOnFade(int oldSlot, int oldId, int newSlot, int newId);

	public extern void UpdateIsCharaBack(bool isCharaBack);

	public extern void SetStillDrawPos_Queue(float charaZPos);

	public extern void SetStillDrawCamera(float fov);

	public extern void CrossFadeRaceCamera(int id, float fadeRate);

	public extern void SetOffset(int id, Vector2 offset);

	public extern void SetScale(int id, float scale);

	public extern RaceStillCamera();
}

