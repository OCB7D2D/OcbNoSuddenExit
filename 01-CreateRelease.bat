@echo off

SET NAME=OcbNoSuddenExit

if not exist build\ (
  mkdir build
  if errorlevel 1 exit /B 1
)

if exist build\%NAME%\ (
  echo remove existing directory
  rmdir build\%NAME% /S /Q
  if errorlevel 1 exit /B 1
)

mkdir build\%NAME%
if errorlevel 1 exit /B %ERRORLEVEL%

SET VERSION=snapshot

if not "%1"=="" (
  SET VERSION=%1
)

echo create %VERSION%

xcopy *.xml build\%NAME%\
if errorlevel 1 exit /B %ERRORLEVEL%
if not exist build\%NAME%\ModInfo.xml (echo Missing ModInfo.xml & exit /B 1)
xcopy *.md build\%NAME%\
if errorlevel 1 exit /B %ERRORLEVEL%
if not exist build\%NAME%\README.md (echo Missing README.md & exit /B 1)
xcopy *.dll build\%NAME%\
if errorlevel 1 exit /B %ERRORLEVEL%
if not exist build\%NAME%\NoSuddenExit.dll (echo Missing NoSuddenExit.dll & exit /B 1)
xcopy Screens build\%NAME%\Screens\ /S /I
if errorlevel 1 exit /B %ERRORLEVEL%
if not exist build\%NAME%\Screens\ingame-countdown.jpg (echo Missing screenshot & exit /B 1)
if exist Config\ xcopy Config build\%NAME%\Config\ /S /I
if exist Config\ if errorlevel 1 exit /B %ERRORLEVEL%
if exist Resources\ xcopy Resources build\%NAME%\Resources\ /S /I
if exist Resources\ if errorlevel 1 exit /B %ERRORLEVEL%
if exist UIAtlases\ xcopy UIAtlases build\%NAME%\UIAtlases\ /S /I
if exist UIAtlases\ if errorlevel 1 exit /B %ERRORLEVEL%

cd build
if errorlevel 1 exit /B %ERRORLEVEL%
echo Packaging %NAME%-%VERSION%-V3.4.zip
powershell Compress-Archive %NAME% %NAME%-%VERSION%-V3.4.zip -Force -ErrorAction Stop
SET RV=%ERRORLEVEL%
cd ..

if not defined CI pause
exit /B %RV%
