namespace WPFRegisterStudent
{
    /// <remarks>
    /// This project was created with assistance from Google Gemini for brainstorming purposes to help minimize scope creep.
    /// All code implemented in this project was written by me unless stated otherwise.
    /// </remarks>

    class CourseList
    {
       public static Course[] ListofCourses()
        {
            // Creates an array containing the names of the courses
            Course[] courseList = new Course[] {
                new Course("IT 145"),
                new Course("IT 200"),
                new Course("IT 201"),
                new Course("IT 270"),
                new Course("IT 315"),
                new Course("IT 328"),
                new Course("IT 330")
            };

            return courseList; // Returns courseList array
        }
    }
}