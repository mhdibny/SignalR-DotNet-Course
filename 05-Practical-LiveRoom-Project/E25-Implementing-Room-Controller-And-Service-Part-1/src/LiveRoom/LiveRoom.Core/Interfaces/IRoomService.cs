using LiveRoom.Core.DTOs.Room;

namespace LiveRoom.Core.Interfaces
{
    public interface IRoomService
    {
        Task<RoomOperationResultDto> CreateAsync(CreateRoomDto dto, string ownerId);

        Task<IReadOnlyList<RoomListItemDto>> GetMyRoomsAsync(string ownerId);

        Task<RoomDetailsDto?> GetDetailsAsync(Guid roomId, string ownerId);

        Task<RoomOperationResultDto> UpdateAsync(Guid roomId, UpdateRoomDto dto, string ownerId);

        Task<RoomOperationResultDto> DeleteAsync(Guid roomId, string ownerId);

        Task<RoomOperationResultDto> RegenerateJoinLinkAsync(Guid roomId, string ownerId);

        Task<RoomJoinInfoDto?> GetJoinInfoAsync(string token);

        Task<RoomJoinResultDto> JoinAsync(JoinRoomDto dto, string userId);

        Task<RoomJoinInfoDto?> GetMemberRoomAsync(Guid roomId, string userId);

        Task<bool> IsMemberAsync(Guid roomId, string userId);
    }
}
