namespace IELStudents.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CPF { get; set; }
        public string Address { get; set; }
        public DateTime DataConclusao { get; set; }
    }
}