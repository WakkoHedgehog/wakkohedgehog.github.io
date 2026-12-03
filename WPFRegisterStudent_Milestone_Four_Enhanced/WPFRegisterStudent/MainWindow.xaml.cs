using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace WPFRegisterStudent
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// <remarks>
    /// This project was created with assistance from Google Gemini for brainstorming purposes to help minimize scope creep.
    /// All code implemented in this project was written by me unless stated otherwise.
    /// </remarks>

    public partial class MainWindow : Window
    {
        Course choice;

        RegisterButton registerButton = new RegisterButton(); // Creates new instance of RegisterButton class
        CourseDatabase database = new CourseDatabase(); // Creates new instance of CourseDatabase class

        public MainWindow()
        {
            InitializeComponent();
            database.InitializeDatabase();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Populates combobox with array from CourseList class
            foreach (Course course in CourseList.ListofCourses())
            {
                this.comboBox.Items.Add(course);
            }

            this.textBox.Text = ""; // Shows the textbox as empty when program runs
            
            List<string> courseIDs = database.GetRegisteredCourseIDs(); // Creates the courseID list to store the registered course ids

            // Goes through the stored course ids and populates the list box when the window loads
            // Google Gemini gave me the starting foreach loop to get me started
            foreach (string courseID in courseIDs)
            {
                this.listBox.Items.Add(courseID);
                this.textBox.Text = registerButton.TotalCredits().ToString();
            }
        }

        private void button_Click(object sender, RoutedEventArgs e)
        {
            // Restructored with the assistance of Google Gemini for better readability
            // Checks if selection box is empty
            if (comboBox.SelectedItem == null)
            {
                label3.Content = String.Format(registerButton.EmptyBox());
                return;
            }

            choice = (Course)(this.comboBox.SelectedItem); // Sets the user choice to selected box
            string message = registerButton.CheckPrerequisite(comboBox.SelectedItem.ToString(), listBox.Items.OfType<Course>()); // Sets prerequisite message for certain courses
            
            if (!registerButton.CanRegister()) // Checks if user can register a course
            {
                label3.Content = String.Format(registerButton.CreditLimit());
            }
            else if (listBox.Items.Contains(choice)) // Checks if the course is already in the listbox
            {
                label3.Content = String.Format(registerButton.AlreadyRegistered(), choice); // Tells user they are already registered
            }
            else if (message != null && message != string.Empty) // Checks if the message is empty before adding course
            {
                label3.Content = message;
            }
            else
            {
                this.listBox.Items.Add(choice); // Adds selected course to box when button is clicked
                label3.Content = String.Format(registerButton.ConfirmRegistration(), choice); // Confirms class is registered
                this.textBox.Text = registerButton.TotalCredits().ToString(); // Adds the total credits number to the textbox and converts the number into a string
                database.SaveRegistration(choice.ToString(), 3); // Calls the save registration method in the database class to save selection
            }
        }
    }
}