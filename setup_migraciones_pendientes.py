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
    # AddConfiguracionHorarios - ya existe como ConfiguracionesHorarioMedico
    print("ConfiguracionHorarioMedico ya existe en la BD")
    
    # AddFeDeErrata - agregar campos a AtencionesMedicas
    cur.execute("""
        ALTER TABLE "AtencionesMedicas" 
        ADD COLUMN IF NOT EXISTS "EsFeDeErrata" boolean DEFAULT false;
    """)
    print("Campo EsFeDeErrata agregado a AtencionesMedicas")
    
    cur.execute("""
        ALTER TABLE "AtencionesMedicas" 
        ADD COLUMN IF NOT EXISTS "AtencionOriginalId" integer;
    """)
    print("Campo AtencionOriginalId agregado a AtencionesMedicas")
    
    # AddEstadoReceta - agregar campo Estado a Recetas
    cur.execute("""
        ALTER TABLE "Recetas" 
        ADD COLUMN IF NOT EXISTS "Estado" text DEFAULT 'Pendiente';
    """)
    print("Campo Estado agregado a Recetas")
    
    # Verificar todos los cambios
    print("\nVerificación de campos agregados:")
    
    cur.execute("""
        SELECT column_name, data_type, column_default 
        FROM information_schema.columns 
        WHERE table_name = 'AtencionesMedicas' 
        AND column_name IN ('EsFeDeErrata', 'AtencionOriginalId')
        ORDER BY column_name;
    """)
    for row in cur.fetchall():
        print(f"AtencionesMedicas.{row[0]}: {row[1]} (default: {row[2]})")
    
    cur.execute("""
        SELECT column_name, data_type, column_default 
        FROM information_schema.columns 
        WHERE table_name = 'Recetas' 
        AND column_name = 'Estado';
    """)
    for row in cur.fetchall():
        print(f"Recetas.{row[0]}: {row[1]} (default: {row[2]})")

except Exception as e:
    print(f"Error: {e}")
finally:
    cur.close()
    conn.close()
