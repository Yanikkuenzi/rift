@echo off
setlocal EnableDelayedExpansion

:: === CONFIGURATION ===
set "MATERIALS_DIR=Materials"
set "OUTPUT_DIR=%MATERIALS_DIR%\Cache"
set "TEMP_DIR=Temp"
set "TEMP_FORMAT=R8G8B8A8_UNORM"
set "OUTPUT_FORMAT=BC7_UNORM"
set "WIDTH=1024"
set "HEIGHT=1024"
set "MIPS=1"
set "index=0"
set "INPUT_FILE=albedo"
set "OUTPUT_DDS=%OUTPUT_DIR%\%INPUT_FILE%_%WIDTH%x%HEIGHT%_%MIPS%_%OUTPUT_FORMAT%.dds"
::set "OUTPUT_DDS=Another.dds"


:: === PREPARE TEMP OUTPUT ===
echo Cleaning and recreating temp directory...
if exist "%TEMP_DIR%" rmdir /s /q "%TEMP_DIR%"
mkdir "%TEMP_DIR%"

if not exist "%OUTPUT_DIR%" mkdir "%OUTPUT_DIR%"

if exist "%OUTPUT_DDS%" (
    del "%OUTPUT_DDS%"
    echo Deleted: %OUTPUT_DDS%
)


:: === SCAN FOR ALBEDO FILES ===
echo Looking for 'albedo.png' in subdirectories of %MATERIALS_DIR%...
echo.

for /D %%D in ("%MATERIALS_DIR%\*") do (
    if exist "%%D\%INPUT_FILE%.png" (
        set "folderName=%%~nxD"
        echo Found: %%D\%INPUT_FILE%.png

        echo Running texconv...
        texconv -nologo -f %TEMP_FORMAT% -w %WIDTH% -h %HEIGHT% -y -ft DDS -o "%TEMP_DIR%" "%%D\%INPUT_FILE%.png"

        :: Wait for the file to appear
        set "srcFile=%TEMP_DIR%\%INPUT_FILE%.DDS"
        :waitloop
        if not exist "!srcFile!" (
            timeout /t 1 >nul
            goto waitloop
        )

        echo Renaming to: !folderName!.dds
        move /Y "!srcFile!" "%TEMP_DIR%\!folderName!.dds" >nul
    )
)

echo.
echo Assembling DDS Texture Array from processed files...

:: Specify output file name
:: Combine all DDS files in TEMP_DIR into a 2D texture array
texassemble array -nologo -stripmips -f %TEMP_FORMAT% -o "%OUTPUT_DDS%" -y "%TEMP_DIR%\*.dds"


:waitloop2
    if not exist "%OUTPUT_DDS%" (
        timeout /t 1 >nul
        goto waitloop2
    )

texconv %OUTPUT_DDS% -m %MIPS% -f %OUTPUT_FORMAT% -y -o %OUTPUT_DIR%


if exist "%OUTPUT_DDS%" (
    echo Texture array created successfully: %OUTPUT_DDS%
) else (
    echo Failed to create texture array!
)

echo Cleaning temp directory...
if exist "%TEMP_DIR%" rmdir /s /q "%TEMP_DIR%"

echo.
pause
