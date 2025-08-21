using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RomboBackend.Data;
using RomboBackend.Dtos.Project;
using RomboBackend.Mappers;
using RomboBackend.Models;

namespace RomboBackend.Controllers
{
    [ApiController]
    [Route("/api/projects")]

    public class ProjectController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        public ProjectController(ApplicationDBContext context)
        {
            _context = context;
        }

        [HttpGet(Name = "GetProjects")]
        public IActionResult GetAll()
        {
            var projects = _context.Projects.ToList().Select(p => p.ToProjectDto());
            return Ok(projects);
        }

        [HttpGet(("{id}"), Name = "GetProject")]
        public IActionResult GetById([FromRoute] int id)
        {
            var project = _context.Projects.Find(id);

            if (project == null)
            {
                return NotFound();
            }
            return Ok(project.ToProjectDto());
        }

        [HttpPost(Name = "CreateProject")]
        public IActionResult Create([FromBody] CreateProjectRequestDto projectDto)
        {
            var project = projectDto.ToProjectFromCreateDto();
            _context.Projects.Add(project);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetById), new { id = project.Id }, project.ToProjectDto());
        }

        [HttpPut]
        [Route("{id}")]
        public IActionResult Update([FromRoute] int id, [FromBody] UpdateProjectRequestDto projectDto)
        {
            var project = _context.Projects.FirstOrDefault(p => p.Id == id);

            if (project == null)
            {
                return NotFound();
            }

            project.Name = projectDto.Name;
            project.Description = projectDto.Description;

            _context.SaveChanges();
            return Ok(project.ToProjectDto());

        }

        [HttpDelete]
        [Route("{id}")]

        public IActionResult Delete([FromRoute] int id)
        {
            var project = _context.Projects.FirstOrDefault(p => p.Id == id);

            if (project == null)
            {
                return NotFound();
            }

            _context.Projects.Remove(project);
            _context.SaveChanges();

            return NoContent();
        }

    }
}