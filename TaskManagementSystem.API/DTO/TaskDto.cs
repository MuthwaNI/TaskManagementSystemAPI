namespace TaskManagementSystem.API.DTO
{
    using System.ComponentModel.DataAnnotations;

    namespace TaskManagementSystem.API.DTOs
    {
        public class TaskDto
        {
            [Required]
            public string Title { get; set; } = string.Empty;

            public string? Description { get; set; }

            public string Status { get; set; } = "Pending";

            
        }
    }
}
