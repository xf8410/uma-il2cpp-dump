public class CourseAudience
{
	private const string ShaderAppTimePropertyName = "_AppTime";

	private int _appTimePropertyID;

	private GameObject _audienceObject;

	private float _totalTime;

	private UnityEngine.Renderer[] _renderer;

	private Material[][] _materialArray;

	private AudienceImpostorsRenderer _impostorsRenderer;

	private CourseAudienceGroup _group;

	private bool _isEnabledGroup;

	[SpecialName]
	public extern GameObject get_AudienceObject();

	public extern void Init(GameObject audiencePrefab, Texture audienceTexture, AudienceImpostorsAssetLoader impostorsLoader, Transform parent);

	public extern void Update(float deltaTime);

	public extern void SetStencil(int? stencilId, CompareFunction? stencilComp, StencilOp? stencilOp);

	public extern void ResetStencil();

	public extern void Release();

	public extern void Exit();

	public extern void SetActiveAudienceGroup(int groupId, bool active);

	public extern void SetActiveAudience(bool active);

	public extern CourseAudience();
}

