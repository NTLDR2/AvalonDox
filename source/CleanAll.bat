@ECHO OFF
pushd "%~dp0"
ECHO.
ECHO.
ECHO.
ECHO This script deletes all temporary build files in their
ECHO corresponding BIN and OBJ Folder contained in the following projects
ECHO.
ECHO AvalonDoxCodeApp
ECHO FrameWorklessMVVMTestApp
ECHO TestApp
ECHO CaliburnDockTestApp
ECHO ExperimentalTestApp
ECHO.
ECHO Components\AvalonDox
ECHO Components\AvalonDox.Core
ECHO Components\AvalonDox.Mvvm
ECHO Components\AvalonDox.DependencyInjection
ECHO Components\AvalonDox.Serializer.Xml
ECHO Components\AvalonDox.Themes.Type1Legacy
ECHO Components\AvalonDox.Themes.Type2Hybrid
ECHO Components\AvalonDox.Themes.Type3New
ECHO.
ECHO AutomationTest\AvalonDoxTest
ECHO.
REM Ask the user if hes really sure to continue beyond this point XXXXXXXX
set /p choice=Are you sure to continue (Y/N)?
if not '%choice%'=='Y' Goto EndOfBatch
REM Script does not continue unless user types 'Y' in upper case letter
ECHO.
ECHO XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX
ECHO.
ECHO XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX
ECHO.
ECHO Removing vs settings folder with *.sou file
ECHO.
RMDIR /S /Q .vs

ECHO Deleting BIN and OBJ Folders in AvalonDoxCodeApp
ECHO.
RMDIR /S /Q AvalonDoxCodeApp\bin
RMDIR /S /Q AvalonDoxCodeApp\obj

ECHO Deleting BIN and OBJ Folders in FrameWorklessMVVMTestApp
ECHO.
RMDIR /S /Q FrameWorklessMVVMTestApp\bin
RMDIR /S /Q FrameWorklessMVVMTestApp\obj

ECHO Deleting BIN and OBJ Folders in TestApp
ECHO.
RMDIR /S /Q TestApp\bin
RMDIR /S /Q TestApp\obj

ECHO Deleting BIN and OBJ Folders in AvalonDox
ECHO.
RMDIR /S /Q Components\AvalonDox\bin
RMDIR /S /Q Components\AvalonDox\obj

ECHO Deleting BIN and OBJ Folders in AvalonDox.Core
ECHO.
RMDIR /S /Q Components\AvalonDox.Core\bin
RMDIR /S /Q Components\AvalonDox.Core\obj

ECHO Deleting BIN and OBJ Folders in AvalonDox.Mvvm
ECHO.
RMDIR /S /Q Components\AvalonDox.Mvvm\bin
RMDIR /S /Q Components\AvalonDox.Mvvm\obj

ECHO Deleting BIN and OBJ Folders in AvalonDox.DependencyInjection
ECHO.
RMDIR /S /Q Components\AvalonDox.DependencyInjection\bin
RMDIR /S /Q Components\AvalonDox.DependencyInjection\obj

ECHO Deleting BIN and OBJ Folders in AvalonDox.Serializer.Xml
ECHO.
RMDIR /S /Q Components\AvalonDox.Serializer.Xml\bin
RMDIR /S /Q Components\AvalonDox.Serializer.Xml\obj

ECHO Deleting BIN and OBJ Folders in AvalonDox.Themes.Type1Legacy
ECHO.
RMDIR /S /Q Components\AvalonDox.Themes.Type1Legacy\bin
RMDIR /S /Q Components\AvalonDox.Themes.Type1Legacy\obj

ECHO Deleting BIN and OBJ Folders in AvalonDox.Themes.Type2Hybrid
ECHO.
RMDIR /S /Q Components\AvalonDox.Themes.Type2Hybrid\bin
RMDIR /S /Q Components\AvalonDox.Themes.Type2Hybrid\obj

ECHO Deleting BIN and OBJ Folders in AvalonDox.Themes.Type3New
ECHO.
RMDIR /S /Q Components\AvalonDox.Themes.Type3New\bin
RMDIR /S /Q Components\AvalonDox.Themes.Type3New\obj

ECHO Deleting BIN and OBJ Folders in AutomationTest\AvalonDoxTest
ECHO.
RMDIR /S /Q AutomationTest\AvalonDoxTest\bin
RMDIR /S /Q AutomationTest\AvalonDoxTest\obj

ECHO Deleting BIN and OBJ Folders in CaliburnDockTestApp
ECHO.
RMDIR /S /Q CaliburnDockTestApp\bin
RMDIR /S /Q CaliburnDockTestApp\obj

ECHO Deleting BIN and OBJ Folders in ExperimentalTestApp
ECHO.
RMDIR /S /Q ExperimentalTestApp\bin
RMDIR /S /Q ExperimentalTestApp\obj

PAUSE

:EndOfBatch
