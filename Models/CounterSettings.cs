using System.ComponentModel.DataAnnotations;


namespace CounterApp.Models
{
public class CounterSettings
{
[Range(1, 100, ErrorMessage = "Step must be between 1 and 100")]
public int Step { get; set; } = 1;


[Required]
[StringLength(40, MinimumLength = 1, ErrorMessage = "Label required (1-40 chars)")]
public string Label { get; set; } = "Counter";
}
}