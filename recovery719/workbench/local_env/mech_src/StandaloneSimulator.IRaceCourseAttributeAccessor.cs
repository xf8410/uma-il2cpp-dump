public interface IRaceCourseAttributeAccessor
{
	List<CourseStraight> GetStraightList();

	List<CourseStraight> GetStraightListByType(StraightFrontType type);

	List<CourseCorner> GetCornerList();

	List<CourseSlope> GetSlopeList();
}

