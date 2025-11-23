#!/bin/bash

echo "🔍 Verificación de GitHub Actions - API de Notas"
echo "================================================"
echo ""

# Verificar que estamos en un repositorio git
if [ ! -d .git ]; then
    echo "❌ Error: No estás en un repositorio Git"
    exit 1
fi

echo "✅ Repositorio Git detectado"
echo ""

# Verificar remote
echo "📡 Remote configurado:"
git remote -v
echo ""

# Verificar rama actual
echo "🌿 Rama actual:"
git branch --show-current
echo ""

# Verificar archivos de workflow
echo "📄 Workflows encontrados:"
if [ -d .github/workflows ]; then
    ls -lh .github/workflows/
    echo ""
    echo "✅ Carpeta .github/workflows existe"
else
    echo "❌ Error: No existe la carpeta .github/workflows"
    exit 1
fi

# Verificar sintaxis YAML (si yamllint está instalado)
if command -v yamllint &> /dev/null; then
    echo ""
    echo "🔍 Verificando sintaxis YAML:"
    yamllint .github/workflows/*.yml
else
    echo ""
    echo "⚠️  yamllint no instalado (opcional)"
fi

# Verificar proyecto .NET
echo ""
echo "🔍 Verificando proyecto .NET:"
if [ -f "lab14-AlarconAnderson/lab14-AlarconAnderson.csproj" ]; then
    echo "✅ Archivo .csproj encontrado"
else
    echo "❌ Error: No se encuentra el archivo .csproj"
    exit 1
fi

# Verificar que el proyecto compile
echo ""
echo "🔨 Intentando compilar el proyecto:"
cd lab14-AlarconAnderson
if dotnet build --configuration Release > /dev/null 2>&1; then
    echo "✅ El proyecto compila correctamente"
else
    echo "❌ Error: El proyecto no compila"
    echo "   Ejecuta: cd lab14-AlarconAnderson && dotnet build"
    exit 1
fi
cd ..

# Verificar estado de Git
echo ""
echo "📊 Estado de Git:"
git status --short

# Verificar último commit
echo ""
echo "📝 Último commit:"
git log -1 --oneline

echo ""
echo "================================================"
echo "✅ Verificación completada"
echo ""
echo "📋 Próximos pasos:"
echo "1. Si hay cambios sin commit:"
echo "   git add ."
echo "   git commit -m 'Fix: Corregir workflows'"
echo ""
echo "2. Subir a GitHub:"
echo "   git push origin main"
echo ""
echo "3. Ver el workflow en:"
echo "   https://github.com/RedDeadth/lab14-Dotnet/actions"
echo ""
