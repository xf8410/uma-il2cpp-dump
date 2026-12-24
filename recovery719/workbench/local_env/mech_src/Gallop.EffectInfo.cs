public class EffectInfo
{
	public readonly ColorType ColorType;

	public readonly SizeType SizeType;

	public extern EffectInfo(ColorType colorType, SizeType sizeType);
}

internal struct EffectInfo
{
	public GameObject RootObject;

	public string Path;

	public extern void Destroy();
}

