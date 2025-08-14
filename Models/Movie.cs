using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcMovie.Models;

public class Movie
{
    public int Id { get; set; }

    public string? Title { get; set; }

    [DataType(DataType.Date)]
    public DateTime ReleaseDate { get; set; }

    public string? Rating { get; set; }

    // Prevent EF warning about decimal precision (works for SQL Server; SQLite stores numeric)
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }
}
