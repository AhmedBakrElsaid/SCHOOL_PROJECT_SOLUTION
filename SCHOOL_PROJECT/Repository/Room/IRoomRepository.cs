using SCHOOL_PROJECT.Models;
using System.Collections.Generic;

namespace SCHOOL_PROJECT.Repository
{
    public interface IRoomRepository
    {
        public List<Room>GetAllRooms();

        public void Create(Room room);

        public void Delete(int id);
    }
}
