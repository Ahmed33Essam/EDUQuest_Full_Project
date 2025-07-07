using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Domain.Models
{
    public class QuizAnswer
    {
        public int Id { get; set; }

        public string SelectedAnswer { get; set; } = null!;

        //------------>Relationships
        [ForeignKey("QuestionId")]
        public QuizQuestion Question { get; set; } = null!;
        public int QuestionId { get; set; }

        [ForeignKey("StudentId")]
        public User Student { get; set; } = null!;
        public int StudentId { get; set; }
    }
}
