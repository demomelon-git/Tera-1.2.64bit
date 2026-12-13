# Terraria 1.2.4.1 — сборка под 64 бит (Windows x64, на FNA)

Почему не просто «поставить x64»: Terraria 1.2 написана на XNA 4.0, а XNA существует только в 32-битном виде.
Поэтому XNA заменён на FNA (открытая замена XNA, работает в 64 бит через SDL2).

## Что изменено в коде
- `Terraria.csproj` / `Terraria.sln`: платформа x64, ссылки на XNA и WinForms убраны, добавлена ссылка на FNA.
- `Terraria/keyBoardInput.cs`: ввод символов через `TextInputEXT` (FNA) вместо WinForms-фильтра сообщений.
- `Terraria/SDLHelper.cs` (новый): буфер обмена, развёртывание окна, окно ошибки через SDL2.
- `Terraria/Program.cs`: окно ошибки через SDL вместо `MessageBox`.
- `Terraria/Main.cs`: убраны `Control.FromHandle`/системное меню Win32, Esc в поле ввода ловится по состоянию клавиатуры.

## Что нужно положить самому
1. **FNA**: `git clone --recursive https://github.com/FNA-XNA/FNA` рядом с папкой `Client`
   (получится `FNA/FNA.csproj`), либо соберите `FNA.dll` и положите в `Client/lib/FNA.dll`.
2. **Нативные библиотеки FNA для x64** (SDL2.dll, FNA3D.dll, FAudio.dll, libtheorafile.dll) — раздел fnalibs
   на fna-xna.github.io. Положите в `Client/fnalibs/x64/`.
3. **Папка Content из вашей копии Terraria 1.2.4.1** → `Client/Content/`.
   Content от более новых версий (1.3/1.4) не подойдёт.

## Сборка
Visual Studio 2019/2022 (нужен .NET Framework 4.8 Developer Pack): открыть `Client/Terraria.sln`, конфигурация Release | x64.
Или из командной строки разработчика:

    msbuild Client\Terraria.csproj /p:Configuration=Release /p:Platform=x64

Результат: `Client/bin/Release/Terraria.exe` (+ SDL2.dll и др. + Content рядом).

## Важно
Сборка и запуск мной не проверялись: в моей среде нет компилятора C# и интернета. Правки точечные,
но при первой сборке возможны мелкие ошибки компиляции или отличия поведения FNA от XNA (звук XACT, полноэкранный режим).
Если что-то не соберётся — пришлите текст ошибки, поправим.
