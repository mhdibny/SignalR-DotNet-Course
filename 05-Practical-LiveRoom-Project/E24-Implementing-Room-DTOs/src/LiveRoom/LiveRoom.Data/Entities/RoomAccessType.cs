using System.ComponentModel.DataAnnotations;

namespace LiveRoom.Data.Entities
{
    public enum RoomAccessType
    {
        [Display(Name = "عمومی با لینک")]
        Public = 1,

        [Display(Name = "خصوصی با رمز عبور")]
        PasswordProtected = 2
    }
}
