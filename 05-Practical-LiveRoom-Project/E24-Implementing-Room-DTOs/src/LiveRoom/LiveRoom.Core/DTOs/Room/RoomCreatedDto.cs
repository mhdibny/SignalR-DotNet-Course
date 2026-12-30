namespace LiveRoom.Core.DTOs.Room
{
    public class RoomCreatedDto
    {
        public Guid RoomId { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public string JoinUrl { get; set; } = string.Empty;
    }
}
