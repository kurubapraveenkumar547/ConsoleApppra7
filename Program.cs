using FeedbackManagement.Models;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Security.Policy;
using static System.Net.Mime.MediaTypeNames;

namespace FeedbackManagement.Models
{
    public class Feedback
    {
        public int FeedbackId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Subject is required")]
        public string Subject { get; set; } = "";

        [Required(ErrorMessage = "Feedback is required")]
        [StringLength(500, MinimumLength = 10,
            ErrorMessage = "Feedback must be between 10 and 500 characters")]
        public string Message { get; set; } = "";

        public DateTime Date { get; set; }
    }
}
using Microsoft.AspNetCore.Mvc;
using FeedbackManagement.Models;

namespace FeedbackManagement.Controllers
{
    public class FeedbackController : Controller
    {
        // Display feedback form
        public IActionResult Index()
        {
            return View(new Feedback());
        }

        // Submit feedback
        [HttpPost]
        public IActionResult Index(Feedback feedback)
        {
            if (ModelState.IsValid)
            {
                feedback.Date = DateTime.Now;

                TempData["Name"] = feedback.Name;
                TempData["Email"] = feedback.Email;
                TempData["Subject"] = feedback.Subject;
                TempData["Message"] = feedback.Message;

                return RedirectToAction("Success");
            }

            return View(feedback);
        }

        // Success page
        public IActionResult Success()
        {
            return View();
        }
    }
}@{
    ViewData["Title"] = "Success";
}

< div class= "success-box" >

    < h2 > Feedback Submitted Successfully!</h2>

    <p>Thank you for your valuable feedback.</p>

    <hr />

    <p><strong>Name:</ strong > @TempData["Name"] </ p >

    < p >< strong > Email:</ strong > @TempData["Email"] </ p >

    < p >< strong > Subject:</ strong > @TempData["Subject"] </ p >

    < p >< strong > Feedback:</ strong > @TempData["Message"] </ p >

    < br />

    < a href = "/Feedback/Index" class= "btn-submit" >
        Submit Another Feedback
    </a>

</div><!DOCTYPE html>
<html>
<head>
    <meta charset = "utf-8" />

    < title > Feedback Management System</title>

    <style>

        body {
            font-family: Arial, sans-serif;
background - color: #f0f2f5;
            margin: 0;
        }

        header {
            background-color: #007bff;
            color: white;
padding: 20px;
text - align: center;
        }

        nav {
            background-color: #333;
            padding: 15px;
text - align: center;
        }

        nav a
{
    color: white;
    text-decoration: none;
    margin: 15px;
}

        .container {
            width: 500px;
margin: 30px auto;
background: white;
padding: 25px;
border - radius: 10px;
box - shadow: 0 0 10px gray;
        }

        input, textarea {
            width: 100 %;
padding: 10px;
margin - top: 8px;
margin - bottom: 8px;
box - sizing: border - box;
        }

        .form - group {
    margin - bottom: 15px;
}

        .text - danger {
color: red;
}

        .btn - submit {
    background - color: #007bff;
            color: white;
padding: 12px 20px;
border: none;
    border - radius: 5px;
    text - decoration: none;
cursor: pointer;
}

        .btn - submit:hover {
            background-color: green;
        }

        footer {
            background-color: #333;
            color: white;
text - align: center;
padding: 15px;
margin - top: 30px;
        }

        .success - box {
    text - align: center;
}

    </ style >
</ head >

< body >

    < header >
        < h1 > Feedback Management System</h1>
    </header>

    <nav>
        <a href = "/" > Home </ a >
        < a href= "/Feedback/Index" > Feedback </ a >
    </ nav >

    < div class= "container" >
        @RenderBody()
    </ div >

    < footer >
        < p > ASP.NET Core MVC Feedback Management</p>
    </footer>

    @RenderSection("Scripts", required: false)

</ body >
</ html >
var builder = WebApplication.CreateBuilder(args);

// Add MVC services
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure application
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Configure default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Feedback}/{action=Index}/{id?}");

app.Run();