namespace CampusCourse.Data.DTOs
{
    public class TeacherInfoDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public bool IsMain { get; set; }
    }
}
