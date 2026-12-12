# AeroRoute — User Guide

C# console flight distance and time estimator | Student submission

## 1. About AeroRoute
AeroRoute calculates approximate direct great-circle distance and estimated flight time between airports using four-letter ICAO codes and ground speed in knots (KT). It is for education and flight simulation, not real-world navigation.

**[СКРИНШОТ 1 — ВСТАВИТЬ СЮДА]** Покажи приветствие AeroRoute, рамку и примеры ICAO.

## 2. Requirements and starting the application
Use a computer with the .NET 10 SDK. Open a terminal in the AeroRoute project directory and run:

~~~bash
dotnet run
~~~

The application loads the supplied airport CSV dataset once at startup. If it cannot read the dataset, an error is displayed. The final version should stop rather than continue with an empty dictionary.

## 3. Enter a route
Enter departure ICAO, arrival ICAO and positive ground speed in KT. Example: **EGPD** (Aberdeen), **EGPH** (Edinburgh), **250** KT. ICAO codes have four letters, unlike three-letter IATA codes.

**[СКРИНШОТ 2 — ВСТАВИТЬ СЮДА]** Введи EGPD, EGPH и 250; покажи все три значения.

## 4. Read the result
AeroRoute displays DEP DCT ARR, departure and arrival names, distance in NM and estimated time in HH:MM. This assumes direct travel at constant ground speed; wind, climb/descent and routing restrictions are not modelled.

**[СКРИНШОТ 3 — ВСТАВИТЬ СЮДА]** Покажи Route, Departure, Arrival, Distance и Estimated flight time.

## 5. Export the flight plan
At **Export flight plan to TXT? (Y/N):**, enter Y to export or N to skip. The program saves **Exports/route.txt** relative to the terminal's working directory. Later exports overwrite the file.

**[СКРИНШОТ 4 — ВСТАВИТЬ СЮДА]** Введи Y и покажи строку Route exported to: с путём.

**[СКРИНШОТ 5 — ВСТАВИТЬ СЮДА]** Открой Exports/route.txt и покажи содержимое: маршрут, аэропорты, расстояние, скорость и время.

## 6. Calculate another route or exit
After calculation or a handled error, the program asks **Continue? (Y/N)**. Enter Y to start another route without restarting, or N to exit. The CSV is not reloaded. Any response except N/n repeats the loop by design.

**[СКРИНШОТ 6 — ВСТАВИТЬ СЮДА]** После первого маршрута ответь Y и покажи следующий запрос Enter departure ICAO.

**[СКРИНШОТ 7 — ВСТАВИТЬ СЮДА]** Ответь N и покажи завершение программы.

## 7. Errors and troubleshooting
Invalid ICAO codes, unknown airports and invalid speeds produce error messages. Correct the values and try again. If the CSV is missing or inaccessible, check the data file in the application output directory.

**[СКРИНШОТ 8 — ВСТАВИТЬ СЮДА]** Введи ABC как ICAO, покажи сообщение об ошибке и возможность повторить попытку.

**Before submission:** replace all placeholders with actual screenshots; remove Russian instructions if the assessor requires English-only documentation.