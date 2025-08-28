# Customer Feedback Portal

##Overview
The **Registration Portal** is an ASP.NET Core 8 MVC application that demonstrates **Data Annotation-based validation** for a user registration form.  
This project validates user input both on **server-side** and **client-side** and displays proper error messages.

---

## Features
- User Registration Form (Username, Email, Password, Confirm Password)
- Data Annotations for validation (`[Required]`, `[EmailAddress]`, `[StringLength]`, `[Compare]`)
- Custom validation for **matching passwords**
- Display of validation errors in Razor pages
- Client-side + server-side validation
- Default route opens **Registration/Register** page
---

## Project Structure
```
Registration_and_Validation_System/
├── Controllers/
│ └── RegistrationController.cs
├── Models/
│ └── UserRegistration.cs
├── Views/
│ ├── Registration/
│ │ ├── Register.cshtml
│ │ ├── Success.cshtml
│ └── Shared/
│ └── _Layout.cshtml
├── wwwroot/
│ └── lib/ (validation libraries)
├── appsettings.json
├── Program.cs
└── RegistrationPortal.csproj
```

---

## Setup Instructions
1. Create project:
   ```sh
   dotnet new mvc -n RegistrationPortal
   cd RegistrationPortal
2.Add model: Models/UserRegistration.cs
(contains validation attributes).

3.Add controller: Controllers/RegistrationController.cs
(handles GET + POST + Success view).

4.Add views:
        Views/Registration/Register.cshtml (form)

        Views/Registration/Success.cshtml (success page)

5.Update Program.cs route:
    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Registration}/{action=Register}/{id?}");

6.Run the project:
    dotnet run

7.Open browser →
    http://localhost:5000/Registration/Register (default)

    Fill the form → validation will trigger

    On success → Redirects to Success Page
---

##Key Code Highlights

Model Validation (UserRegistration.cs)
    
    [Required(ErrorMessage = "Username is   required")]
    [StringLength(50, MinimumLength = 3)]
    public string Username { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [StringLength(20, MinimumLength = 6)]
    public string Password { get; set; }

    [Required]
    [Compare("Password", ErrorMessage =     "Passwords do not match")]
    public string ConfirmPassword { get;    set; }
```


Controller Logic
    [HttpPost]
    public IActionResult Register(UserRegistration model)
{
    if (ModelState.IsValid)
        {
            TempData["Success"] = $"User {model.Username} registered successfully!";
            return RedirectToAction("Success");
        }
        return View(model);
    }
---

## Assignment Outcomes
-Implemented Data Annotation validation

-Created custom validation (password confirmation)

-Displayed validation errors in Razor

-Configured client-side + server-side validation

-Changed default route to Registration/Register
