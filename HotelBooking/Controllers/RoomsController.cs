using HotelBooking.Application.Dtos;
using HotelBooking.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpPost]
        public IActionResult CreateRoom([FromBody] CreateRoomRequest request)
        {
            var roomId = _roomService.CreateRoom(request);
            return CreatedAtAction(nameof(GetRoom), new { roomId }, new { roomId });
        }

        [HttpGet]
        public IActionResult GetAllRooms()
        {
            return Ok(_roomService.GetAllRooms());
        }

        [HttpGet("{roomId}")]
        public IActionResult GetRoom(Guid roomId)
        {
            return Ok(_roomService.GetRoom(roomId));
        }

        [HttpPost("{roomId}/book")]
        public IActionResult BookRoom(Guid roomId, [FromBody] BookRoomRequest request)
        {
            var bookingId = _roomService.BookRoom(roomId, request.StartDate, request.EndDate);
            return Ok(new { bookingId });
        }

        [HttpGet("{roomId}/bookings")]
        public IActionResult GetRoomBookings(Guid roomId)
        {
            return Ok(_roomService.GetRoomBookings(roomId));
        }
    }
}
