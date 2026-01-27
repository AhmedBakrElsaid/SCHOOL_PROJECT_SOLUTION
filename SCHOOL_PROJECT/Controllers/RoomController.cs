using Microsoft.AspNetCore.Mvc;
using SCHOOL_PROJECT.Models;
using SCHOOL_PROJECT.Repository;
using System.Collections.Generic;

namespace SCHOOL_PROJECT.Controllers
{
    public class RoomController : Controller
    {
        private readonly IRoomRepository _roomRepository;

        public RoomController(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        [HttpGet]
        public ActionResult Index()
        {
            List<Room> rooms = _roomRepository.GetAllRooms();
            return View(rooms);
        }

        [HttpGet]

        public ViewResult Create()
        {
            return View();
        }

        [HttpPost]

        public ActionResult Create(Room room)
        {
            if (room != null)
            {
                _roomRepository.Create(room);
            }
            List<Room> rooms = _roomRepository.GetAllRooms();
            return View("Index",rooms);
        }

        public ActionResult Delete(int id)
        {
            if (id > 0)
            {
                _roomRepository.Delete(id);
            }
            List<Room> rooms = _roomRepository.GetAllRooms();
            return View("Index", rooms);
            
        }
    }
}
