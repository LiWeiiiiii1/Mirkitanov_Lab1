using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mirkitanov_Lab1.Models
{
    public class Grade
    {
        public int Id { get; set; } // если есть автоинкремент
        public int StudentId { get; set; }
        public int DisciplineId { get; set; }
        public string GradeType { get; set; } // например "Экзамен", "Зачёт"
        public int Value { get; set; }
        public DateTime LessonDate { get; set; }
        public DateTime LastModified { get; set; }
        public int ModifiedByUserId { get; set; }
    }
}
