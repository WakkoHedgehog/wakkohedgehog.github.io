using System;
using System.Windows;

/// <remarks>
/// This project was a created with assistance from Google Gemini for brainstorming purposes to help minimize scope creep.
/// All code implemented in this project was written by me unless  stated otherwise.
/// </remarks>
namespace WPFRegisterStudent
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Course choice;

        RegisterButton registerButton = new RegisterButton(); // Creates new instance of RegisterButton class

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Populates combobox with array from CourseList class
            foreach (Course course in CourseList.ListofCourses())
            {
                this.comboBox.Items.Add(course);
            }

            this.textBox.Text = ""; // Shows the textbox as empty when program runs
        }

        private void button_Click(object sender, RoutedEventArgs e)
        {
            choice = (Course)(this.comboBox.SelectedItem);

            if (registerButton.CanRegister() && !listBox.Items.Contains(choice) && comboBox.SelectedItem != null)
            {
                this.listBox.Items.Add(choice); // Adds selected course to box when button is clicked
                label3.Content = String.Format(registerButton.ConfirmRegistration(), choice); // Confirms class is registered
                this.textBox.Text = registerButton.TotalCredits().ToString(); // Adds the total credits number to the textbox and converts the number into a string
            }
            else if (!registerButton.CanRegister())
            {
                label3.Content = String.Format(registerButton.CreditLimit());
            }
            else if (listBox.Items.Contains(choice)) // Checks if the course is already in the listbox
            {
                label3.Content = String.Format(registerButton.AlreadyRegistered(), choice); // Tells user they are already registered
            }
            else if (comboBox.SelectedItem == null)
            {
                label3.Content = String.Format(registerButton.EmptyBox()); // Tells user to select a course if one is not selected
            }
        }
    }
}