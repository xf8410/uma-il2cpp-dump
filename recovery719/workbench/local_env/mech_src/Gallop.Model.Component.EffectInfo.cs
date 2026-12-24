internal class EffectInfo
{
	public GameObject EffectRoot;

	public Transform EffectTransform;

	public ParticleSystem[] ParticleSystemArray;

	public object DrawInMaskMaterialArray;

	public bool IsPause;

	public extern EffectInfo(GameObject instance);

	public extern void SetSimulationSpeed(float speed);

	public extern void Pause();

	public extern void Resume();

	public extern void Release();
}

