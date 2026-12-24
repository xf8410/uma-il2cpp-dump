public class RaceCameraBusSettingHelper
{
	private readonly SoundParam _soundParam;

	private RaceBusType _prevBusType;

	public extern RaceCameraBusSettingHelper(SoundParam sound);

	public extern void Enable(float fov, Vector3 cameraPos, Vector3 cameraForward, int targetHorseIndex);

	public extern void Enable(float fov, Vector3 cameraPos, Vector3 cameraForward, Vector3 targetPos, Vector3 targetForward);

	public extern void Disable();

	private extern RaceBusType GetBusString(float fov, float distance, float dotAbs);

	private extern FovType GetFovType(float fov);

	private extern DistanceType GetDistanceType(FovType fovType, float distance);

	private extern bool GetVertical(float dotAbs);
}

