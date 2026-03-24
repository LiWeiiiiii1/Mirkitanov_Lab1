using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mirkitanov_Lab1.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public int UserId { get; set; } // ссылка на Users.Id
    }
}
