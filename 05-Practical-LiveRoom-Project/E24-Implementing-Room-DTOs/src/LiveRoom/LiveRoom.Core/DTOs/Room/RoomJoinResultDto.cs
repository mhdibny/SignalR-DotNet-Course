namespace LiveRoom.Core.DTOs.Room
{
    public class RoomJoinResultDto
    {
        public bool Succeeded { get; private set; }

        public Guid? RoomId { get; private set; }

        public string? RoomName { get; private set; }

        public IReadOnlyList<string> Errors { get; private set; }


        private RoomJoinResultDto(bool succeeded, Guid? roomId, string? roomName,
            IReadOnlyList<string> errors)
        {
            Succeeded = succeeded;
            RoomId = roomId;
            RoomName = roomName;
            Errors = errors;
        }

        public static RoomJoinResultDto Success(
            Guid roomId,
            string roomName)
        {
            return new RoomJoinResultDto(true,
                roomId,
                roomName,
                Array.Empty<string>()
            );
        }

        public static RoomJoinResultDto Failure(string error)
        {
            return new RoomJoinResultDto(
                false,
                null,
                null,
                new[] { error });
        }
    }

}
