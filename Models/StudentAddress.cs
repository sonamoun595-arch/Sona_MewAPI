using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sona_NewAPI.Models
{
   public class StudentAddress
    {
        public int Id { get; set; }
        public string City { get; set; }
        
        public int StudentId { get; set; }
        public Student Student { get; set; }
    }
}