using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Lab2.Models
{
    public class StudentModel
    {
        // int
        [DisplayName("Номер зачётной книжки")]
        public int StudentId { get; set; }

        // string
        [DisplayName("Фамилия")]
        public string LastName { get; set; }

        // string
        [DisplayName("Имя")]
        public string FirstName { get; set; }

        // string
        [DisplayName("Группа")]
        public string GroupName { get; set; }

        // DateTime
        [DisplayName("Дата поступления")]
        public DateTime EnrollmentDate { get; set; }

        // string + DataType.MultilineText (вариант 3)
        [DisplayName("Примечание")]
        [DataType(DataType.MultilineText)]
        public string Note { get; set; }
    }
}
