public class RaceResultListPyramid
{
	public static readonly CharaGradeType[][] FLASH_ID_CHARA_GRADE_ARRAY_ARRAY;

	static RaceResultListPyramid()
	{
		CharaGradeType[] array = new CharaGradeType[1] { CharaGradeType.Open };
		CharaGradeType[] array2 = new CharaGradeType[1] { CharaGradeType.G3Silver };
		CharaGradeType[] array3 = new CharaGradeType[1] { CharaGradeType.G3Gold };
		CharaGradeType[] array4 = new CharaGradeType[1] { CharaGradeType.G2Silver };
		CharaGradeType[] array5 = new CharaGradeType[1] { CharaGradeType.G2Gold };
		CharaGradeType[] array6 = new CharaGradeType[1] { CharaGradeType.G1Bronze };
		CharaGradeType[] array7 = new CharaGradeType[1] { CharaGradeType.G1Silver };
		CharaGradeType[] array8 = new CharaGradeType[1] { CharaGradeType.G1Gold };
		FLASH_ID_CHARA_GRADE_ARRAY_ARRAY = new CharaGradeType[9][]
		{
			new CharaGradeType[2]
			{
				CharaGradeType.Debut,
				CharaGradeType.NoWin
			},
			array,
			array2,
			array3,
			array4,
			array5,
			array6,
			array7,
			array8
		};
	}
}

