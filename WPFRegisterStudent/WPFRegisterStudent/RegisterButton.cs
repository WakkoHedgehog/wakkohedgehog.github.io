/// <remarks>
/// This project was a created with assistance from Google Gemini for brainstorming purposes to help minimize scope creep.
/// All code implemented in this project was written by me unless  stated otherwise.
/// </remarks>
namespace WPFRegisterStudent
{
    class RegisterButton
    {
        int totalCredits = 0;
        int credits = 0;
        // Checks if total credits is less than 9, then adds 3 credits and returns the total
       public int TotalCredits()
        {
            if (totalCredits < 9)
            {
                credits += 3;
                totalCredits = credits;
            }

            return totalCredits;
        }

        public string ConfirmRegistration()
        {
            return "Registration confirmed for course {0}"; // Confirms registration
        }

        public string CreditLimit()
        {
            return "You can not register for more than 9 credit hours."; // Tells user they hit the credit limit
        }

        public string AlreadyRegistered()
        {
            return "You have already registered for this {0} course."; // Tells user they are already registered
        }

        public string EmptyBox()
        {
            return "You must select a course."; // Notifies user to select course
        }

        // Added with the help of Gemini (Nov 2026)
        // Used to check if total credits is less than 9 to allow a course to be registered
        public bool CanRegister()
        {
            return totalCredits < 9;
        }
    }
}
         
            
