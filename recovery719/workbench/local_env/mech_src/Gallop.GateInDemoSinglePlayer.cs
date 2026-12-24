public class GateInDemoSinglePlayer : global::GateInDemoPlayer
{
	private const float DEFAULT_NEAR_CLIP = 1f;

	private Step _step;

	private float _totalTime;

	private int _gateInAssetPathId;

	private GateInDemoParam _demoParamData;

	[SpecialName]
	public virtual extern bool get_IsFinish();

	[SpecialName]
	protected virtual extern float get_Cut2LandscapeCameraFov();

	protected virtual extern void SetCameraNearFar(int cutNo);

	protected virtual extern void GotoCut2();

	private extern void SetGotoCu2CameraAnimation();

	private extern void UpdateModelPosition(float rate);

	public virtual extern void AlterUpdate(float deltaTime);

	public virtual extern void Release();

	public virtual extern void Skip();

	private extern Vector3 CalcCharacterPosition(GateInDemoParam param, Vector3 forward, int horseIndex, int horseNum, bool delayCharacter);

	private extern int GetDelayCharacterIndex(int horseNum);

	protected virtual extern void OnInitialize(RaceViewReplay view, GateInDemoParam paramData);

	public extern GateInDemoSinglePlayer();
}

