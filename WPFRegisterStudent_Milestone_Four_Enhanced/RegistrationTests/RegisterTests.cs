using WPFRegisterStudent;


namespace RegistrationTests
{
    /// <remarks>
    /// Used Google Gemini to assist in creating tests since I never did unit tests in C# before
    /// I wrote all the code myself with assistance from Gemini.
    /// </remarks>

    [TestClass]
    public sealed class RegisterTests
    {
        // Tests the AlreadyRegistered method to ensure the correct string is printed
        [TestMethod]
        public void DuplicateRegistration()
        {
            var duplicate = new RegisterButton();

            string message = duplicate.AlreadyRegistered();

            Assert.AreEqual("You have already registered for this {0} course.", message);
        }

        // Tests the EmptyBox method to ensure the correct string is printed
        [TestMethod]
        public void EmptySelection()
        {
            var noSelection = new RegisterButton();

            string message = noSelection.EmptyBox();

            Assert.AreEqual("You must select a course.", message);
        }

        // Tests the CreditLimits method to ensure the correct string is printed
        [TestMethod]
        public void CreditLimits()
        {
            var creditLimit = new RegisterButton();

            string message = creditLimit.CreditLimit();

            Assert.AreEqual("You can not register for more than 9 credit hours.", message);
        }

        // Tests the CheckPrerequisite method for missing prerequisite
        [TestMethod]
        public void MissingPrerequistite()
        {
            var prerequisite = new RegisterButton();
            string chosenCourse = "IT 330";
            Course[] courseList = new Course[0];

            string message = prerequisite.CheckPrerequisite(chosenCourse, courseList);

            Assert.AreNotEqual(string.Empty, message);
        }

        // Tests the CheckPrerequisite method for correct prerequisite course
        [TestMethod]
        public void CheckForPrerequisite()
        {
            var prerequisites = new RegisterButton();
            string chosenCourse = "IT 201";
            Course[] courseList = new Course[]
            {
                new("IT 200")
            };

            string message = prerequisites.CheckPrerequisite(chosenCourse, courseList);

            Assert.AreEqual(string.Empty, message);
        }
    }

    [TestClass]
    public sealed class CourseDatabaseTests
    {
        private string testDatabasePath;
        private CourseDatabase database;

        // Initializes the test database
        [TestInitialize]
        public void Setup()
        {
            testDatabasePath = Path.Combine(Path.GetTempPath(), $"TestCourses_{Guid.NewGuid()}.db");
            database = new CourseDatabase(testDatabasePath);
            database.InitializeDatabase();
        }

        // Cleans up the database for each new run
        [TestCleanup]
        public void Cleanup()
        {
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            if (File.Exists(testDatabasePath))
            {
                File.Delete(testDatabasePath);
            }
        }

        // Inserts the desired courseID and total credits into the test database then loads the database
        [TestMethod]
        public void InsertAndLoadCourses()
        {
            database.SaveRegistration("IT 145", 3);
            var loadedCourses = database.GetRegisteredCourseIDs();

            Assert.AreEqual(1, loadedCourses.Count);
            Assert.AreEqual("IT 145", loadedCourses[0]);
        }

        // Loads the empty database
        [TestMethod]
        public void LoadCourses()
        {
            var loadedCourses = database.GetRegisteredCourseIDs();

            Assert.AreEqual(0, loadedCourses.Count);
        }
    }
}
