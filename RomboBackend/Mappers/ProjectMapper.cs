using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Humanizer;
using RomboBackend.Dtos.Project;
using RomboBackend.Models;

namespace RomboBackend.Mappers
{
    public static class ProjectMapper
    {
        public static ProjectDto ToProjectDto(this Project project)
        {
            return new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
            };
        }

        public static Project ToProjectFromCreateDto(this CreateProjectRequestDto projectDto)
        {
            return new Project
            {
                Name = projectDto.Name,
            };
        }
    }
}
