using HandyGo.web.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HandyGo.web.Models
{
    public class Request
    {
        public int Id { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        public int TechnicianId { get; set; }

        [Required]
        public string ServiceType { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public User Client { get; set; }
        public User Technician { get; set; }
    }

}
