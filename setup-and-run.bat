@echo off
echo ========================================
echo    Trilha API Desafio - Setup Script
echo ========================================
echo.

echo [1/4] Restaurando pacotes...
dotnet restore
if %errorlevel% neq 0 (
    echo ERRO: Falha ao restaurar pacotes
    pause
    exit /b 1
)
echo.

echo [2/4] Compilando projeto...
dotnet build
if %errorlevel% neq 0 (
    echo ERRO: Falha na compilacao
    pause
    exit /b 1
)
echo.

echo [3/4] Verificando migrations...
dotnet ef migrations list 2>nul
if %errorlevel% neq 0 (
    echo Criando primeira migration...
    dotnet ef migrations add PrimeiraMigration
    if %errorlevel% neq 0 (
        echo ERRO: Falha ao criar migration
        pause
        exit /b 1
    )
)

echo Aplicando migrations ao banco...
dotnet ef database update
if %errorlevel% neq 0 (
    echo ERRO: Falha ao aplicar migrations
    echo Verifique se a string de conexao esta configurada corretamente
    pause
    exit /b 1
)
echo.

echo [4/4] Iniciando aplicacao...
echo.
echo Acessos disponiveis:
echo - Swagger UI: https://localhost:7xxx (sera exibido no console)
echo - API Base: https://localhost:7xxx/Tarefa
echo.
echo Pressione Ctrl+C para parar o servidor
echo.

dotnet run