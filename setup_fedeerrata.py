import psycopg2

conn = psycopg2.connect(
    host="localhost",
    port=5432,
    database="GestionMedica",
    user="postgres",
    password="1212.ale"
)
conn.autocommit = True
cur = conn.cursor()

try:
    # Agregar campo FeDeErrata a la tabla Consultas
    cur.execute("""
        ALTER TABLE "Consultas" 
        ADD COLUMN IF NOT EXISTS "FeDeErrata" text;
    """)
    print("Campo FeDeErrata agregado a tabla Consultas")

    # Verificar que el campo se agregó correctamente
    cur.execute("""
        SELECT column_name, data_type 
        FROM information_schema.columns 
        WHERE table_name = 'Consultas' AND column_name = 'FeDeErrata'
    """)
    result = cur.fetchone()
    if result:
        print(f"Campo verificado: {result}")
    else:
        print("Error: Campo no encontrado")

except Exception as e:
    print(f"Error: {e}")
finally:
    cur.close()
    conn.close()
