public class RaceShadowController : ShadowController
{
	public const float CIRCLE_SHADOW_OFFSET_Z = 0.2f;

	private float _speedRate;

	private RaceMotionId _curMotionID;

	private ShadowType _shadowType;

	private bool _isOffset;

	private Vector3 _offsetPosition;

	private Quaternion _offsetRotation;

	private Vector3 _offsetScale;

	private Func<> _onCurrentNormalizePlayTime;

	private Color <DefaultColor>k__BackingField;

	private float <RotationY>k__BackingField;

	private float <RotationZ>k__BackingField;

	private float <RotationX>k__BackingField;

	[SpecialName]
	public extern Color get_DefaultColor();

	[SpecialName]
	public extern void set_DefaultColor(Color value);

	public extern void ResetColor();

	public extern void SetOffset(Vector3 position, Quaternion rotation, Vector3 scale);

	public extern void SetParent(Transform parent, Action<> onSetParent);

	[SpecialName]
	public extern void set_IsOffset(bool value);

	[SpecialName]
	public extern bool get_IsOffset();

	[SpecialName]
	public extern float get_SpeedRate();

	[SpecialName]
	public extern void set_SpeedRate(float value);

	[SpecialName]
	public override extern void set_IsRun(bool value);

	public extern RaceShadowController(ref Context context);

	protected extern void SetUpShadow(ref Context context);

	public virtual extern void SetMotion(RaceMotionId motionID);

	public virtual extern void SetShadowType(ShadowType type);

	[SpecialName]
	public extern float get_RotationY();

	[SpecialName]
	public extern void set_RotationY(float value);

	[SpecialName]
	public extern float get_RotationZ();

	[SpecialName]
	public extern void set_RotationZ(float value);

	[SpecialName]
	public extern float get_RotationX();

	[SpecialName]
	public extern void set_RotationX(float value);

	[SpecialName]
	private extern bool get_IsRunning();

	[SpecialName]
	private extern float get_ScaleZ();

	[SpecialName]
	private extern float get_OffesetZ();

	private extern void CalcTransform(out Vector3 newPosition, out Quaternion newRotation, out Vector3 newScale);

	protected override extern void OnUpdate();

	public override extern void OnDestroy();

	public extern void SetEnableShadow(bool isEnable);
}

