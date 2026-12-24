public class CameraFrustum
{
	private const float FRUSTUM_SCALE = 1.15f;

	public static readonly Matrix4x4 FRUSTUM_SCALE_MATRIX;

	static CameraFrustum()
	{
		//IL_000f: Expected VT, but got F4
		//IL_0048: Expected I, but got Obj
		Matrix4x4 fRUSTUM_SCALE_MATRIX = Matrix4x4.Scale((Vector3)1.15f);
		float m = fRUSTUM_SCALE_MATRIX.m02;
		float m2 = fRUSTUM_SCALE_MATRIX.m03;
		float m3 = fRUSTUM_SCALE_MATRIX.m01;
		nint num = (nint)typeof(CameraFrustum);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ X8_v5 (Il2CppClass<CameraFrustum>)+B8]");
		nint num2 = 0;
		FRUSTUM_SCALE_MATRIX = fRUSTUM_SCALE_MATRIX;
	}
}

public struct CameraFrustum
{
	private const int FRUSTUM_ARRAY_SIZE = default(int);

	private bool _isInitialize;

	private object _cornerArray;

	private bool _isEnable;

	private Camera _camera;

	[SpecialName]
	public extern Camera get_Camera();

	[SpecialName]
	public extern void set_Camera(Camera value);

	public extern void Initialize(Camera camera);

	public extern void CalculateFrustumCorner();

	public extern void CalculateFrustumCornerNearFar(float near, float far);

	public extern bool IsInsideBounds(ref Bounds bounds);
}

