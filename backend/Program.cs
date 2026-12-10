var builder = WebApplication.CreateBuilder(args); // הבילדר מכין את האפליקציה לפני שמתחילה לרוץ

// Add services to the container.

builder.Services.AddControllers(); // עובד כמו ראוטינג באקספרס
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())    // אם בסביבת פיתוח חושף endpoint
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();  // מפנה בקשות HTTP --> HTTPS

app.UseAuthorization(); // מוסיף מנגנון הרשאות

app.MapControllers();   // מחבר את הקונטרולרים למערכת ה HTPP

app.Run();  // הפעלת השרת
