using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels;

public class StudentCreateVm
{
    [Required, StringLength(80)]
    public string Name { get; set; } = "";

    [Required, StringLength(20)]
    public string Section { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, StringLength(100)]
    public string Course { get; set; } = "";

}
