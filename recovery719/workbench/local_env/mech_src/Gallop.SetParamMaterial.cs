public class SetParamMaterial
{
	private Material _cacheMaterial;

	private string _cacheMaterialName;

	private readonly Dictionary<PropertyId, int> _defaultParamDict;

	private readonly Dictionary<PropertyId, Texture> _defaultTextureDict;

	private readonly bool _needReleaseMaterial;

	[SpecialName]
	public extern string get_GetCacheMaterialName();

	public extern SetParamMaterial(Material material, bool needReleaseMaterial);

	private extern void TryCacheMaterialDefaultParam(Material material, PropertyId propertyId);

	private extern void TryCacheMaterialDefaultTexture(Material material, PropertyId propertyId);

	private extern bool IsStencilShader();

	public extern void SetStencilId(int stencilId);

	public extern void SetStencilComp(CompareFunction stencilComp);

	public extern void SetStencilOp(StencilOp stencilOp);

	public extern void SetMaterialParams(int? stencilId, CompareFunction? stencilComp, StencilOp? stencilOp);

	public extern void SetMaterialHologlamParams(HologramParam hologramParam, float currentTime);

	public extern void ResetMaterialParams();

	public extern void ResetMaterialParam(PropertyId propertyId);

	public extern void SetTexture(PropertyId propertyId, Texture texture);

	public extern void ResetTexture(PropertyId propertyId);

	public extern void Release();
}

