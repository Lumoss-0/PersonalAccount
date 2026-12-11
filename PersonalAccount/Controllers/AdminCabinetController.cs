using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalAccount.Services.Cabinet;
using PersonalAccount.Types;
using PersonalAccount.ViewModels;

namespace PersonalAccount.Controllers;

[Authorize(Roles = AccountRoleConstants.Admin)]
public class AdminCabinetController(IAdminCabinetService cabinetService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var accounts = (await cabinetService.GetAllStudentAccountsAsync())
            .ToDictionary(account => account.Id);
        var groups = (await cabinetService.GetAllGroupsAsync())
            .ToDictionary(group => group.Id);
        var studentProfiles = await cabinetService.GetAllStudentProfilesAsync();

        var students = new List<AdminCabinetStudentViewModel>();
        foreach (var studentProfile in studentProfiles)
        {
            if (!accounts.TryGetValue(studentProfile.AccountId, out var account))
                continue;

            students.Add(new AdminCabinetStudentViewModel
            {
                AccountId = studentProfile.AccountId,
                FullName = studentProfile.FullName,
                GroupName = studentProfile.GroupId == null
                    ? "Без группы"
                    : groups[studentProfile.GroupId.Value].Name,
                PhotoUrl = studentProfile.PhotoUrl?.ToString(),
                Email = account.Email,
                IsEmailConfirmed = await cabinetService.IsEmailConfirmedAsync(studentProfile.AccountId)
            });
        }

        return View(new AdminCabinetViewModel
        {
            Students = students
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmStudentEmail(int id)
    {
        await cabinetService.ConfirmStudentEmailAsync(id);
        return RedirectToAction("Index");
    }
}