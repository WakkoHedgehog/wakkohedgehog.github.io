using System.Collections.Generic;

namespace WPFRegisterStudent
{
    /// <remarks>
    /// This project was created with assistance from Google Gemini for brainstorming purposes to help minimize scope creep.
    /// All code implemented in this project was written by me unless stated otherwise.
    /// </remarks>

    public class Course
    {
        private string name = "";
        public bool isRegisteredAlready = false;

        public Course(string name)
        {
            this.name = name;
        }
        // Sets name of the course
        public void setName(string name) 
        {
            this.name = name;
        }
        // Gets name of the course
        public string getName() 
        {
            return name;
        }
        // returns registered status of course
        public bool IsRegisteredAlready()
        {
            return isRegisteredAlready;
        }
        
        // Switches registered status to true
        public void SetToRegistered()
        {
            isRegisteredAlready = true;
        }
        // Returns course name
        public override string ToString()
        {
            return getName();
        }
        // Creates a Dictionary for course prerequisites
        public static Dictionary<string, string> Prerequisites()
        {
            Dictionary<string, string> prerequisite = new Dictionary<string, string>();
            prerequisite.Add("IT 201", "IT 200");
            prerequisite.Add("IT 315", "IT 270");
            prerequisite.Add("IT 330", "IT 328");

            return prerequisite;
        }
    }
}
