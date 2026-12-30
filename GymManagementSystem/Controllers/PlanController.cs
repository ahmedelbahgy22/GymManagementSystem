using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Models;
using GymManagementSystem.MyGymDbContext;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers;

public class PlanController : Controller
{
    private readonly GymDbContext dbContext = new GymDbContext();
    public async Task<IActionResult> Index()
    {
        var plans = await dbContext.Plans.ToListAsync();
        #region FOR DEMO 
        //For Demo
        //var plans = new List<Plan>()
        //{
        //    new Plan(){
        //        Name="Basic Plan",
        //        DurationDays=30,
        //        Description="This is a basic plan for beginners.",
        //        Price=29.99m,
        //        IsActive=false
        //    },
        //    new Plan(){
        //        Name="Standard Plan",
        //        DurationDays=90,
        //        Description="This is a standard plan for regular users.",
        //        Price=79.99m,
        //        IsActive=true
        //    },
        //    new Plan(){
        //        Name="Premium Plan",
        //        DurationDays=180,
        //        Description="This is a premium plan for advanced users.",
        //        Price=149.99m,
        //        IsActive=true
        //    }
        //}; 
        #endregion
        return View(plans);
    }
    
}