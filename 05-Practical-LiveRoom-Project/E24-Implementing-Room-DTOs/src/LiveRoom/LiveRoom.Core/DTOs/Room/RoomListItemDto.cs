using LiveRoom.Data.Entities;

namespace LiveRoom.Core.DTOs.Room
{
    public class RoomListItemDto
    {
        public Guid RoomId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public RoomAccessType AccessType { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public int MemberCount { get; set; }
    }
}
