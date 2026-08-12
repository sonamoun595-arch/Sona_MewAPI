using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sona_NewAPI.Models
{
   public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }

        // Many-To-Many
        public ICollection<Student> Students { get; set; }
    }
}