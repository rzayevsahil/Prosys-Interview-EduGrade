using EduGrade.Application.DTOs.Common;

namespace EduGrade.Application.DTOs.Student
{
    public class StudentQueryParameters : QueryParameters
    {
        public short? Grade { get; set; }
        public int? Number { get; set; }
        public string? SearchText { get; set; }
    }
}