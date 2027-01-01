using LiveRoom.Data.Entities;

namespace LiveRoom.Core.DTOs.Room
{
    public class RoomJoinInfoDto
    {
        public Guid RoomId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public RoomAccessType AccessType { get; set; }
    }
}
