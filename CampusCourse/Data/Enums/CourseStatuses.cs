using System.Runtime.Serialization;

namespace CampusCourse.Data.Enums
{
    public enum CourseStatuses
    {
        [EnumMember(Value = "Created")]
        Created,
        [EnumMember(Value = "OpenForAssigning")]
        OpenForAssigning,
        [EnumMember(Value = "CloseForAssigning")]
        CloseForAssigning,
        [EnumMember(Value = "Started")]
        Started,
        [EnumMember(Value = "Finished")]
        Finished
    }
}
