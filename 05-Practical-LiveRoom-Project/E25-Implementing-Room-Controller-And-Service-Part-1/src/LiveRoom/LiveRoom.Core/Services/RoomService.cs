#region Usings

using System.Security.Cryptography;
using System.Text;
using LiveRoom.Core.DTOs.Room;
using LiveRoom.Core.Interfaces;
using LiveRoom.Data.Context;
using LiveRoom.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

#endregion

namespace LiveRoom.Core.Services
{
    public class RoomService : IRoomService
    {
        #region Constructor & Dependencies
        private const int MinimumRoomPasswordLength = 8;
        private readonly ApplicationDbContext _dbContext;
        private readonly IPasswordHasher<Room> _passwordHasher;

        public RoomService(ApplicationDbContext dbContext, IPasswordHasher<Room> passwordHasher)
        {
            _dbContext = dbContext;
            _passwordHasher = passwordHasher;
        }

        #endregion

        public async Task<RoomOperationResultDto> CreateAsync(CreateRoomDto dto, string ownerId)
        {
            if (Enum.IsDefined(typeof(RoomAccessType), dto.AccessType) is false)
            {
                return RoomOperationResultDto.Failure(new[] { "نوع دسترسی اتاق معتبر نیست." });
            }

            var ownerExist = await _dbContext.Users.AnyAsync(user => user.Id == ownerId);
            if (ownerExist is false)
            {
                return RoomOperationResultDto.Failure(new[] { "کاربر مالک اتاق پیدا نشد" });
            }

            if (dto.AccessType == RoomAccessType.PasswordProtected)
            {
                if (string.IsNullOrWhiteSpace(dto.Password) ||
                    dto.Password.Length < MinimumRoomPasswordLength ||
                    dto.Password != dto.ConfirmPassword)
                {
                    return RoomOperationResultDto.Failure(new[] { "اطلاعات رمز اتاق معتبر نیست." });
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(dto.Password) is false ||
                    string.IsNullOrWhiteSpace(dto.ConfirmPassword) is false)
                {
                    return RoomOperationResultDto.Failure(new[] { "برای اتاق عمومی، به رمز عبور نیاز نیست" });
                }
            }

            var now = DateTime.UtcNow;
            var joinToken = GenerateJoinToken();
            var room = new Room()
            {
                Id = Guid.NewGuid(),
                Name = dto.Name.Trim(),
                OwnerId = ownerId,
                AccessType = dto.AccessType,
                CreatedAtUtc = now,
                JoinTokenHash = HashJoinToken(joinToken),
                Description = NormalizeDescription(dto.Description)
            };

            if (dto.AccessType == RoomAccessType.PasswordProtected)
            {
                room.PasswordHash = _passwordHasher.HashPassword(room, dto.Password!);
            }

            var ownerMembership = new RoomMember()
            {
                RoomId = room.Id,
                UserId = ownerId,
                JoinedAtUtc = now
            };

            _dbContext.Rooms.Add(room);
            _dbContext.RoomsMember.Add(ownerMembership);

            await _dbContext.SaveChangesAsync();

            return RoomOperationResultDto.Success(room.Id, room.Name, joinToken);
        }

        public async Task<IReadOnlyList<RoomListItemDto>> GetMyRoomsAsync(string ownerId)
        {
            var rooms = await _dbContext.Rooms
                .AsNoTracking()
                .Where(room => room.OwnerId == ownerId)
                .OrderByDescending(room => room.CreatedAtUtc)
                .Select(room => new RoomListItemDto()
                {
                    RoomId = room.Id,
                    Name = room.Name,
                    CreatedAtUtc = room.CreatedAtUtc,
                    AccessType = room.AccessType,
                    Description = room.Description,
                    MemberCount = room.Members.Count()
                }).ToListAsync();

            return rooms;
        }

        public async Task<RoomDetailsDto?> GetDetailsAsync(Guid roomId, string ownerId)
        {
            var room = await _dbContext.Rooms
                .AsNoTracking()
                .Where(room => room.Id == roomId && room.OwnerId == ownerId)
                .Select(room => new RoomDetailsDto()
                {
                    RoomId = room.Id,
                    Name = room.Name,
                    AccessType = room.AccessType,
                    CreatedAtUtc = room.CreatedAtUtc,
                    Description = room.Description,
                    UpdatedAtUtc = room.UpdatedAtUtc,
                    MemberCount = room.Members.Count()
                }).FirstOrDefaultAsync();

            return room;
        }

        public async Task<RoomOperationResultDto> UpdateAsync(Guid roomId, UpdateRoomDto dto, string ownerId)
        {
            throw new NotImplementedException();
        }

        public async Task<RoomOperationResultDto> DeleteAsync(Guid roomId, string ownerId)
        {
            throw new NotImplementedException();
        }

        public async Task<RoomOperationResultDto> RegenerateJoinLinkAsync(Guid roomId, string ownerId)
        {
            throw new NotImplementedException();
        }

        public async Task<RoomJoinInfoDto?> GetJoinInfoAsync(string token)
        {
            throw new NotImplementedException();
        }

        public async Task<RoomJoinResultDto> JoinAsync(JoinRoomDto dto, string userId)
        {
            throw new NotImplementedException();
        }

        public async Task<RoomJoinInfoDto?> GetMemberRoomAsync(Guid roomId, string userId)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> IsMemberAsync(Guid roomId, string userId)
        {
            throw new NotImplementedException();
        }


        private static string GenerateJoinToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(16);

            return WebEncoders.Base64UrlEncode(randomBytes);
        }

        private static string HashJoinToken(string token)
        {
            var tokenBytes = Encoding.UTF8.GetBytes(token);
            var hashByte = SHA256.HashData(tokenBytes);
            return Convert.ToHexString(hashByte);
        }

        private static string? NormalizeDescription(string? description)
        {
            if (string.IsNullOrEmpty(description) is true)
            {
                return null;
            }

            return description.Trim();
        }
    }
}
