```mermaid
classDiagram

  namespace TallerMecanicoBahena.Shared.Domain {
	class Cliente {
		+Id : int
		+Nombre : string 
		+Telefono : string
		+Email : string?
		+RFC : string?
		+FechaNacimiento : DateTime
		+Sexo : GenderEnum
		+IsEnabled : bool
	}
	class Carro{
		+Id : int
		+Modelo : string
		+Año : DateOnly
		+Marca : string
	}
	class Empleado{
		+Id : int
		+Nombre : string
		+FechaNacimiento : DateOnly
		+Sexo : GenderEnum
	}

	class Servicio{
		+Id : int
		+Nombre : string
		+Descripcion : string
		+Tipo : ServicioEnum
		+Estatus : EstatusEnum
		+PiezasUtilizadas : List~Piezas~
		+FechaAgendada : DateOnly
		+FechaInicio : DateOnly
		+FechaConclusion : DateOnly
		+ProximoServicio : DateOnly?
		+FechaEntrega : DateOnly
		+PrecioServicio : decimal 
		+PrecioTotal : decimal 
		+Adeudo : decimal?
	}
	
	class Pago{
		+Id : int
		+Monto : decimal
		+Anticipo : decimal?
		+FechaPago : DateOnly
	}


	class Producto{
		+Id : int
		+Categoria : CategoriaEmum
		+Nombre : string
		+Marca : string
		+NombreRefaccionaria : string
		+Precio : decimal
	}
 }
 Cliente "1"--> "1..*" Carro : has
 Cliente --> GenderEnum : has
 Cliente "1"--> "1..*"Servicio : has
 Empleado --> GenderEnum : has
 Carro  "1" --> "1..*"Servicio : has
 Servicio --> EstatusEnum : has
 Servicio "1" --> "1..*" Piezas : has
 Servicio --> ServicioEnum : has
 Servicio "1"--> "1..*" Pago : has 
   namespace TallerMecanicoBahena.Shared.Enums {
	class GenderEnum {
			<<enumeration>>
	    Otros : 0
        Hombre : 1
        Mujer : 2

	}
	class ServicioEnum{
		<<enumeration>>
		Preventivo : 0
		Correctivo : 1
		Reparacion : 2
	}

	class EstatusEnum{
		<<enumeration>>
		Espera : 0
		Servicio : 1
		Terminado : 2
	}
 }



