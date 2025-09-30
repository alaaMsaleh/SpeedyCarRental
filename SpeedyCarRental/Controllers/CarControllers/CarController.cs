using Application.Core.Entities;
using Application.Core.IRepositories.Interfaces;
using Application.Repository.Specification.CarSpecification;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace SpeedyCarRental.Controllers.CarController
{

    public class CarController: BaseController
    {
        private readonly IGenericRepository<Car> _carRepository;
        public CarController(IGenericRepository<Car> carRepository)
        {
            _carRepository = carRepository;
        }
        //use ActionResult <Generic Type> can return status and data
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Car>>> GetAllCar()
        {
            var spec = new Carspec();
            var cars = await _carRepository.GetAllAsyncSprcification(spec);
            return Ok(cars);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Car>> GetById(int id)
        {
            var spec = new Carspec(id);
            var car = await _carRepository.GetByIdAsyncSpecification(spec);
            return Ok(car);
        }


        [HttpGet("sort")]

        public async Task<ActionResult<IEnumerable<Car>>> GellAllSortAndFilter([FromQuery] CarSpecificationParameter carSpecificationParameter)
        {
            var spec = new Carspec(carSpecificationParameter);

            var sortedCars = await _carRepository.GetAllItemSorted(spec);

            return Ok(sortedCars);




        }



    }
}
