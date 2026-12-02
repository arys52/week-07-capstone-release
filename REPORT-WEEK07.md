# 7-апта. Қорғау және Production

**Бақылау сұрақтары:** 1 — Ә, 2 — Ә, 3 — А, 4 — Ә, 5 — Ә, 6 — А, 7 — А, 8 — А, 9 — Ә, 10 — Ә.

# 7-апта. Production және қорғау

1. Debug ортасы әдетте жергілікті деректер мен әзірлеушіге арналған қате бетін пайдаланады. Production үшін сыртқы конфигурация, дерекқор, HTTPS, бос ортада жинақты іске қосу және қате туралы хабарламаны бөлек тексеру керек.
2. Әр іске қосылғанда миграцияны автоматты орындау бірнеше инстанс бір схеманы қатар өзгертуге әрекет еткенде кедергі тудыруы мүмкін. Қосымшаға артық DDL рұқсаты қажет болады. Бұл жобада миграция бөлек `--migrate` командасымен қолданылады.
3. Бірнеше сервер қолданылса, аватарды ортақ объектілік сақтау жүйесіне ауыстырар едім. Қазір файл жергілікті дискіге сақталады, сондықтан екі инстанс бір файлды өздігінен көре алмайды. Дерекқорда сақтау жүйесіндегі кілт қалуға тиіс.

## Кодтағы екі түзету

| Мәселе | Себеп | Кодтағы шешім |
|---|---|---|
| Іздеу нәтижесі азайғанда бет бос қалуы мүмкін | Сұралған бет соңғы жарамды беттен асып кетеді | Алдымен сүзілген сан есептеледі, бет аралыққа келтіріледі, кейін `Skip` іске қосылады. T06 және T13 кезінде тексеріледі |
| Қатар өңдеу кезінде соңғы сақтау алдыңғы өзгерісті өшіруі мүмкін | Пішіндер бір бастапқы жазба нұсқасын ұстап тұрады | `Version` concurrency token ретінде қолданылады. Қайшылықта HTTP 409 және журнал жазбасы қарастырылған. T18 кезінде тексеріледі |

Түзетулер ASP.NET Core TestServer арқылы расталды. T06 және T13 сүзгі мен бет шектерін, T18 ескірген өңдеудің HTTP 409 жауабын тексерді.

## Іске қосу және жариялау реті

1. Дамытуға .NET 10 SDK қажет. Серверде .NET 10 ASP.NET Core Runtime керек. SQLite дерекқорының жолын `ConnectionStrings__Default`, ал медиа бумасын қажет болса `Storage__DataDirectory` орталық айнымалысымен беріңіз.
2. Алғашқы іске қосу алдында `dotnet run -- --migrate` арқылы миграцияны қолданыңыз. Admin үшін `Admin__Email` және `Admin__Password` параметрлерін сеансқа беріп, `dotnet run -- --provision-admin` орындаңыз. Student рөлін тіркелу формасынан тексеріңіз. Development режимінде `--seed-demo` және `DemoStudent__Email` / `DemoStudent__Password` параметрлері үлгі деректерге қолданылады.
3. Дерекқор мен `uploads` бумасының келісілген сақтық көшірмесін жасаңыз. Қызмет тоқтаған уақытта дерекқорды әкімші көшіріп, миграцияны бір рет қолданады.
4. `dotnet publish -c Release -o ./publish` орындаңыз. Жинақты бөлек бумада `ASPNETCORE_ENVIRONMENT=Production` параметрімен `dotnet StudentDirectory.dll` арқылы іске қосыңыз. Негізгі сценарийлерді қайта тексеріңіз.
5. IIS қолданылса, сәйкес .NET Hosting Bundle және ASP.NET Core Module орнатылады. App Pool үшін `No Managed Code` көрсетіледі. Сайтқа HTTPS binding, ал қолданба процесіне дерекқор мен медиа бумасына қажетті рұқсат беріледі. [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/tutorials/publish-to-iis?view=aspnetcore-10.0)
6. Шығарылым сәтсіз болса, қызметті тоқтатып, алдыңғы жинаққа ауысыңыз. Миграция кері үйлесімсіз болса, сақтық көшірмеден дерекқор мен аватарларды бірге қалпына келтіріп, негізгі сценарийлерді қайта тексеріңіз.

## Қорғау сценарийі

| Уақыт | Слайд | Не айту және көрсету керек |
|---|---|---|
| 0:00–0:40 | 1. Студенттер тізілімі | Мақсат пен пайдаланушы рөлдерін атау. Тіркелгі жүйеге кіру үшін, Student жазбасы тізілім үшін қолданылатынын түсіндіру |
| 0:40–1:30 | 2. MVC және дерекқор | Razor форма, контроллер және EF Core арасындағы дерек ағынын көрсету. ViewModel мен дерекқор моделінің айырмасын айту |
| 1:30–2:30 | 3. Admin және Student | Student ретінде тізімді ашып, жою бетіне кіруді тексеру. Admin ретінде өңдеу батырмасын көрсету |
| 2:30–3:40 | 4. Іздеу және аватар | Мамандығы бойынша іздеп, екінші бетке өту. Қолдау көрсетілетін сурет пен қате файл үшін екі нәтижені көрсету |
| 3:40–4:45 | 5. Түзетулер және тесттер | Бет шегін есептеу мен қатар өңдеудегі Version тексерісін түсіндіру. Демода орындалған тесттерді ғана нәтижесі ретінде атау |
| 4:45–6:00 | 6. Release және қауіпсіздік | Миграция, орта айнымалылары, HTTPS, қате беті, сақтық көшірме және rollback ретін қысқаша түсіндіру |

[Қорғауға арналған алты слайд](https://chatgpt.com/space/page_f5398e9cb6088191ad53a2f878786c33).


## Функционалдық тесттердің нәтижесі

18/18 сценарий ASP.NET Core TestServer ортасында өтті. Бұл есепте HTTP жауаптары мен SQLite күйі тексерілді.

| Сценарий | Мәртебе | Нақты нәтиже |
|---|---|---|
| T01 | PASS | Registration succeeded and opened the protected student directory. |
| T02 | PASS | Returned to the login form with a visible error. |
| T03 | PASS | Authenticated read was allowed, while deleting returned HTTP 403. |
| T04 | PASS | Created profile and reloaded persisted edit from the database. |
| T05 | PASS | All three search fields returned matching records. |
| T06 | PASS | Filtered pages showed five and two unique results. |
| T07 | PASS | Both formats decoded, rendered and saved as randomized PNG files. |
| T08 | PASS | The form displayed the error. No student record was inserted. |
| T09 | PASS | Client received a generic HTTP 500 page. EF logged the missing table. |
| T10 | PASS | Production TestServer served HTML, signed in and wrote to a clean database. |
| T11 | PASS | Compare validation prevented the form from being saved. |
| T12 | PASS | POST deletion removed the profile and its Details returned HTTP 404. |
| T13 | PASS | Page 0 clamped to 1 and unmatched filters showed the empty state. |
| T14 | PASS | The form displayed the error. No student record was inserted. |
| T15 | PASS | The form displayed the error. No student record was inserted. |
| T16 | PASS | Email input showed a duplicate-address validation message. |
| T17 | PASS | Protected GET redirected before login and after POST logout. |
| T18 | PASS | HTTP 409 rejected the stale edit while preserving the stored update. |

TestServer HTML жауаптары evidence бумасында. Браузер скриншоттары бұл жинаққа кірмейді. T10 Production режимін таза SQLite базасымен тексерді. Publish DLL екі миграцияны таза базаға қолданды. IIS немесе сыртқы хостингке шығару орындалмады.