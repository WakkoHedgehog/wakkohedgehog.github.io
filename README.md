<details>
  <summary> Capstone </summary>
    <details>
      <summary> Self Assessment </summary>
      This is my Self-Assessment paper.<br>
      <a href="https://github.com/WakkoHedgehog/wakkohedgehog.github.io/blob/main/Self%20Assessment.docx">Self Assessment</a>
    </details>
    <details>
      <summary> Original Project </summary>
      This is the original WPF Course Registration project.<br>
      <a href="https://github.com/WakkoHedgehog/wakkohedgehog.github.io/blob/main/WPFRegisterStudent_Original">Original WPF Desktop Application</a>
    </details>
    <details>
      <summary> Code Review </summary>
      This is my Code Review video.<br>
      <iframe width="560" height="312" src="https://youtube.com/embed/ixw_NPiM1Ew" title="Capstone Code Review" frameborder="0" allowfullscreen></iframe>
    </details>

  <details>
    <summary> Category One Enhancement: Software Design and Engineering </summary>
    For this enhancement, I decoupled the UI elements and logic and put the logic code inside of a custom register button class, then called the corresponding methods
    to have the UI elements display the correct data. I also took the course list
    and put it inside of an array in a custom CourseList class. Then I called that class and array to populate the ComboBox element with the courses using a foreach loop.<br>
    <a href="https://github.com/WakkoHedgehog/wakkohedgehog.github.io/tree/main/WPFRegisterStudent">WPF Desktop Appication</a><br>
    <a href="https://github.com/WakkoHedgehog/wakkohedgehog.github.io/blob/main/Milestone%20Two%20Narrative.docx">Enhancement Narrative</a>
  </details>

  <details>
    <summary> Category Two Enhancement: Algorithms and Data Structure </summary>
    I took the feedback from my instructor from the first enhancement and added MSTests to test and verify the correct strings are displayed and to ensure the correct prerequisite course is selected. I added a Dictionary in the Course class to set the prerequisite courses.
    Then I created a method inside the register button to check the selected courses for a prerequisite course. If there is one then the program wouldn't add that course and would notify the user to select the prerequisite course instead.<br>
    <a href="https://github.com/WakkoHedgehog/wakkohedgehog.github.io/tree/main/WPFRegisterStudent_Milestone_Three_Enhanced">WPF Desktop Application</a><br>
    <a href="https://github.com/WakkoHedgehog/wakkohedgehog.github.io/blob/main/Milestone%20Three%20Narrative.docx">Enhancement Narrative</a>
  </details>
  
  <details>
  <summary> Category Three Enhancement: Databases </summary>
  I considered using the feedback from Enhancement Two of adding a prerequisite chain and detecting if the user has completed a course instead of just checking for registered courses. That is a feature I could potentially add later on. I did add an SQLite database to store the registered course list when the register button is clicked.
  Then when the program is loaded up, it will load the database and display the saved course list inside of the ComboBox.<br>
  <a href="https://github.com/WakkoHedgehog/wakkohedgehog.github.io/tree/main/WPFRegisterStudent_Milestone_Four_Enhanced">WPF Desktop Application</a><br>
  <a href="https://github.com/WakkoHedgehog/wakkohedgehog.github.io/blob/main/Milestone%20Four%20Narrative.docx">Enhancement Narrative</a>
  </details>
</details>
