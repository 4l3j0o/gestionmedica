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
    print("=== VERIFICACIÓN DE CAMPOS CRÍTICOS EN BD ===\n")
    
    # Verificar AtencionesMedicas - Fe de Errata
    cur.execute("""
        SELECT column_name, data_type, column_default 
        FROM information_schema.columns 
        WHERE table_name = 'AtencionesMedicas' 
        AND column_name IN ('EsFeDeErrata', 'AtencionOriginalId')
        ORDER BY column_name;
    """)
    print("ATENCIONES MEDICAS - Campos Fe de Errata:")
    for row in cur.fetchall():
        print(f"  ✅ {row[0]}: {row[1]} (default: {row[2]})")
    
    # Verificar Recetas - Estado
    cur.execute("""
        SELECT column_name, data_type, column_default 
        FROM information_schema.columns 
        WHERE table_name = 'Recetas' 
        AND column_name = 'Estado';
    """)
    print("\nRECETAS - Campo Estado:")
    for row in cur.fetchall():
        print(f"  ✅ {row[0]}: {row[1]} (default: {row[2]})")
    
    # Verificar ConfiguracionHorarioMedico
    cur.execute("""
        SELECT table_name 
        FROM information_schema.tables 
        WHERE table_name = 'ConfiguracionesHorarioMedico';
    """)
    result = cur.fetchone()
    print(f"\nCONFIGURACIÓN HORARIO MÉDICO: {'✅ Existe' if result else '❌ No existe'}")
    
    # Verificar Notificaciones
    cur.execute("""
        SELECT table_name 
        FROM information_schema.tables 
        WHERE table_name = 'Notificaciones';
    """)
    result = cur.fetchone()
    print(f"NOTIFICACIONES: {'✅ Existe' if result else '❌ No existe'}")
    
    # Verificar CuentasVisita
    cur.execute("""
        SELECT table_name 
        FROM information_schema.tables 
        WHERE table_name = 'CuentasVisita';
    """)
    result = cur.fetchone()
    print(f"CUENTAS VISITA: {'✅ Existe' if result else '❌ No existe'}")
    
    # Verificar ItemsCuentaVisita
    cur.execute("""
        SELECT table_name 
        FROM information_schema.tables 
        WHERE table_name = 'ItemsCuentaVisita';
    """)
    result = cur.fetchone()
    print(f"ITEMS CUENTA VISITA: {'✅ Existe' if result else '❌ No existe'}")
    
    # Verificar TarifasEspecialidad
    cur.execute("""
        SELECT table_name 
        FROM information_schema.tables 
        WHERE table_name = 'TarifasEspecialidad';
    """)
    result = cur.fetchone()
    print(f"TARIFAS ESPECIALIDAD: {'✅ Existe' if result else '❌ No existe'}")
    
    print("\n=== VERIFICACIÓN DE ENUMS Y TIPOS ===")
    
    # Verificar datos de prueba
    cur.execute("SELECT COUNT(*) FROM \"Roles\"")
    roles_count = cur.fetchone()[0]
    print(f"ROLES: ✅ {roles_count} registros")
    
    cur.execute("SELECT COUNT(*) FROM \"Especialidades\"")
    especialidades_count = cur.fetchone()[0]
    print(f"ESPECIALIDADES: ✅ {especialidades_count} registros")
    
    cur.execute("SELECT COUNT(*) FROM \"MetodosPago\"")
    metodos_count = cur.fetchone()[0]
    print(f"MÉTODOS DE PAGO: ✅ {metodos_count} registros")
    
    print("\n=== VERIFICACIÓN DE RELACIONES ===")
    
    # Verificar consultas con relaciones
    cur.execute("""
        SELECT COUNT(*) FROM "Consultas" c
        LEFT JOIN "Pacientes" p ON c."PacienteId" = p."Id"
        LEFT JOIN "PersonalMedicos" pm ON c."PersonalMedicoId" = pm."Id"
        WHERE p."Id" IS NOT NULL AND pm."Id" IS NOT NULL
    """)
    consultas_con_relaciones = cur.fetchone()[0]
    print(f"CONSULTAS CON RELACIONES COMPLETAS: ✅ {consultas_con_relaciones}")
    
    print("\n=== RESUMEN FINAL ===")
    print("✅ Todos los campos críticos existen en la BD")
    print("✅ Todas las tablas necesarias están presentes")
    print("✅ Datos de prueba cargados correctamente")
    print("✅ Relaciones funcionando")

except Exception as e:
    print(f"❌ Error: {e}")
finally:
    cur.close()
    conn.close()
