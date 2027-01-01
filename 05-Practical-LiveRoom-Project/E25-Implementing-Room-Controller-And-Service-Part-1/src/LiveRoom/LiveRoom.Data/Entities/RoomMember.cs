namespace LiveRoom.Data.Entities
{
    public class RoomMember
    {
        public Guid RoomId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime JoinedAtUtc { get; set; }
        public Room Room { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;
    }
}
