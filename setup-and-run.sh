#!/bin/bash

echo "========================================"
echo "   Trilha API Desafio - Setup Script"
echo "========================================"
echo ""

echo "[1/4] Restaurando pacotes..."
dotnet restore
if [ $? -ne 0 ]; then
    echo "ERRO: Falha ao restaurar pacotes"
    exit 1
fi
echo ""

echo "[2/4] Compilando projeto..."
dotnet build
if [ $? -ne 0 ]; then
    echo "ERRO: Falha na compilação"
    exit 1
fi
echo ""

echo "[3/4] Verificando migrations..."
dotnet ef migrations list > /dev/null 2>&1
if [ $? -ne 0 ]; then
    echo "Criando primeira migration..."
    dotnet ef migrations add PrimeiraMigration
    if [ $? -ne 0 ]; then
        echo "ERRO: Falha ao criar migration"
        exit 1
    fi
fi

echo "Aplicando migrations ao banco..."
dotnet ef database update
if [ $? -ne 0 ]; then
    echo "ERRO: Falha ao aplicar migrations"
    echo "Verifique se a string de conexão está configurada corretamente"
    exit 1
fi
echo ""

echo "[4/4] Iniciando aplicação..."
echo ""
echo "Acessos disponíveis:"
echo "- Swagger UI: https://localhost:7xxx (será exibido no console)"
echo "- API Base: https://localhost:7xxx/Tarefa"
echo ""
echo "Pressione Ctrl+C para parar o servidor"
echo ""

dotnet run