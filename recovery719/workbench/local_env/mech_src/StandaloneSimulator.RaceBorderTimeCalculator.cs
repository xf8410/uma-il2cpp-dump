public abstract class RaceBorderTimeCalculator
{
	public static float CalcBorderTime(int courseDistance, float endAfterPhaseDistance, float baseSpeed, float lastSpurtSpeed)
	{
		float num = endAfterPhaseDistance / lastSpurtSpeed;
		float num2 = (float)courseDistance - endAfterPhaseDistance;
		float num3 = num2 / baseSpeed;
		return num3 + num;
	}
}

