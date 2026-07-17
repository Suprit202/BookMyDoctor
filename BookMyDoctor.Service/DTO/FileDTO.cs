using System;
using System.Collections.Generic;
using System.Text;

namespace BookMyDoctor.Service.DTO
{
    public class FileDTO
    {
        public int Id { get; set; }

        public int? UserId { get; set; }

        public int EntityType { get; set; }

        public int EntityId { get; set; }

        public int FileType { get; set; }

        public string FileName { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public int CreatedBy { get; set; }

        public int UpdatedBy { get; set; }
    }
}
