using Core.Interfaces.Repositories;
using Microsoft.AspNetCore.Mvc;
namespace Presentation.Controllers;

public class JobRunLogController(IJobRunLogRepository runs) : Controller
{
    public async Task<IActionResult> Index() =>
        View((await runs.GetAllAsync()).OrderByDescending(r => r.StartDate));
}
