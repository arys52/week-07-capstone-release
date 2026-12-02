# Студенттер тізілімі

ASP.NET Core MVC, .NET 10, EF Core 10, SQLite және ASP.NET Core Identity.

## Жергілікті іске қосу

```powershell
dotnet restore
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:ConnectionStrings__Default = 'Data Source=App_Data/students.db'
dotnet run -- --migrate
dotnet dev-certs https
dotnet run -- --urls https://localhost:5107
```

Admin дайындау үшін `Admin__Email` және `Admin__Password` мәндерін осы сеансқа беріп, `dotnet run -- --provision-admin` орындаңыз. Student тіркелу формасынан жасалады. Құпиясөзге кемінде 12 таңба, бас және кіші әріп, сан және арнайы таңба қажет. Үлгі кестеге `DemoStudent__Email` және `DemoStudent__Password` беріп, тек Development режимінде `dotnet run -- --seed-demo` орындаңыз.

## Кесте және аватар

`InitialDirectory` Identity және Students кестелерін жасайды. `AddStudentAvatar` nullable ProfileImagePath бағанын қосады. Бір бетте бес жол, `Id` бойынша тұрақты рет және сақталатын іздеу шарты бар. Аватар сервер тексерген соң `App_Data/uploads` ішіне GUID атауымен PNG болып жазылады. Орнын `Storage__DataDirectory` арқылы ауыстыруға болады. Admin жазбаларды басқарады, Student тізім мен профильді қарайды.

## Release және Production

1. Дерекқор мен жүктелген файлдардың келісілген сақтық көшірмесін алыңыз.
2. `dotnet publish -c Release -o ./publish` арқылы жинаңыз.
3. Бос сервер бумасына жариялап, SQLite файлы мен медиа бумасына арналған жеке жолдарды беріңіз. Құпия мәндерді орта айнымалылары немесе сервердің құпия конфигурациясы береді.
4. Production дерекқорына `dotnet StudentDirectory.dll --migrate` пәрменін бір рет қолданыңыз. `ASPNETCORE_ENVIRONMENT=Production` ортасымен `dotnet StudentDirectory.dll` орындаңыз. HTTPS үшін Kestrel сертификатын немесе веб-сервер binding-ін конфигурациялаңыз.
5. IIS қолдансаңыз, сәйкес Hosting Bundle және ASP.NET Core Module орнатыңыз. Application Pool үшін No Managed Code таңдаңыз. HTTPS және дерекқор мен медиаға рұқсаттарды тексеріңіз.
6. Ақау болса алдыңғы жинаққа оралыңыз. Миграция кері үйлеспесе, көшірмеден дерекқор мен аватарларды бірге қалпына келтіріңіз.

Қате беті Production режимінде қысқа хабарлама көрсетеді. Техникалық дерек журналда қалады.
