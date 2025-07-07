using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Domain.Models
{
    public class QuizResult
    {
        public int Id { get; set; }

        public int Score { get; set; }
        public DateTime SubmitDate { get; set; } = DateTime.UtcNow;


        //------------>Relationships
        [ForeignKey("StudentId")]
        public User Student { get; set; } = null!;
        public int StudentId { get; set; }

        [ForeignKey("QuizId")]
        public Quiz Quiz { get; set; } = null!;
        public int QuizId { get; set; }
    }
}
