using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sona_NewAPI.Models
{
    // ១. តារាង Department និងការភ្ជាប់ One-to-Many ទៅកាន់ Student
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // One-To-Many
        public ICollection<Student> Students { get; set; }
    }

    // ២. តារាង Student ជាតារាងគោល
    
    

    // ៤. តារាង Course (Many-to-Many ជាមួយ Department)
    
}
