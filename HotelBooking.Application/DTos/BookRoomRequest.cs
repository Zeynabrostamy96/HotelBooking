using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Application.DTos
{
    public record CreateRoomRequest(string Name, int Capacity);
}
