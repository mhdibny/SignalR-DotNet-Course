namespace LiveRoom.Core.DTOs.Room
{
    public class RoomOperationResultDto
    {
        public bool Succeeded { get; private set; }

        public Guid? RoomId { get; private set; }

        public string? RoomName { get; private set; }

        public string? JoinToken { get; private set; }

        public IReadOnlyList<string> Errors { get; private set; }


        private RoomOperationResultDto(bool succeeded, Guid? roomId, string? roomName, 
            string? joinToken,
            IReadOnlyList<string> errors)
        {
            Succeeded = succeeded;
            RoomId = roomId;
            RoomName = roomName;
            JoinToken = joinToken;
            Errors = errors;
        }


        public static RoomOperationResultDto Success(Guid roomId, string? roomName = null, 
            string? joinToken = null)
        {
            return new RoomOperationResultDto(
                true,
                roomId,
                roomName,
                joinToken,
                Array.Empty<string>());
        }


        public static RoomOperationResultDto Failure(IEnumerable<string> errors)
        {
            var errorList = errors
                .Where(error => !string.IsNullOrWhiteSpace(error))
                .ToArray();

            return new RoomOperationResultDto(
                false,
                null,
                null,
                null,
                errorList);
        }
    }
}
