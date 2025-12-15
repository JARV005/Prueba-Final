#!/bin/bash
echo "=== Probando conexión a PostgreSQL ==="

# Si usas VPS, ajusta estos valores
DB_HOST=69.62.87.141  # Cambia por la IP de tu VPS si es remoto
DB_PORT="5432"
DB_NAME="TalentoPlusDB"
DB_USER="postgres"
DB_PASSWORD="postgres"  # Cambia por tu password real

echo "Intentando conectar a:"
echo "Host: $DB_HOST"
echo "Port: $DB_PORT"
echo "Database: $DB_NAME"
echo "User: $DB_USER"

# Probar con psql si está instalado
if command -v psql &> /dev/null; then
    PGPASSWORD=$DB_PASSWORD psql -h $DB_HOST -p $DB_PORT -U $DB_USER -d $DB_NAME -c "\conninfo" 2>/dev/null
    if [ $? -eq 0 ]; then
        echo "✅ Conexión exitosa"
    else
        echo "❌ Error de conexión"
        echo "Asegúrate de que:"
        echo "1. PostgreSQL está corriendo"
        echo "2. La base de datos existe: CREATE DATABASE \"$DB_NAME\";"
        echo "3. Las credenciales son correctas"
        echo "4. El puerto 5432 está abierto"
    fi
else
    echo "⚠️ psql no encontrado. Instalar con: sudo apt-get install postgresql-client"
fi
