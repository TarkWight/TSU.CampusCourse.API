using System.Runtime.Serialization;

namespace CampusCourse.Data.Enums
{
    public enum StudentMarks
    {
        [EnumMember(Value = "NotDefined")]
        NotDefined,
        [EnumMember(Value = "Passed")]
        Passed,
        [EnumMember(Value = "Failed")]
        Failed
    }
}
