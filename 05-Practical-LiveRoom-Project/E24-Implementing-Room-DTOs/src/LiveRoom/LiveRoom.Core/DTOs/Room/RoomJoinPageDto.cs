#region Usings

using LiveRoom.Data.Entities;
using System.ComponentModel.DataAnnotations;

#endregion

namespace LiveRoom.Core.DTOs.Room
{
    public class RoomJoinPageDto
    {
        [Required]
        [StringLength(22, MinimumLength = 22)]
        [RegularExpression("^[A-Za-z0-9_-]{22}$")]
        public string Token { get; set; } = string.Empty;


        public string RoomName { get; set; } = string.Empty;


        public string? Description { get; set; }


        public RoomAccessType AccessType { get; set; }


        [DataType(DataType.Password)]
        public string? Password { get; set; }
    }
}
