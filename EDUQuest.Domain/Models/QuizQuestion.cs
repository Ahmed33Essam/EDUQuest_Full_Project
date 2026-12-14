using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDUQuest.Domain.Models
{
    public class QuizQuestion
    {
        public int Id { get; set; }

        [Required]
        public string QuestionText { get; set; } = null!;

        [Required]
        public string OptionA { get; set; } = null!;
        [Required]
        public string OptionB { get; set; } = null!;
        // C and D are optional: a true/false question only has A and B.
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }

        [Required]
        public string CorrectAnswer { get; set; } = null!;


        //------------>Relationships
        [ForeignKey("QuizId")]
        public Quiz Quiz { get; set; } = null!;
        public int QuizId { get; set; }


        //------------>Navigation Properties
        public ICollection<QuizAnswer> Answers { get; set; } = new List<QuizAnswer>();

    }
}
