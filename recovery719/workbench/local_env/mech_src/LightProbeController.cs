public class LightProbeController : MonoBehaviour
{
	private const float EffectColorRate = 1f;

	private GameObject _lightProbeCalculationTarget;

	private UnityEngine.Renderer _targetRenderer;

	private Transform _targetTransform;

	private const int LightColorIndex = 0;

	private Color[] _lightColor;

	private int _lastProbeCacheTetIndex;

	private static extern void LinearToGamma(ref Color color);

	public static extern Color GetInterpolatedProbe(Vector3 position, ref int lightProbeCacheTetIndex);

	public static extern bool GetInterpolatedProbe(Vector3 position, ref int lightProbeCacheTetIndex, Color[] color);

	[SpecialName]
	public extern GameObject get_LightProbeTarget();

	[SpecialName]
	public extern void set_LightProbeTarget(GameObject value);

	[SpecialName]
	public extern UnityEngine.Renderer get_LightProbeTargetRenderer();

	[SpecialName]
	public extern void set_LightProbeTargetRenderer(UnityEngine.Renderer value);

	[SpecialName]
	public extern Transform get_LightProbeTargetTransform();

	[SpecialName]
	public extern void set_LightProbeTargetTransform(Transform value);

	[SpecialName]
	public extern Color get_LightColor();

	[SpecialName]
	public extern Color get_EffectLightColor();

	private extern void Start();

	public extern void DoUpdate();

	public extern LightProbeController();
}

public class LightProbeController
{
	public static readonly Vector3[] LightProbeDirectional;

	static LightProbeController()
	{
		Vector3[] lightProbeDirectional = new Vector3[1];
		_ = 0;
		_ = 1.0 / 128.0;
		LightProbeDirectional = lightProbeDirectional;
	}
}

