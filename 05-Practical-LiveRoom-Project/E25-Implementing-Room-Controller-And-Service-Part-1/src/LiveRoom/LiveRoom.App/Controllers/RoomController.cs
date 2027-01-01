#region Usings

using System.Security.Claims;
using LiveRoom.Core.DTOs.Room;
using LiveRoom.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

#endregion

namespace LiveRoom.App.Controllers
{
    [Authorize]
    public class RoomController : Controller
    {
        #region Construntor & Dependencies

        private readonly IRoomService _roomService;

        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        #endregion

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var rooms = await _roomService.GetMyRoomsAsync(userId);
            return View(rooms);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View(new CreateRoomDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateRoomDto model)
        {
            Response.Headers["Cache-Control"] = "no-store";
            Response.Headers["Referrer-Policy"] = "no-referrer";

            if (ModelState.IsValid is false)
            {
                return View(model);
            }

            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var result = await _roomService.CreateAsync(model, userId);

            if (result.Succeeded is false)
            {
                AddErrorToModelState(result.Errors);
                return View(model);
            }

            if (result.RoomId is null || string.IsNullOrWhiteSpace(result.JoinToken))
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            var joinUrl = Url.RouteUrl("room-join",
                new { token = result.JoinToken },
                Request.Scheme);

            if (string.IsNullOrWhiteSpace(joinUrl))
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            var createdModel = new RoomCreatedDto()
            {
                RoomId = result.RoomId.Value,
                RoomName = result.RoomName ?? model.Name,
                JoinUrl = joinUrl
            };


            return View("Created", createdModel);
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var room = await _roomService.GetDetailsAsync(id, userId);
            if (room is null)
            {
                return NotFound();
            }

            return View(room);
        }

        private string? GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        private void AddErrorToModelState(IEnumerable<string> errors)
        {
            foreach (var error in errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }
        }
      
    }
}
