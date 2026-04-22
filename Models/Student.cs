// Models/Student.cs
// A "Model" defines the shape/structure of your data.
// Think of it like a blueprint or a form with specific fields.

namespace StudentApp.Models  // Namespace = like a folder/address for this file
{
    // "public" means other files (like the Controller) can use this class
    public class Student
    {
        // Each property below is a field that every student object will have.
        // "{ get; set; }" means the property can be read AND written.

        public int Id { get; set; }        // Unique number: 1, 2, 3...
        public string Name { get; set; }   // Full name: "Saiteja"
        public string Course { get; set; } // Course name: "Azure DevOps"
        public int Year { get; set; }      // Study year: 1, 2, 3 or 4
    }
}
