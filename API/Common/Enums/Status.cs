using System.ComponentModel.DataAnnotations;

namespace API.Common.Enums
{
    public enum Status
    {
        Playing = 1,
        [Display(Name = "Not Started")]
        NotStarted = 2,
        Completed = 3,
        Dropped = 4
    }
}
