📅 Calendar App

מערכת ניהול יומן אישית עם משתמשים ואירועים (Events).
הפרויקט בנוי ב־Angular (Frontend) ו־ASP.NET Core Web API (Backend).

🚀 טכנולוגיות
Frontend:
Angular (Standalone Components)
TypeScript
HttpClient
RxJS
Backend:
ASP.NET Core Web API
C#
In-Memory Data (List)
📌 פיצ'רים
👤 בחירת משתמש
📅 הצגת אירועים לפי משתמש
➕ הוספת אירוע חדש
✏️ עדכון אירוע
❌ מחיקת אירוע
✔️ סימון אירוע כהושלם
🎨 צביעת אירועים לפי סטטוס (עבר / הושלם)
🧠 איך זה עובד
המשתמש נבחר מהצד השמאלי

Angular שולח בקשה לשרת:

GET /api/events?userId=1
השרת מחזיר רשימת אירועים של אותו משתמש
המשתמש יכול להוסיף / לעדכן / למחוק אירועים
Angular מרענן את הרשימה מול השרת
📡 API Endpoints
Events
GET /api/events?userId=1 – קבלת אירועים לפי משתמש
POST /api/events – הוספת אירוע
PUT /api/events/{id} – עדכון אירוע
DELETE /api/events/{id} – מחיקת אירוע
🖥️ הרצה מקומית
Backend
dotnet run
Frontend
ng serve
📂 מבנה הפרויקט
src/
 ├── app/
 │   ├── components/
 │   │   ├── user-list/
 │   │   └── event-list/
 │   ├── services/
 │   │   └── api.service.ts
 │   └── app.component.ts
✨ הערות
הפרויקט משתמש ב־standalone components של Angular
הנתונים נשמרים כרגע בזיכרון (List) בצד השרת
מיועד ללמידה של CRUD + תקשורת בין Angular ל־API
