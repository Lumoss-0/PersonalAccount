using System.ComponentModel.DataAnnotations;

namespace PersonalAccount.ViewModels;

public class AddGroupViewModel : ViewModel
{
    [Required(ErrorMessage = "Введите название группы")]
    [Display(Name = "Название группы")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Описание")]
    public string Description { get; set; } = string.Empty;

    [Url(ErrorMessage = "Введите корректную ссылку на изображение")]
    [Display(Name = "Ссылка на изображение")]
    public string? ImageUrl { get; set; }
}
