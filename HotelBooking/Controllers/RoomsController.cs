using HotelBooking.Application.DTos;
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
            var res = _roomService.CreateRoom(request);

            return Ok(res);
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

            var bookings = _roomService.GetRoomBookings(roomId);
            return Ok(bookings);

        }

        [HttpGet]
        public IActionResult GetAllRooms()
        {
            var rooms = _roomService.GetAllRooms();
            return Ok(rooms);
        }


    }
}
