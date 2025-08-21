using System;
using System.ComponentModel.DataAnnotations;

namespace Inmobiliaria.Models
{
    public class Propietario
    {
        [Key]
        [Display(Name = "Codigo")]
        public int id { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Apellido { get; set; }
        [Required]
        public int DNI { get; set; }
        [Required]
        public string Telefono { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required]
        public bool Estado { get; set; }
    }
}