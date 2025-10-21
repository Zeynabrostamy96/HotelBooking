using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Application.DTos
{
    public record BookRoomRequest( DateTime StartDate, DateTime EndDate);
}
