# Pruebas realizadas en Windows Machine

Fecha: 16 de diciembre de 2026. SDK: 11.0.100. sqlite-net-pcl: 1.11.285.

| Caso | Acción | Resultado observado |
| --- | --- | --- |
| Compilación | Compilar destino Windows | 0 errores; 16 advertencias por Frame, ListView y ViewCell obsoletos |
| Campos vacíos | Presionar Guardar Paciente sin llenar el formulario | Aviso «Por favor complete todos los campos obligatorios»; total 0 |
| Primer registro | Ana Torres, cédula ficticia 0000000000, nacimiento 14/05/2000, Cardiología, teléfono vacío | «Paciente guardado correctamente»; total 1 y formulario limpio |
| Segundo registro | Luis Vera, cédula ficticia 1111111111, fecha predeterminada 16/12/2026, Pediatría, teléfono vacío | Guardado confirmado; total 2 |
| Cédula repetida | Intentar guardar Ana Torres con 0000000000 nuevamente | Aviso «Cédula duplicada»; total continúa en 2 |
| Limpieza manual | Presionar Limpiar Formulario después del rechazo | Entradas vacías, médico sin selección y fecha del día |
| Persistencia | Cerrar la app; verificar que su ventana desaparece; abrirla y presionar Ver Todos los Pacientes | Total 2, con Ana Torres y Luis Vera recuperados |
| Eliminación | Eliminar a Luis Vera y confirmar | «Paciente eliminado correctamente»; total 1 y solo Ana en la lista |

Las capturas numeradas en `evidencias/` muestran los resultados. Las cédulas y los pacientes son datos de demostración, no datos clínicos reales. La fecha predeterminada del segundo registro se utilizó como dato ficticio para comprobar el flujo del formulario. Android no se ejecutó en esta verificación.
