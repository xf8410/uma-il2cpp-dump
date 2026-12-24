public class CourseBillboardController : MonoBehaviour
{
	private BillboardInfo[] _billboardObject;

	private Transform _cacheTransform;

	private bool _isInitialize;

	[SpecialName]
	public extern BillboardInfo[] get_billboardObject();

	[SpecialName]
	public extern void set_billboardObject(BillboardInfo[] value);

	public extern void Initialize();

	private extern void Awake();

	private extern void OnDestroy();

	private extern void OnBeginCameraCallback(ScriptableRenderContext context, Camera camera);

	public extern void SetRotationType(RotationType rotationType);

	public extern CourseBillboardController();
}

