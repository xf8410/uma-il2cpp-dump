public class CourseLaneAnim : ScriptableObject
{
	public const float LANE_FRAME_NUM = 1000f;

	public float length;

	public int Distance;

	public Key key;

	private unsafe static System.Numerics.Quaternion GetRotation(Key key, float frame)
	{
		//IL_0016: Invalid comparison between F4 and I4
		//IL_003a: Expected F4, but got I8
		//IL_006c: Invalid comparison between I4 and F4
		//IL_00ee: Expected Ref, but got VT
		//IL_009f: Expected I4, but got F4
		//IL_009f: Expected Ref, but got VT
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected I4, but got Unknown
		//IL_00be: Expected Ref, but got VT
		//IL_00d8: Expected VT, but got F4
		//IL_00d8: Expected VT, but got F4
		UnityEngine.Quaternion[] rotation = key.rotation;
		float num = ((frame != 2.139095E+09f) ? frame : 2.1474836E+09f);
		int num2 = rotation.Length;
		int num3 = num2 - 1;
		if ((float)num3 > num)
		{
			float amount = frame - num;
			UnityEngine.Quaternion rotation2 = ((Key*)key)->GetRotation((int)num);
			int index = (int)(num + 1);
			UnityEngine.Quaternion rotation3 = ((Key*)key)->GetRotation(index);
			return (System.Numerics.Quaternion)System.Numerics.Quaternion.Lerp((UnityEngine.Quaternion)frame, (UnityEngine.Quaternion)frame, amount);
		}
		return (System.Numerics.Quaternion)((Key*)key)->GetRotation(num3);
	}

	private unsafe static System.Numerics.Vector3 GetPosition(Key key, float frame)
	{
		//IL_0404: Invalid comparison between F4 and I4
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Expected Obj, but got Unknown
		//IL_0012: Expected F4, but got I8
		//IL_0468: Expected I, but got Obj
		//IL_0489: Expected VT, but got I
		//IL_0048: Invalid comparison between F4 and I4
		//IL_0083: Invalid comparison between F4 and I4
		//IL_0103: Invalid comparison between I4 and F4
		//IL_00d6: Invalid comparison between F4 and I4
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected I4, but got Unknown
		//IL_01a1: Expected F4, but got I
		//IL_0326: Expected F4, but got I4
		//IL_01fc: Expected F4, but got I4
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Expected I4, but got Unknown
		//IL_0356: Expected F4, but got I
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected I4, but got Unknown
		//IL_01ee: Expected F4, but got I
		//IL_027a: Expected Obj, but got F4
		//IL_02be: Expected F4, but got I
		//IL_0381: Expected F4, but got I4
		//IL_02fb: Expected Obj, but got F4
		//IL_0318: Expected F4, but got I
		//IL_0399: Expected Obj, but got F4
		//IL_03b6: Expected F4, but got I
		float num = ((frame != 2.139095E+09f) ? frame : 2.1474836E+09f);
		object obj = num & 0x80000000L;
		nint num14 = default;
		if (obj == null)
		{
			float[] valueX = key.valueX;
			int num2 = valueX.Length;
			if (num < (float)num2)
			{
				float[] valueZ = key.valueZ;
				int num3 = valueZ.Length;
				if (num < (float)num3)
				{
					float[] valueY = key.valueY;
					if (valueY != null)
					{
						int num4 = valueY.Length;
						if (!(num < (float)num4))
						{
							goto IL_045a;
						}
					}
					int num5 = num2 - 1;
					if ((float)num5 > num)
					{
						float x = valueX[num];
						float y = ((valueY == null) ? 0f : valueY[num]);
						float z = valueZ[num];
						System.Numerics.Vector3 vector = default;
						vector.Z = 0f;
						vector.X = 0f;
						vector = new System.Numerics.Vector3(x, y, z);
						float[] valueX2 = key.valueX;
						float num6 = num + 1f;
						object obj2 = num6 << 2;
						object obj3 = (object)valueX2 + obj2;
						float[] valueY2 = key.valueY;
						float x2 = vector.X;
						float y2 = vector.Y;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v483 @ X10_v13+20]");
						float x3 = 0f;
						float z2 = vector.Z;
						float y3;
						if (valueY2 != null)
						{
							object obj4 = num6 << 2;
							object obj5 = (object)valueY2 + obj4;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v488 @ X9_v12+20]");
							y3 = 0f;
						}
						else
						{
							y3 = 0f;
						}
						float[] valueZ2 = key.valueZ;
						object obj6 = num6 << 2;
						object obj7 = (object)valueZ2 + obj6;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v380 @ X8_v17+20]");
						float z3 = 0f;
						float num7 = frame - num;
						float y4 = new System.Numerics.Vector3(x3, y3, z3).Y;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @8E0AB4C");
					}
					else
					{
						int num8 = num5 << 2;
						int num9 = valueX + num8;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v452 @ X10_v6 (System.Int32)+20]");
						float x4 = 0f;
						float y5;
						if (valueY != null)
						{
							int num10 = num5 << 2;
							int num11 = valueY + num10;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v470 @ X10_v9 (System.Int32)+20]");
							y5 = 0f;
						}
						else
						{
							y5 = 0f;
						}
						int num12 = num5 << 2;
						int num13 = valueZ + num12;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v379 @ X8_v13 (System.Int32)+20]");
						float z4 = 0f;
						System.Numerics.Vector3 vector2 = new System.Numerics.Vector3(x4, y5, z4);
						num14 = (nint)(&vector2);
					}
					goto IL_0484;
				}
			}
		}
		goto IL_045a;
		IL_0484:
		return (System.Numerics.Vector3)num14;
		IL_045a:
		num14 = (nint)typeof(RaceUtilMath);
		goto IL_0484;
	}

	public unsafe void Sample(out UnityEngine.Vector3 position, out UnityEngine.Quaternion rotation, float time)
	{
		//IL_0017: Expected VT, but got Ref
		//IL_002b: Expected F4, but got I
		//IL_0038: Expected VT, but got Ref
		//IL_005b: Expected F4, but got VT
		Key key = this.key;
		object obj = default;
		System.Numerics.Vector3 position2 = GetPosition((Key)(&obj), time);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.CourseLaneAnim)+30]");
		float y = 0f;
		object obj2 = default;
		System.Numerics.Quaternion rotation2 = GetRotation((Key)(&obj2), time);
		position.x = time;
		position.y = (float)key;
		float z = default;
		position.z = z;
		rotation.x = time;
		rotation.y = y;
		rotation.z = z;
		float w = default;
		rotation.w = w;
	}

	public unsafe void Sample(out System.Numerics.Vector3 position, out System.Numerics.Quaternion rotation, float time)
	{
		//IL_0017: Expected VT, but got Ref
		//IL_0035: Expected F4, but got VT
		//IL_0052: Expected F4, but got I
		//IL_005f: Expected VT, but got Ref
		Key key = this.key;
		object obj = default;
		System.Numerics.Vector3 position2 = GetPosition((Key)(&obj), time);
		position.X = time;
		position.Y = (float)key;
		float z = default;
		position.Z = z;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.CourseLaneAnim)+30]");
		float y = 0f;
		object obj2 = default;
		System.Numerics.Quaternion rotation2 = GetRotation((Key)(&obj2), time);
		rotation.X = time;
		rotation.Y = y;
		rotation.Z = z;
		float w = default;
		rotation.W = w;
	}

	public float Distance2Time(float distance)
	{
		int distance2 = Distance;
		float num = distance / (float)distance2;
		return num * 1.1488461E+09f;
	}
}

