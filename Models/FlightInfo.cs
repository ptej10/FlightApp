using System;
using System.ComponentModel.DataAnnotations;

namespace FlightApp.Models
{
    public class FlightInfo
    {
        // Primary key
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a flight number.")]
        [Display(Name = "Flight Number")]
        public string FlightNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the origin city.")]
        [Display(Name = "From")]
        public string From { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the destination city.")]
        [Display(Name = "To")]
        public string To { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a date.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date")]
        public DateTime DepartureDate { get; set; }

        [Required(ErrorMessage = "Please enter a price.")]
        [Range(1, 100000, ErrorMessage = "Price must be positive.")]
        [DataType(DataType.Currency)]
        [Display(Name = "Price")]
        public decimal Price { get; set; }
    }
}