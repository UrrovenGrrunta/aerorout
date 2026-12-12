# AeroRoute — Test Log

**Candidate:** ____________________  
**Project:** AeroRoute

Actual results remain **PENDING** until tested on the final build.

| Subroutine name (Function/procedure) | Test case | Test data | Expected result | Actual result | Comments |
|---|---|---|---|---|---|
| ValidateIcao | Valid ICAO | EGPD | Accepted as EGPD | PENDING | Evidence pending |
| ValidateIcao | Lowercase ICAO | egph | Normalised to EGPH | PENDING | Evidence pending |
| ValidateIcao | Invalid length | ABC | Validation error displayed | PENDING | Evidence pending |
| ValidateIcao | Invalid characters | 12AB | Validation error displayed | PENDING | Evidence pending |
| ValidateGroundSpeed | Positive speed | 250 | Accepted as 250 KT | PENDING | Evidence pending |
| ValidateGroundSpeed | Zero speed | 0 | Validation error displayed | PENDING | Evidence pending |
| AirportLookup.GetAirport | Unknown airport | ZZZZ | Unknown ICAO error displayed | PENDING | Evidence pending |
| Program.Main | Valid route | EGPD → EGPH; 250 KT | Route, distance (NM), time (HH:MM) displayed | PENDING | Screenshot |
| RouteExporter.Export | Export choice Y | Valid route; Y | TXT created and location displayed | PENDING | Screenshot |
| Program.Main | Repeat after calculation | Valid route; Continue = Y | New route prompts displayed | PENDING | Screenshot |
| Main / do-while | Repeat route after success | EGPD → EGPH, 250 KT; Y; EGLL → EGPD, 300 KT | Second route without restarting | PENDING | Screenshot |
| Main / do-while | Exit after success | Valid route; Continue = N | Application exits | PENDING | Screenshot |
| Main / do-while | Retry after invalid ICAO | ABC; then EGPD | Error and another attempt offered | PENDING | Screenshot |

## Screenshot checklist — Russian instructions

**[СКРИНШОТ 1 — ВСТАВИТЬ СЮДА]** Успешный маршрут EGPD → EGPH, 250 KT; покажи ввод и результат.

**[СКРИНШОТ 2 — ВСТАВИТЬ СЮДА]** Введи ABC, покажи PAN PAN PAN / Invalid input и возможность повторить попытку.

**[СКРИНШОТ 3 — ВСТАВИТЬ СЮДА]** Введи четырёхбуквенный ICAO, которого нет в базе, и покажи ошибку.

**[СКРИНШОТ 4 — ВСТАВИТЬ СЮДА]** Введи скорость 0 и покажи ошибку валидации.

**[СКРИНШОТ 5 — ВСТАВИТЬ СЮДА]** Ответь Y на экспорт, покажи путь к TXT и отдельно содержимое route.txt.

**[СКРИНШОТ 6 — ВСТАВИТЬ СЮДА]** После успешного расчёта ответь Y на Continue? и покажи новый запрос ICAO.

**[СКРИНШОТ 7 — ВСТАВИТЬ СЮДА]** Ответь N на Continue? и покажи завершение.

**[СКРИНШОТ 8 — ВСТАВИТЬ СЮДА]** Если сдаёшь xUnit-тесты, запусти dotnet test и покажи реальные Passed/Failed.

Do not mark tests as passed without observed output.