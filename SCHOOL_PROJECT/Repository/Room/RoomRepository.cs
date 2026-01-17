using SCHOOL_PROJECT.Context;
using SCHOOL_PROJECT.Models;
using System.Collections.Generic;
using System.Linq;
namespace SCHOOL_PROJECT.Repository
{
    public class RoomRepository: IRoomRepository
    {
        private readonly MyDbContext _myDbContext;

        public RoomRepository (MyDbContext myDbContext)
        {
            _myDbContext = myDbContext;
        }

        public void Create (Room room)
        {
            _myDbContext.Rooms.Add(room);
            _myDbContext.SaveChanges();
        }

        public void Delete (int id)
        {
            Room room = (from Roomobj in _myDbContext.Rooms where Roomobj.RoomId == id select Roomobj)
                    .FirstOrDefault();
            _myDbContext.Rooms.Remove(room);
            _myDbContext.SaveChanges();

        }

        public List<Room> GetAllRooms()
        {
            List<Room> rooms = (from roomObj in _myDbContext.Rooms select roomObj).ToList();
            return rooms;
        }

    }
}
