using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ClientAbcPharmacy.Application.DTOs;
using ClientAbcPharmacy.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClientAbcPharmacy.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicinesController : ControllerBase
    {
        private readonly IMedicineService _medicineService;

        public MedicinesController(IMedicineService medicineService)
        {
            _medicineService = medicineService;
        }

        /// <summary>
        /// Retrieves all medicines, optionally filtered by a search query.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<MedicineDto>))]
        public async Task<IActionResult> GetMedicines([FromQuery] string? search)
        {
            var result = await _medicineService.GetMedicinesAsync(search);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves details of a specific medicine by its unique identifier.
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(MedicineDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMedicineById(Guid id)
        {
            var medicine = await _medicineService.GetMedicineByIdAsync(id);
            if (medicine == null)
            {
                return NotFound(new { message = $"Medicine with ID '{id}' was not found." });
            }
            return Ok(medicine);
        }

        /// <summary>
        /// Adds a new medicine to the inventory.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(MedicineDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddMedicine([FromBody] CreateMedicineDto createMedicineDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var created = await _medicineService.AddMedicineAsync(createMedicineDto);
            return CreatedAtAction(nameof(GetMedicineById), new { id = created.Id }, created);
        }
    }
}
