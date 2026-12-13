using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPFRegisterStudent
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Course choice;
        int totalCredits = 0;


        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            Course course1 = new Course("IT 145");
            Course course2 = new Course("IT 200");
            Course course3 = new Course("IT 201");
            Course course4 = new Course("IT 270");
            Course course5 = new Course("IT 315");
            Course course6 = new Course("IT 328");
            Course course7 = new Course("IT 330");


            this.comboBox.Items.Add(course1);
            this.comboBox.Items.Add(course2);
            this.comboBox.Items.Add(course3);
            this.comboBox.Items.Add(course4);
            this.comboBox.Items.Add(course5);
            this.comboBox.Items.Add(course6);
            this.comboBox.Items.Add(course7);


            this.textBox.Text = "";
        }

        private void button_Click(object sender, RoutedEventArgs e)
        {
            choice = (Course)(this.comboBox.SelectedItem);

            // TO DO - Create code to validate user selection (the choice object)
            // and to display an error or a registation confirmation message accordinlgy
            // Also update the total credit hours textbox if registration is confirmed for a selected course

            if (totalCredits < 9 && !listBox.Items.Contains(choice)) // Checks if the course is in listbox and total credits is less than 9
            {
                this.listBox.Items.Add(choice); // Adds selected course to box when button is clicked
                label3.Content = String.Format("Registration confirmed for course {0}", choice); // Confirms class is registered
                totalCredits += 3; // Adds 3 to the total credits variable
                this.textBox.Text = totalCredits.ToString(); // Adds the total credits number to the textbox and converts the number into a string
            }
            else if (totalCredits >= 9) // Checks if total credits is greater than or equal to 9
            {
                label3.Content = "You can not register for more than 9 credit hours."; // Tells user they hit the credit limit
            }
            else if (listBox.Items.Contains(choice)) // Checks if the course is already in the listbox
            {
                label3.Content = String.Format("You have already registered for this {0} course.", choice); // Tells user they are already registered
            }
        }
    }
}