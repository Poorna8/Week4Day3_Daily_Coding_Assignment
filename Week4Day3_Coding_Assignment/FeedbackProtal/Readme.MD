# Customer Feedback Portal

##Overview
The **Customer Feedback Portal** is an ASP.NET Core MVC web application that allows users to submit feedback about products or services.  
This project demonstrates the use of **TagHelpers, HTML Helpers, and custom helpers** to create a dynamic, user-friendly feedback form.

---

## Features
- Submit customer feedback (Name, Email, Rating, Comments)
- Built-in **TagHelpers** for form creation and navigation
- **HTML Helpers** for form fields (TextBoxFor, DropDownListFor, TextAreaFor)
- Custom **HTML Helper** for styled input fields
- Feedback list with star ratings

---

## Project Structure
```
Feedback/
├── Controllers/
│   └── FeedbackController.cs
├── Models/
│   └── Feedback.cs
├── TagHelpers/
│   └── StarRatingTagHelper.cs
├── Helpers/
│   └── CustomHtmlHelpers.cs
├── Views/
│   ├── Feedback/
│   │   ├── Create.cshtml
│   │   ├── List.cshtml
│   └── Shared/
│       └── _Layout.cshtml
├── wwwroot/
│   └── css/
│       └── site.css
├── appsettings.json
├── Program.cs
└── CustomerFeedbackPortal.csproj
```

---

## Setup Instructions
1. Clone or download this repository.
2. Open the solution in **Visual Studio 2022/2019**.
3. Restore NuGet packages (`dotnet restore` if using CLI).
4. Run the project (`dotnet run` or F5 in VS).
5. Navigate to:  
   - `http://localhost:5000/Feedback/Create` → Submit feedback  
   - `http://localhost:5000/Feedback/List` → View submitted feedback

---

##Key Code Highlights

### TagHelpers Example (Form & Links)
```html
<form asp-action="Create" asp-controller="Feedback" method="post">
    <input asp-for="Name" class="form-control" />
    <input asp-for="Email" class="form-control" />
    <button type="submit">Submit</button>
</form>

<a asp-controller="Feedback" asp-action="List">View Feedback</a>
```

### HTML Helpers Example
```csharp
@Html.TextBoxFor(m => m.Name, new { @class = "form-control" })
@Html.DropDownListFor(m => m.Rating, new SelectList(Enumerable.Range(1, 5)))
```

### Custom HTML Helper Example
```csharp
@Html.StyledInput("Name", "Enter your name", "form-control")
```

---

## Assignment Outcomes
- Implemented **TagHelpers** and **HTML Helpers**
- Created **Custom HTML Helper** (Styled Input)
- Functional Customer Feedback Portal

