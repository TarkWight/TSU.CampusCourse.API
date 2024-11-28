using System.Runtime.Serialization;

namespace CampusCourse.Data.Enums
{
    public enum StudentStatuses
    {
        [EnumMember(Value = "InQueue")]
        InQueue,

        [EnumMember(Value = "Accepted")]
        Accepted,

        [EnumMember(Value = "Declined")]
        Declined
    }
}