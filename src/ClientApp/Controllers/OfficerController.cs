using ClientApp.Models;
using ClientApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientApp.Controllers;

public class OfficerController : RoleController
{
    private readonly ApiClient _api;

    public OfficerController(ApiClient api) => _api = api;

    protected override string RequiredRole => "Officer";

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var r = await _api.GetAsync<OfficerDashboardVm>("/gateway/officer/dashboard");
        if (r.Status == 401) return ExpiredSession();
        if (!r.Ok) TempData["Error"] = r.Error;
        return View(r.Data);
    }

    [HttpGet]
    public async Task<IActionResult> History(string? status)
    {
        var url = "/gateway/officer/history";
        if (status is "Approved" or "Rejected") url += "?status=" + status;

        var r = await _api.GetAsync<List<VerificationVm>>(url);
        if (r.Status == 401) return ExpiredSession();
        if (!r.Ok) TempData["Error"] = r.Error;
        ViewBag.Status = status;
        return View(r.Data ?? new List<VerificationVm>());
    }

    [HttpGet]
    public async Task<IActionResult> Compliance()
    {
        var r = await _api.GetAsync<ComplianceVm>("/gateway/officer/compliance");
        if (r.Status == 401) return ExpiredSession();
        if (!r.Ok) TempData["Error"] = r.Error;
        return View(r.Data);
    }

    [HttpGet]
    public async Task<IActionResult> Recommendations()
    {
        var r = await _api.GetAsync<List<RecommendationItemVm>>("/gateway/officer/recommendations/mine");
        if (r.Status == 401) return ExpiredSession();
        if (!r.Ok) TempData["Error"] = r.Error;
        return View(r.Data ?? new List<RecommendationItemVm>());
    }

    [HttpGet]
    public async Task<IActionResult> Pending()
    {
        var r = await _api.GetAsync<List<VerificationVm>>("/gateway/officer/verifications/pending");
        if (r.Status == 401) return ExpiredSession();
        if (!r.Ok) TempData["Error"] = r.Error;
        return View(r.Data ?? new List<VerificationVm>());
    }

    [HttpGet]
    public async Task<IActionResult> Decide(int id)
    {
        var r = await _api.GetAsync<VerificationVm>($"/gateway/officer/verifications/{id}");
        if (r.Status == 401) return ExpiredSession();
        if (!r.Ok || r.Data is null)
        {
            TempData["Error"] = r.Error ?? "Verification not found.";
            return RedirectToAction(nameof(Pending));
        }

        ViewBag.Verification = r.Data;
        return View(new DecisionVm { Id = id });
    }

    [HttpPost]
    public async Task<IActionResult> Decide(DecisionVm vm)
    {
        if (!ModelState.IsValid) return await Decide(vm.Id);

        var r = await _api.PutAsync<VerificationVm>(
            $"/gateway/officer/verifications/{vm.Id}/decision", new { status = vm.Status, remarks = vm.Remarks });
        if (r.Status == 401) return ExpiredSession();
        if (!r.Ok)
        {
            TempData["Error"] = r.Error;
            return RedirectToAction(nameof(Pending));
        }

        TempData["Success"] = $"Quotation {vm.Status.ToLower()}.";
        return RedirectToAction(nameof(Pending));
    }

    [HttpGet]
    public IActionResult Recommend(int? requestId, int? farmerId) =>
        View(new RecommendationVm { RequestId = requestId ?? 0, FarmerId = farmerId ?? 0 });

    [HttpPost]
    public async Task<IActionResult> Recommend(RecommendationVm vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var r = await _api.PostAsync<object>("/gateway/officer/recommendations",
            new { requestId = vm.RequestId, farmerId = vm.FarmerId, message = vm.Message });
        if (r.Status == 401) return ExpiredSession();
        if (!r.Ok)
        {
            ModelState.AddModelError("", r.Error ?? "Could not save the recommendation.");
            return View(vm);
        }

        TempData["Success"] = "Recommendation sent to the farmer.";
        return RedirectToAction(nameof(Recommendations));
    }
}
